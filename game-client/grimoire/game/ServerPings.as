package grimoire.game
{
    import flash.display.DisplayObject;
    import flash.external.ExternalInterface;
    import flash.text.TextField;
    import flash.text.TextFieldAutoSize;
    import flash.text.TextFormat;
    import flash.utils.Dictionary;
    import grimoire.Root;

    // The Ping Indicator: on the Server Selection screen, each server's row shows its latency in milliseconds, measured
    // once by C# when the app opened (ServerDirectory). Rows of servers that weren't measured show nothing.
    public class ServerPings
    {
        // #region Fields

        // The same bands as the Ping Monitor: up to 100 ms, up to 200 ms, and slower.
        private static const FAST:uint = 0x32CD32;
        private static const FAIR:uint = 0xFFA500;
        private static const SLOW:uint = 0xFF4040;
        private static const FIELD_NAME:String = "grimPing";

        private static var game:* = Root.Game;
        // Server name to ping, fetched from C# each time the server list appears; null while it isn't shown.
        private static var pings:Object;
        // Rows already given a ping field, weakly keyed so a closed list can be collected.
        private static var stamped:Dictionary = new Dictionary(true);

        // #endregion

        // #region Methods

        // This function adds the ping to rows that don't have it yet. Root calls it every frame; away from the Server
        // Selection screen it costs a few property reads.
        public static function update():void
        {
            var login:* = game.mcLogin;
            var list:* = (login != null && login.stage != null) ? login.sl : null;
            if (list == null || list.iList == null)
            {
                pings = null;
                return;
            }
            if (pings == null)
            {
                pings = fetch();
                if (pings == null)
                {
                    return;
                }
            }
            var rows:* = list.iList;
            for (var i:int = 0; i < rows.numChildren; i++)
            {
                var row:* = rows.getChildAt(i);
                if (stamped[row] || row.obj == null || !pings.hasOwnProperty(row.obj.sName))
                {
                    continue;
                }
                stamped[row] = true;
                addField(row, int(pings[row.obj.sName]));
            }
        }

        private static function fetch():Object
        {
            try
            {
                var json:String = String(ExternalInterface.call("getServerPings"));
                return (json && json != "null") ? JSON.parse(json) : null;
            }
            catch (e:Error)
            {
            }
            return null;
        }

        // This function puts the ping at the right of the row, just left of the population and language, and centred
        // on the server name's line. An unmeasured server (-1) gets no field.
        private static function addField(row:*, ping:int):void
        {
            if (ping < 0 || row.getChildByName(FIELD_NAME) != null)
            {
                return;
            }
            var field:TextField = new TextField();
            field.name = FIELD_NAME;
            field.selectable = false;
            field.mouseEnabled = false;
            field.autoSize = TextFieldAutoSize.RIGHT;
            field.defaultTextFormat = new TextFormat("Arial", 11, ping <= 100 ? FAST : (ping <= 200 ? FAIR : SLOW), true);
            field.text = ping + " ms";
            var pop:DisplayObject = row.mcPop as DisplayObject;
            var right:Number = (pop != null) ? pop.x - 4 : row.width - 8;
            field.x = right - field.width;
            var name:DisplayObject = row.tName as DisplayObject;
            field.y = (name != null) ? name.y + (name.height - field.height) / 2 : (row.height - field.height) / 2;
            row.addChild(field);
        }

        // #endregion
    }
}
