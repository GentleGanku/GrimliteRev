package grimoire
{
    import grimoire.backgrounds.*;
    import grimoire.game.*;
    import grimoire.network.*;

    import flash.display.*;
    import flash.events.*;
    import flash.external.*;
    import flash.net.*;
    import flash.system.*;
    import flash.utils.*;
    import flash.ui.*;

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
        public static var Backgrounds:Array;
        public static var BackgroundIndex:Number;
        public static var MainBackground:MovieClip;
        public static var StandbyBackground:MovieClip;
        public static var LoaderBackground:MovieClip;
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

        // This function creates the instance and the loader.
        public function Root()
        {
            Root.instance = this;
            Root.GameStage = this.stage;

            InitSuperObjects();
            
            addEventListener(Event.ADDED_TO_STAGE, this.onAddedToStage);
        }

        // #endregion

        // #region Methods

        // This function calls a delay action of milliseconds, waiting for the corresponding function to return True boolean, and then executes the second corresponding function.
        // It gives up after timeout milliseconds, so a condition that never comes true (servers that never load) doesn't
        // keep the timer ticking for the rest of the session.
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

        // This function returns a value as a JSON string for the callbacks whose C# side decodes the result as JSON.
        // JSON.stringify escapes quotes, backslashes and control characters, so a password or a name with one of them no
        // longer breaks that decoding (CR-44). undefined and null still arrive as "undefined" and "null".
        public static function quote(value:*):String
        {
            return JSON.stringify(String(value));
        }

        // This function returns a monster or item name in the form names are compared in: lowercased, with curly and
        // look-alike apostrophes and quotes made straight. Names copied from the Wiki carry the curly ones, while the game
        // mostly uses straight ones.
        public static function nameKey(name:String):String
        {
            return (name == null) ? null : name.toLowerCase().replace(/[‘’‚‛ʼ′´]/g, "'").replace(/[“”„‟″]/g, "\"");
        }

        // This function sets the game's FPS to a corresponding number, with an in-game notice unless notify is false (the
        // app's FPS Limiter changes it silently). The frame rate is set first: the notice needs the game's interface,
        // which doesn't exist on the login screen.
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

        // This function sets the login screen's title to a corresponding string. params.sTitle keeps the plain title,
        // which the game builds the label from when it shows the login screen again.
        public static function setTitle(title:String):void
        {
            Game.params.sTitle = title;
            if (Game.mcLogin)
            {
                Game.mcLogin.mcLogo.txtTitle.htmlText = '<font color="#CC1F41">Release:</font> ' + title;
            }
        }

        // This function executes the game's Notify function.
        public static function gameMessage(text:String):void
        {
            Game.MsgBox.notify(text);
        }

        // This function executes the game's AddUpdate function.
        public static function gamePopup(text:String, red:Boolean=false):void
        {
            Game.addUpdate(text, red);
        }

        // This function initializes the super objects.
        private function InitSuperObjects():void
        {
            DebugMode = Capabilities.isDebugger;

            ShouldBeAnonymous = DebugMode ? falseString : String(ExternalInterface.call("getAnonymousMode"));

            BackgroundIndex = DebugMode ? 1 : Number(ExternalInterface.call("getBackgroundIndex"));
            Backgrounds =
            [
                FabledForest,
                MountainsInTheNorth
            ];

            if (BackgroundIndex >= 0)
            {
                MainBackground = new Backgrounds[BackgroundIndex]("MainBackground");
                StandbyBackground = new Backgrounds[BackgroundIndex]("StandbyBackground");
                LoaderBackground = new Backgrounds[BackgroundIndex]("LoaderBackground");
            }
        }

        // This function starts loading the game once the bridge is on the stage. Only the aq.com hosts that the game and
        // its files come from may script this SWF, which owns the stage and ExternalInterface. allowDomain takes exact
        // host names or "*" only: a pattern like "*.aq.com" matches no host, so the game couldn't reach the stage and
        // stayed blank.
        private function onAddedToStage(e:Event):void
        {
            removeEventListener(Event.ADDED_TO_STAGE, this.onAddedToStage);
            Security.allowDomain("aq.com", "game.aq.com", "content.aq.com", "www.aq.com", "account.aq.com");

            if (BackgroundIndex >= 0)
            {
                GameStage.addChild(MainBackground);
            }

            this.urlLoader = new URLLoader();
            this.urlLoader.addEventListener(Event.COMPLETE, this.onDataComplete);
            this.urlLoader.addEventListener(IOErrorEvent.IO_ERROR, this.onLoadError);
            this.urlLoader.addEventListener(SecurityErrorEvent.SECURITY_ERROR, this.onLoadError);
            this.urlLoader.load(new URLRequest(this.versionURL));
        }

        // This function reads the game version response and starts loading the game SWF it names.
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

        private function loadGame():void
        {
            this.loader = new Loader();
            this.loader.contentLoaderInfo.addEventListener(ProgressEvent.PROGRESS, this.onProgress);
            this.loader.contentLoaderInfo.addEventListener(Event.COMPLETE, this.onComplete);
            this.loader.contentLoaderInfo.addEventListener(IOErrorEvent.IO_ERROR, this.onLoadError);
            this.loader.contentLoaderInfo.addEventListener(SecurityErrorEvent.SECURITY_ERROR, this.onLoadError);
            this.loader.load(new URLRequest(((this.sURL + "gamefiles/") + this.sFile)));
        }

        // This function reports the game SWF download progress. bytesTotal is 0 until the size is known, which would
        // send NaN.
        private function onProgress(e:ProgressEvent):void
        {
            if (!DebugMode && (e.currentTarget.bytesTotal > 0))
            {
                ExternalInterface.call("progress", Math.round((Number((e.currentTarget.bytesLoaded / e.currentTarget.bytesTotal)) * 100)));
            }
        }

        // This function reports a failed download of the game version or the game SWF. Without it the client stays on
        // the loading screen with no sign of what went wrong.
        private function onLoadError(e:ErrorEvent):void
        {
            loadFailed(e.text);
        }

        // This function sends a load failure, which shows it to the user, or traces it in debug mode.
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
            Game.params.sBG = BackgroundIndex < 0 ? this.sBG : "";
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

            if (BackgroundIndex >= 0)
            {
                GameStage.removeChild(MainBackground);
            }
            GameStage.addChildAt(Game, 0);
        }

        private function onDisconnect(e:*):void
        {
            ExternalInterface.call("disconnect");
        }

        private function onLoginComplete(e:Event):void
        {
            objLogin = JSON.parse(e.target.data);
            e.target.data = DebugMode ? e.target.data : String(ExternalInterface.call("modifyServers", e.target.data));
            if (Game.mcCharSelect)
            {
                Game.mcCharSelect.Game.objLogin = objLogin;
            }
        }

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

        private function onGameEnter(e:Event):void
        {
            Client.hookChat();
            AntiAfk.update();
        }

        private function onGameAdded(e:Event):void
        {
            Anonymous.onAdded(e);
            HiddenChatLines.onAdded(e.target);
            switch (e.target.name)
            {
                case "mcLogin":
                    Network.setLoginScreenShown(true);
                    if (BackgroundIndex < 0)
                    {
                        return;
                    }

                    e.target.mcTitle.removeChildAt(0);
                    e.target.mcTitle.addChild(MainBackground);
                    return;
            }

            switch (getQualifiedClassName(e.target))
            {
                case "ConnDetailMC":
                    if (BackgroundIndex < 0)
                    {
                        return;
                    }

                    Client.shiftBackgrounds(BackgroundIndex, BackgroundIndex, BackgroundIndex);
                    return;
                case "ServerList":
                    ServerPings.onListAdded(e.target);
                    return;
            }
        }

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
