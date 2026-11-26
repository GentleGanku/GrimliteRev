package grimoire.network
{
    import flash.external.ExternalInterface;
    import grimoire.Root;
    import grimoire.game.Bank;
    import grimoire.modifiers.AntiAfk;

    // The traffic between C# and the game: SmartFox messages forwarded to C#, packets C# injects into the game, and
    // the dotted game-object paths C# reads, writes and calls.
    public class Packets
    {
        // #region Fields

        private static const RECEIVED_PREFIX:String = "[ RECEIVED ]: ";
        // Most traffic is received, so that prefix is tried first.
        private static const DEBUG_PREFIXES:Array = [RECEIVED_PREFIX, "[Sending - STR]: ", "[Sending - JSON]: ", "[Sending]: "];
        private static var _handler:*;

        // #endregion

        // #region Methods

        // This function forwards each SmartFox debug message to C# once, as "xtPacket" for extension messages and
        // "packet" for the rest, after noting the login state and the player's own AFK request.
        public static function onDebugMessage(e:*):void
        {
            var message:String = e.params.message;
            var packet:String = filter(message);
            if ((message.indexOf("[Sending - STR]: %xt%zm%afk%") > -1) && (message.indexOf("%true%") > -1))
            {
                AntiAfk.onManualAfk();
            }
            else if (message.indexOf("%xt%loginResponse%") > -1)
            {
                Bank.loaded = false;
            }
            else if (message.indexOf('"cmd":"loadInventoryBig"') > -1)
            {
                Root.isLoggedIn = true;
            }
            else if (message.indexOf("<msg t='sys'><body action='logout' r='0'></body></msg>") > -1)
            {
                Root.isLoggedIn = false;
            }

            forward((message.indexOf("%xt%zm%") > -1) ? "xtPacket" : "packet", packet);
        }

        // This function sends each extension response to C# as "pext", after passing uotls updates to Anti-AFK.
        public static function onExtensionResponse(packet:*):void
        {
            if (packet.params.type == "str")
            {
                if (packet.params.dataObj[0] == "uotls")
                {
                    AntiAfk.onUserUpdate(packet.params.dataObj[2], packet.params.dataObj[3]);
                }
            }

            if (Root.DebugMode)
            {
                trace("DEBUG: " + JSON.stringify(packet));
            }
            else
            {
                ExternalInterface.call("pext", JSON.stringify(packet));
            }
        }

        // This function hands a packet to the game as if the server sent it; type is "xml", "json" or "str".
        public static function sendClientPacket(packet:String, type:String):void
        {
            var cls:Class;
            if (_handler == null)
            {
                cls = Class(Root.gameDomain.getDefinition("it.gotoandplay.smartfoxserver.handlers.ExtHandler"));
                _handler = new cls(Root.Game.sfc);
            }
            if (type == "xml")
            {
                xmlReceived(packet);
            }
            else if (type == "json")
            {
                jsonReceived(packet);
            }
            else if (type == "str")
            {
                strReceived(packet);
            }
        }

        // This function hands an XML packet to the game's extension handler.
        public static function xmlReceived(packet:String):void
        {
            _handler.handleMessage(new XML(packet), "xml");
        }

        // This function hands a JSON packet's body to the game's extension handler.
        public static function jsonReceived(packet:String):void
        {
            _handler.handleMessage(JSON.parse(packet)["b"], "json");
        }

        // This function hands an XT packet, split at its % marks, to the game's extension handler.
        public static function strReceived(packet:String):void
        {
            var array:Array = packet.substr(1, (packet.length - 2)).split("%");
            _handler.handleMessage(array.splice(1, (array.length - 1)), "str");
        }

        // This function calls the game function at a dotted path and returns its result as JSON.
        public static function callGameFunction(path:String, ... args):String
        {
            var parts:Array = path.split(".");
            var funcName:String = parts.pop();
            var obj:* = _getObjectA(Root.Game, parts);
            var func:Function = (obj[funcName] as Function);
            return JSON.stringify(func.apply(null, args));
        }

        // This function returns, as JSON, the selector path read from each element of the array at a dotted path.
        public static function selectArrayObjects(path:String, selector:String):String
        {
            var obj:* = _getObjectS(Root.Game, path);
            if ((!(obj is Array)))
            {
                return "";
            }
            var array:Array = (obj as Array);
            var narray:Array = new Array();
            var j:int;
            while (j < array.length)
            {
                narray.push(_getObjectS(array[j], selector));
                j++;
            }
            return JSON.stringify(narray);
        }

        // This function returns the object reached from root through the path's parts.
        public static function _getObjectA(root:*, parts:Array):*
        {
            var i:int;
            var obj:* = root;
            i = 0;
            while (i < parts.length)
            {
                obj = obj[parts[i]];
                i++;
            }
            return obj;
        }

        // This function returns the object reached from root through a dotted path.
        public static function _getObjectS(root:*, path:String):*
        {
            return _getObjectA(root, path.split("."));
        }

        // This function returns the game object at a dotted path as JSON.
        public static function getGameObject(path:String):String
        {
            var obj:* = _getObjectS(Root.Game, path);
            return JSON.stringify(obj);
        }

        // This function returns a static member of the game's document class, such as "loginInfo.strUsername", as JSON.
        public static function getGameObjectS(path:String):String
        {
            return JSON.stringify(_getObjectS(Root.gameDomain.getDefinition("Game"), path));
        }

        // This function sets the game object at a dotted path.
        public static function setGameObject(path:String, value:*):void
        {
            var parts:Array = path.split(".");
            var varName:String = parts.pop();
            var obj:* = _getObjectA(Root.Game, parts);
            obj[varName] = value;
        }

        // This function returns "true" when the game object at a dotted path is null or can't be reached.
        public static function isNull(path:String):String
        {
            try
            {
                return (_getObjectS(Root.Game, path) == null).toString();
            }
            catch (ex:Error) {}
            return "true";
        }

        // This function strips SmartFox's debug prefix and the ", (len: n)" after a received message. Only the ends are
        // touched, so a chat line quoting a marker arrives whole.
        private static function filter(message:String):String
        {
            var prefix:String;
            var end:int;
            for each (prefix in DEBUG_PREFIXES)
            {
                if (message.lastIndexOf(prefix, 0) == 0)
                {
                    message = message.substr(prefix.length);
                    if (prefix == RECEIVED_PREFIX)
                    {
                        end = message.lastIndexOf(", (len: ");
                        if (end > -1)
                        {
                            message = message.slice(0, end);
                        }
                    }
                    return message;
                }
            }
            return message;
        }

        // This function sends a packet to C# under the given call name, or traces it in debug mode.
        private static function forward(name:String, packet:String):void
        {
            if (Root.DebugMode)
            {
                trace("DEBUG: " + packet);
            }
            else
            {
                ExternalInterface.call(name, packet);
            }
        }

        // #endregion
    }
}
