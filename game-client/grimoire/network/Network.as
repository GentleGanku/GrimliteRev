package grimoire.network
{
    import flash.external.ExternalInterface;
    import grimoire.Root;

    // Login, servers and the connection: the screens the game shows on the way in, and the account it logs in with.
    public class Network
    {
        // #region Fields

        public static var username:String;
        public static var password:String;
        public static var latency:Number;
        // The connection screen text that each isClientLoading type looks for.
        private static const loadingTexts:Object = {
            Account: "Authenticating Account Info...",
            Client: "Initializing Client...",
            Lobby: "Joining Lobby..",
            Server: "Connecting to game server...",
            Character: "Loading Character Data...",
            Communication: "Communication with server has been lost. Please check your internet connection and try again.",
            MapLoading: "Loading Map Files...",
            MapLoadingStuck: "Loading Map... 100%",
            MapLoadingError: "Loading Map Files... Failed!"
        };
        private static var game:* = Root.Game;
        // Whether the Log-in or Server Selection screen was up when C# was last told.
        private static var loginScreenShown:Boolean = false;

        // #endregion

        // #region Methods

        // This function returns the player's username as a JSON string.
        public static function Username():String
        {
            return Root.quote(username);
        }

        // This function returns the player's password as a JSON string.
        public static function Password():String
        {
            return Root.quote(password);
        }

        // This function keeps the username and password typed on the Log-in screen.
        public static function captureLogin():void
        {
            username = game.mcLogin.ni.text;
            password = game.mcLogin.pi.text;
        }

        // This function logs in with the character picked on the character select screen, asking for the password
        // first when that character needs one. "Login" also connects to its server once the list has loaded.
        public static function onCharBtnClick(btn:String):void
        {
            if (btn == "Login")
            {
                var server:String = game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].server;
            }
            username = game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].loginInfo.strUsername;
            password = game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].loginInfo.strPassword;
            var loginData:* = game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].loginInfo;
            if (loginData.bAsk)
            {
                game.mcCharSelect.utl.close(1);
                game.mcCharSelect.passwordui.pos = game.mcCharSelect.pos;
                game.mcCharSelect.passwordui.bCharOpts = false;
                game.mcCharSelect.passwordui.visible = true;
            }
            else
            {
                game.removeAllChildren();
                game.gotoAndPlay("Login");
                game.login(username, password);
                if (btn == "Login")
                {
                    Root.waitFor(areServersLoaded, connect, [server]);
                }
            }
        }

        // This function returns whether the player is temporarily kicked (the Log-in button is hidden).
        public static function isTemporarilyKicked():String
        {
            var mcLogin:* = game.mcLogin;
            return (((mcLogin != null) && (mcLogin.btnLogin != null)) && (!mcLogin.btnLogin.visible)) ? Root.trueString : Root.falseString;
        }

        // This function logs in with the kept username and password.
        public static function login():void
        {
            game.removeAllChildren();
            game.gotoAndPlay("Login");
            game.login(username, password);
        }

        // This function logs in with the character select's character, or else the Log-in screen's fields.
        public static function onLoginExecute():void
        {
            username = (game.mcCharSelect != null) ? game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].loginInfo.strUsername : game.mcLogin.ni.text;
            password = (game.mcCharSelect != null) ? game.mcCharSelect.mngr.displayAvts[game.mcCharSelect.pos].loginInfo.strPassword : game.mcLogin.pi.text;
            game.removeAllChildren();
            game.gotoAndPlay("Login");
            game.login(username, password);
        }

        // This function logs out of the game.
        public static function logout():void
        {
            game.logout();
        }

        // This function opens the game's server list.
        public static function showServers():void
        {
            game.showServerList();
        }

        // This function clears the loaded servers and the map name, and returns whether that worked.
        public static function resetServers():String
        {
            try
            {
                game.serialCmd.servers = [];
                game.world.strMapName = "";
            }
            catch (e)
            {
                return Root.falseString;
            }

            return Root.trueString;
        }

        // This function returns whether the server list has loaded.
        public static function areServersLoaded():String
        {
            var serialCmd:* = game.serialCmd;
            return ((serialCmd != null) && (serialCmd.servers) && (serialCmd.servers.length > 0)) ? Root.trueString : Root.falseString;
        }

        // This function connects to the server with the given name.
        public static function connect(serverName:String):void
        {
            var server:Object;
            for each (server in game.serialCmd.servers)
            {
                if (server.sName == serverName)
                {
                    game.objServerInfo = server;
                    game.chatF.iChat = server.iChat;
                    break;
                }
            }
            game.connectTo(game.objServerInfo.sIP, game.objServerInfo.iPort);
        }

        // This function returns the current server's real address.
        public static function realAddress():String
        {
            return Root.quote(game.objServerInfo.RealAddress);
        }

        // This function returns the current server's real port.
        public static function realPort():String
        {
            return Root.quote(game.objServerInfo.RealPort);
        }

        // This function returns the server's clock time.
        public static function serverTime():String
        {
            return Root.quote(game.date_server.toLocaleTimeString());
        }

        // This function returns the current server's name.
        public static function serverName():String
        {
            return Root.quote(game.objServerInfo.sName);
        }

        // This function returns the current server's IP address.
        public static function serverIP():String
        {
            return Root.quote(game.objServerInfo.sIP);
        }

        // This function returns whether the connection screen shows the given type's text. MapLoadingStuck also waits
        // for the back button, which the game shows 10 seconds after the last progress.
        public static function isClientLoading(type:String):String
        {
            if (!loadingTexts.hasOwnProperty(type))
            {
                return Root.falseString;
            }
            var detail:* = game.mcConnDetail;
            var loading:Boolean = ((detail.txtDetail.text == loadingTexts[type])
                && ((type != "MapLoadingStuck") || detail.btnBack.visible)
                && (detail.stage != null));
            return loading ? Root.trueString : Root.falseString;
        }

        // This function returns whether the game is on its Login or Select frame.
        public static function loginLabel():String
        {
            return (game.currentLabel == "Login" || game.currentLabel == "Select") ? Root.trueString : Root.falseString;
        }

        // This function returns whether the Log-in screen is on its Servers frame.
        public static function serverLabel():String
        {
            return (game.mcLogin.currentLabel == "Servers") ? Root.trueString : Root.falseString;
        }

        // This function returns whether the game is on its Game frame.
        public static function gameLabel():String
        {
            return (game.currentLabel == "Game") ? Root.trueString : Root.falseString;
        }

        // This function returns whether the game's interface is up, read from the chat field of the chat mode in use.
        public static function inGame():String
        {
            if (game.intChatMode)
            {
                return game.ui.mcInterface.ncText.visible ? Root.trueString : Root.falseString;
            }
            else
            {
                return game.ui.mcInterface.te.visible ? Root.trueString : Root.falseString;
            }
        }

        // This function returns whether the connection screen is showing.
        public static function inConnStage():String
        {
            return (game.mcConnDetail.stage != null) ? Root.trueString : Root.falseString;
        }

        // This function tells C# when the Log-in or Server Selection screen comes or goes, so Private Mode can keep it
        // out of screen captures. It calls C# only on a change.
        public static function setLoginScreenShown(shown:Boolean):void
        {
            if (shown != loginScreenShown)
            {
                loginScreenShown = shown;
                ExternalInterface.call("loginScreen", shown ? "true" : "false");
            }
        }

        // This function starts timing a server round trip.
        public static function startLatencyTimer():void
        {
            latency = new Date().getTime();
        }

        // This function ends the round trip started by startLatencyTimer and sends its length to C# as "ping".
        public static function stopLatencyTimer():void
        {
            latency = latency - new Date().getTime();
            latency = Math.abs(latency);

            if (Root.DebugMode)
            {
                trace("DEBUG: " + latency + " ms");
            }
            else
            {
                ExternalInterface.call("ping", latency);
            }
        }

        // #endregion
    }
}
