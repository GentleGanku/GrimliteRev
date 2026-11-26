package grimoire
{
    import grimoire.backgrounds.*;
    import grimoire.modifiers.*;
    import grimoire.network.*;

    import flash.display.*;
    import flash.events.*;
    import flash.external.*;
    import flash.net.*;
    import flash.system.*;
    import flash.utils.*;
    import flash.ui.*;

    // The bridge's document class: it loads the live game SWF, wires the game's events to the bridge, and holds the
    // values every class shares (the game, its domain, the debug flag and the "True"/"False" replies).
    public class Root extends MovieClip
    {
        // #region Fields

        public static const trueString:String = '"True"';
        public static const falseString:String = '"False"';
        public static var Game:MovieClip;
        public static var instance:Root;
        public static var GameStage:Stage;
        public static var isLoggedIn:Boolean = false;
        public static var gameDomain:ApplicationDomain;
        public static var DebugMode:Boolean;
        public static var ShouldBeAnonymous:String;
        public static var funcYes:Function;
        public static var funcNo:Function;
        // The curly and look-alike quotes nameKey makes straight; names without them skip the replaces.
        private static const QUOTES:RegExp = /[‘’‚‛ʼ′´“”„‟″]/;
        private const sURL:String = "https://game.aq.com/game/";
        private const versionURL:String = (sURL + "api/data/gameversion");
        private static var objLogin:Object = new Object();
        private var loginURL:* = (sURL + "api/login/now");
        private var external:Externalizer;
        private var loader:Loader;
        private var urlLoader:URLLoader;
        private var doSignup:Boolean;
        private var isEU:Boolean;
        private var isWeb:Boolean;
        private var loaderVars:Object;
        private var sBG:String;
        private var sFile:*;

        // #endregion

        // #region Constructors

        // This function keeps the instance and stage, reads the startup settings and waits for the stage.
        public function Root()
        {
            Root.instance = this;
            Root.GameStage = this.stage;

            readStartupSettings();

            addEventListener(Event.ADDED_TO_STAGE, this.onAddedToStage);
        }

        // #endregion

        // #region Methods

        // This function runs func once bool returns boolString, checking every delay ms and giving up after timeout
        // ms, so a condition that never comes true doesn't keep the timer running.
        public static function waitFor(bool:Function, func:Function, funcParams:Array, delay:int=300, boolString:String=Root.trueString, timeout:int=60000):void
        {
            var f:Function;
            var timer:Timer = new Timer(delay, Math.max(1, Math.ceil(timeout / delay)));
            timer.addEventListener(TimerEvent.TIMER, f = function():void
            {
                if (bool() == boolString)
                {
                    timer.removeEventListener(TimerEvent.TIMER, f);
                    timer.stop();
                    func.apply(null, funcParams);
                }
            });
            timer.start();
        }

        // This function returns a value as an escaped JSON string, for the callbacks whose C# side decodes JSON.
        public static function quote(value:*):String
        {
            return JSON.stringify(String(value));
        }

        // This function returns a name the way names are compared: lowercased, with curly quotes made straight, since
        // names copied from the Wiki carry curly ones.
        public static function nameKey(name:String):String
        {
            if (name == null)
            {
                return null;
            }
            var lower:String = name.toLowerCase();
            return QUOTES.test(lower) ? lower.replace(/[‘’‚‛ʼ′´]/g, "'").replace(/[“”„‟″]/g, "\"") : lower;
        }

        // This function sets the frame rate, with an in-game notice unless notify is false (the FPS Limiter's changes
        // are silent). The notice needs the game's interface, which the login screen doesn't have.
        public static function setFPS(rate:int, notify:Boolean = true):void
        {
            var previous:Number = GameStage.frameRate;
            GameStage.frameRate = rate;
            if (notify && (Game != null) && (Game.ui != null))
            {
                try
                {
                    Game.addUpdate("Frames Per Second (FPS) cap has been changed from " + previous + " FPS to " + rate + " FPS.");
                }
                catch (e:Error)
                {
                }
            }
        }

        // This function sets the Log-in screen's title. params.sTitle keeps it for when the screen is shown again.
        public static function setTitle(title:String):void
        {
            Game.params.sTitle = title;
            if (Game.mcLogin)
            {
                Game.mcLogin.mcLogo.txtTitle.htmlText = '<font color="#CC1F41">Release:</font> ' + title;
            }
        }

        // This function shows text in the game's notice bubble.
        public static function gameMessage(text:String):void
        {
            Game.MsgBox.notify(text);
        }

        // This function shows text as an in-game update, in red when red is true.
        public static function gamePopup(text:String, red:Boolean=false):void
        {
            Game.addUpdate(text, red);
        }

        // This function opens the game's message box, or a yes/no box whose buttons run fYes and fNo. stayOnScreen
        // keeps it from closing on a click elsewhere.
        public static function msgBox(text:String, stayOnScreen:Boolean=true, yesNo:Boolean=false, fYes:Function=null, fNo:Function=null):void
        {
            if (yesNo)
            {
                Game.showConfirmtaionBox(text, null);
            }
            else
            {
                Game.showMessageBox(text, null);
            }
            funcYes = fYes;
            funcNo = fNo;
            var child:MovieClip;
            var i:int = 0;
            while (i < Game.ui.ModalStack.numChildren)
            {
                child = (Game.ui.ModalStack.getChildAt(i) as MovieClip);
                if (child.cnt.strBody.text == text)
                {
                    child.greedy = stayOnScreen;
                    if (yesNo)
                    {
                        child.cnt.btns.dual.ybtn.removeEventListener(MouseEvent.CLICK, child.yClick);
                        child.cnt.btns.dual.nbtn.removeEventListener(MouseEvent.CLICK, child.nClick);
                        child.cnt.btns.dual.ybtn.addEventListener(MouseEvent.CLICK, yClick, false, 0, true);
                        child.cnt.btns.dual.nbtn.addEventListener(MouseEvent.CLICK, nClick, false, 0, true);
                    }
                    break;
                }
                i++;
            }
        }

        // This function runs the yes/no box's Yes callback.
        private static function yClick(e:MouseEvent):void
        {
            funcYes();
        }

        // This function runs the yes/no box's No callback.
        private static function nClick(e:MouseEvent):void
        {
            funcNo();
        }

        // This function reads the debug flag and the startup settings C# holds: Anonymous Mode and the background.
        private function readStartupSettings():void
        {
            DebugMode = Capabilities.isDebugger;

            ShouldBeAnonymous = DebugMode ? falseString : String(ExternalInterface.call("getAnonymousMode"));

            Background.init();
        }

        // This function lets the aq.com hosts script this SWF and fetches the game version. allowDomain takes exact
        // hosts only: "*.aq.com" matches none, which left the game blank.
        private function onAddedToStage(e:Event):void
        {
            removeEventListener(Event.ADDED_TO_STAGE, this.onAddedToStage);
            Security.allowDomain("aq.com", "game.aq.com", "content.aq.com", "www.aq.com", "account.aq.com");

            if (Background.index >= 0)
            {
                GameStage.addChild(Background.main);
            }

            this.urlLoader = new URLLoader();
            this.urlLoader.addEventListener(Event.COMPLETE, this.onDataComplete);
            this.urlLoader.addEventListener(IOErrorEvent.IO_ERROR, this.onLoadError);
            this.urlLoader.addEventListener(SecurityErrorEvent.SECURITY_ERROR, this.onLoadError);
            this.urlLoader.load(new URLRequest(this.versionURL));
        }

        // This function reads the game version response and loads the game SWF it names.
        private function onDataComplete(e:Event):void
        {
            this.urlLoader.removeEventListener(Event.COMPLETE, this.onDataComplete);
            var loader:Object;
            try
            {
                loader = JSON.parse(e.target.data);
            }
            catch (err:Error)
            {
                loadFailed("The game version response could not be read: " + err.message);
                return;
            }
            this.sFile = ((loader.sFile + "?ver=") + loader.sVersion);
            this.sBG = loader.sBG;
            this.loaderVars = loader;
            this.loadGame();
        }

        // This function starts downloading the game SWF.
        private function loadGame():void
        {
            this.loader = new Loader();
            this.loader.contentLoaderInfo.addEventListener(ProgressEvent.PROGRESS, this.onProgress);
            this.loader.contentLoaderInfo.addEventListener(Event.COMPLETE, this.onComplete);
            this.loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR, this.onLoadError);
            this.loader.contentLoaderInfo.addEventListener(SecurityErrorEvent.SECURITY_ERROR, this.onLoadError);
            this.loader.load(new URLRequest(((this.sURL + "gamefiles/") + this.sFile)));
        }

        // This function sends the download progress to C#. bytesTotal is 0 until the size is known.
        private function onProgress(e:ProgressEvent):void
        {
            if (!DebugMode && (e.currentTarget.bytesTotal > 0))
            {
                ExternalInterface.call("progress", Math.round((Number((e.currentTarget.bytesLoaded / e.currentTarget.bytesTotal)) * 100)));
            }
        }

        // This function reports a failed download of the game version or the game SWF.
        private function onLoadError(e:ErrorEvent):void
        {
            loadFailed(e.text);
        }

        // This function shows a load failure through C#, or traces it in debug mode.
        private function loadFailed(message:String):void
        {
            if (DebugMode)
            {
                trace("DEBUG: " + message);
            }
            else
            {
                ExternalInterface.call("loadError", message);
            }
        }

        // This function sets up the loaded game and puts it on the stage. sfc.debug must be on before the debug
        // listener, or no packet reaches C#.
        private function onComplete(e:Event):void
        {
            var info:*;
            this.loader.contentLoaderInfo.removeEventListener(ProgressEvent.PROGRESS, this.onProgress);
            this.loader.contentLoaderInfo.removeEventListener(Event.COMPLETE, this.onComplete);

            Game = MovieClip(e.currentTarget.content);
            for (info in root.loaderInfo.parameters)
            {
                Game.params[info] = root.loaderInfo.parameters[info];
            }
            Game.params.vars = this.loaderVars;
            Game.params.sURL = this.sURL;
            Game.params.sTitle = this.loaderVars.sTitle;
            Game.params.sBG = Background.index < 0 ? this.sBG : "";
            Game.params.isWeb = this.isWeb;
            Game.params.isEU = this.isEU;
            Game.params.doSignup = this.doSignup;
            Game.params.loginURL = this.loginURL;
            Game.addEventListener(MouseEvent.CLICK, this.onGameClick);
            Game.addEventListener(KeyboardEvent.KEY_DOWN, this.onGameKeyboard);
            Game.addEventListener(Event.ENTER_FRAME, this.onGameEnter);
            Game.addEventListener(Event.ADDED, this.onGameAdded);
            Game.addEventListener(Event.REMOVED, this.onGameRemoved);
            Game.loginLoader.addEventListener(Event.COMPLETE, this.onLoginComplete);
            Game.sfc.debug = true;
            Game.sfc.addEventListener(SFSEvent.onConnectionLost, this.onDisconnect);
            Game.sfc.addEventListener(SFSEvent.onExtensionResponse, Packets.onExtensionResponse);
            Game.sfc.addEventListener(SFSEvent.onDebugMessage, Packets.onDebugMessage);
            gameDomain = LoaderInfo(e.target).applicationDomain;
            this.external = new Externalizer();
            this.external.init(this);
            if (ShouldBeAnonymous == trueString)
            {
                Anonymous.setMode(true);
            }

            if (Background.index >= 0)
            {
                GameStage.removeChild(Background.main);
            }
            GameStage.addChildAt(Game, 0);
        }

        // This function tells C# that the connection was lost.
        private function onDisconnect(e:*):void
        {
            ExternalInterface.call("disconnect");
        }

        // This function keeps the login response and lets C# rewrite its server list.
        private function onLoginComplete(e:Event):void
        {
            objLogin = JSON.parse(e.target.data);
            e.target.data = DebugMode ? e.target.data : String(ExternalInterface.call("modifyServers", e.target.data));
            if (Game.mcCharSelect)
            {
                Game.mcCharSelect.Game.objLogin = objLogin;
            }
        }

        // This function handles clicks in the game: the login buttons, and the char page and Wiki links.
        private function onGameClick(e:MouseEvent):void
        {
            switch (e.target.name)
            {
                case "btnLogin":
                    if (!Game.mcCharSelect)
                    {
                        Network.captureLogin();
                    }
                    else
                    {
                        Game.mcCharSelect.btnLogin.removeEventListener(MouseEvent.CLICK, Game.mcCharSelect.onBtnLogin);
                        Network.onCharBtnClick("Login");
                    }
                    return;
                case "btnServer":
                    if (Game.mcCharSelect)
                    {
                        Game.mcCharSelect.btnServer.removeEventListener(MouseEvent.CLICK, Game.mcCharSelect.onBtnServer);
                        Network.onCharBtnClick("Server");
                    }
                    return;
                case "charPage":
                    ExternalInterface.call("openWebsite", ("https://www.aq.com/aw-character.asp?id=" + gameDomain.getDefinition("Game").loginInfo.strUsername));
                    return;
                case "txtClassName":
                case "txtWeapon":
                case "txtArmor":
                case "txtHelm":
                case "txtCape":
                case "txtPet":
                case "txtMisc":
                    if (e.target.text != "None")
                    {
                        ExternalInterface.call("openWebsite", ("http://aqwwiki.wikidot.com/" + e.target.text));
                    }
                    return;
                case "btCharPage":
                    ExternalInterface.call("openWebsite", ("https://account.aq.com/CharPage?id=" + e.target.parent.txtUserName.text));
                    return;
                case "hit":
                    if (getQualifiedClassName(e.target.parent) != "LPFElementScrollBar" && e.target.parent.ti && e.target.parent.ti.text == "Wiki Monster")
                    {
                        ExternalInterface.call("openWebsite", ("http://aqwwiki.wikidot.com/" + Game.ui.mcPortraitTarget.strName.text));
                    }
                    return;
                case "btnWiki":
                    var className:String = getQualifiedClassName(e.target.parent);
                    if (className.indexOf("LPFFrameItemPreview") > -1)
                    {
                        ExternalInterface.call("openWebsite", ("http://aqwwiki.wikidot.com/" + e.target.parent.tInfo.getLineText(0)));
                    }
                    else if (className.indexOf("LPFFrameHousePreview") > -1)
                    {
                        ExternalInterface.call("openWebsite", ("http://aqwwiki.wikidot.com/" + Game.ui.mcPopup.getChildByName("mcInventory").previewPanel.frames[3].mc.tInfo.getLineText(0)));
                    }
                    else if (className.indexOf("mcQFrame") > -1)
                    {
                        ExternalInterface.call("openWebsite", ("http://aqwwiki.wikidot.com/search:site/a/p/q/" + Game.getInstanceFromModalStack("QFrameMC").qData.sName));
                    }
                    return;
            }
        }

        // This function keeps the typed login when Enter is pressed in a Log-in field.
        private function onGameKeyboard(e:KeyboardEvent):void
        {
            switch (e.target.name)
            {
                case "ni":
                case "pi":
                    if (e.keyCode == Keyboard.ENTER)
                    {
                        Network.captureLogin();
                    }
                    break;
            }
        }

        // This function runs the per-frame chat hook and Anti-AFK check.
        private function onGameEnter(e:Event):void
        {
            Chat.hookChat();
            AntiAfk.update();
        }

        // This function passes what the game adds to the modifiers, and puts the custom background on the Log-in and
        // connection screens.
        private function onGameAdded(e:Event):void
        {
            Anonymous.onAdded(e);
            Chat.onAdded(e.target);
            switch (e.target.name)
            {
                case "mcLogin":
                    Network.setLoginScreenShown(true);
                    if (Background.index < 0)
                    {
                        return;
                    }

                    e.target.mcTitle.removeChildAt(0);
                    e.target.mcTitle.addChild(Background.main);
                    return;
            }

            switch (getQualifiedClassName(e.target))
            {
                case "ConnDetailMC":
                    if (Background.index < 0)
                    {
                        return;
                    }

                    Background.shiftBackgrounds(Background.index, Background.index, Background.index);
                    return;
                case "ServerList":
                    PingIndicator.onListAdded(e.target);
                    return;
            }
        }

        // This function tells C# when the Log-in screen goes away.
        private function onGameRemoved(e:Event):void
        {
            if (e.target.name == "mcLogin")
            {
                Network.setLoginScreenShown(false);
            }
        }

        // #endregion
    }
}
