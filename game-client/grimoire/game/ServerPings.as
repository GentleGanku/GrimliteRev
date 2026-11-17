package grimoire.game
{
    import flash.display.DisplayObject;
    import flash.display.Shape;
    import flash.external.ExternalInterface;
    import flash.utils.Dictionary;
    import grimoire.Root;

    // The Ping Indicator: on the Server Selection screen, each server's row shows a coloured bullet between its server-type
    // icon and its name, from the latency C# measured when the app opened (ServerDirectory). The name moves right to
    // make room, and the row's tooltip gains the value in milliseconds. Camouflage turns the indicator off.
    public class ServerPings
    {
        // #region Fields

        // The same bands as the Ping Monitor: up to 100 ms, up to 200 ms, slower, and grey when unknown.
        private static const FAST:uint = 0x32CD32;
        private static const FAIR:uint = 0xFFA500;
        private static const SLOW:uint = 0xFF4040;
        private static const UNKNOWN:uint = 0x8C8C8C;
        private static const RADIUS:Number = 4;
        private static const SHIFT:Number = 12;
        private static const BULLET_NAME:String = "grimPing";

        private static var game:* = Root.Game;
        // C#'s answer ({ enabled, pings }), fetched once each time the server list appears; null while it isn't shown.
        private static var state:Object;
        // Each marked row's name position and tooltip before the bullet, weakly keyed so a closed list can be collected.
        private static var marked:Dictionary = new Dictionary(true);

        // #endregion

        // #region Methods

        // This function marks rows that don't have a bullet yet. Root calls it every frame; away from the Server Selection
        // screen it costs a few property reads.
        public static function update():void
        {
            var list:* = serverList();
            if (list == null)
            {
                state = null;
                return;
            }
            if (state == null)
            {
                state = fetch();
            }
            if (!state.enabled)
            {
                return;
            }
            var rows:* = list.iList;
            for (var i:int = 0; i < rows.numChildren; i++)
            {
                var row:* = rows.getChildAt(i);
                if (marked[row] == null && row.obj != null && row.tName != null)
                {
                    mark(row, state.pings.hasOwnProperty(row.obj.sName) ? int(state.pings[row.obj.sName]) : -1);
                }
            }
        }

        // This function takes the bullets off the open list and asks C# again on the next frame, for when Camouflage is
        // turned on or off while the list is showing.
        public static function refresh():void
        {
            var list:* = serverList();
            if (list != null)
            {
                var rows:* = list.iList;
                for (var i:int = 0; i < rows.numChildren; i++)
                {
                    unmark(rows.getChildAt(i));
                }
            }
            state = null;
        }

        private static function serverList():*
        {
            var login:* = game.mcLogin;
            var list:* = (login != null && login.stage != null) ? login.sl : null;
            return (list != null && list.iList != null) ? list : null;
        }

        private static function fetch():Object
        {
            try
            {
                var answer:Object = JSON.parse(String(ExternalInterface.call("getServerPings")));
                if (answer != null && answer.pings != null)
                {
                    return answer;
                }
            }
            catch (e:Error)
            {
            }
            return {enabled: false, pings: {}};
        }

        // This function draws the bullet where the name started and moves the name right by the bullet's room. The bullet
        // is centred on the name's line.
        private static function mark(row:*, ping:int):void
        {
            var name:DisplayObject = row.tName as DisplayObject;
            marked[row] = {nameX: name.x, tooltip: row.ttStr};
            var bullet:Shape = new Shape();
            bullet.name = BULLET_NAME;
            bullet.graphics.beginFill(ping < 0 ? UNKNOWN : (ping <= 100 ? FAST : (ping <= 200 ? FAIR : SLOW)));
            bullet.graphics.drawCircle(0, 0, RADIUS);
            bullet.graphics.endFill();
            bullet.x = name.x + RADIUS;
            bullet.y = name.y + name.height / 2;
            row.addChild(bullet);
            name.x += SHIFT;
            if (ping >= 0)
            {
                row.ttStr = (row.ttStr ? row.ttStr + " " : "") + "Ping: " + ping + " ms.";
            }
        }

        private static function unmark(row:*):void
        {
            var before:Object = marked[row];
            if (before == null)
            {
                return;
            }
            var bullet:DisplayObject = row.getChildByName(BULLET_NAME);
            if (bullet != null)
            {
                row.removeChild(bullet);
            }
            row.tName.x = before.nameX;
            row.ttStr = before.tooltip;
            delete marked[row];
        }

        // #endregion
    }
}
