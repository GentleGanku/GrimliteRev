package grimoire.modifiers
{
    import flash.display.DisplayObject;
    import flash.display.Shape;
    import flash.display.Sprite;
    import flash.events.MouseEvent;
    import flash.external.ExternalInterface;
    import flash.geom.Point;
    import flash.geom.Rectangle;
    import flash.text.TextField;
    import flash.text.TextFieldAutoSize;
    import flash.text.TextFormat;
    import flash.utils.Dictionary;

    // The Ping Indicator: on the Server Selection screen, a bullet in each server's ping colour sits in front of its name,
    // from the latency C# measured (ServerDirectory), and hovering the row shows the value
    // in a tooltip. Camouflage turns it off. The bullet is drawn rather than typed, since the names use an embedded font
    // with no bullet glyph, and the tooltip is the bridge's own, since the game shows none on its server rows. The game
    // builds the rows in the ServerList's constructor, and the list reaches the game's ADDED listener with them filled in;
    // Refresh builds a new ServerList, which arrives the same way.
    public class PingIndicator
    {
        // #region Fields

        // The same bands as the Ping Monitor: up to 100 ms, up to 200 ms, slower, and grey when unknown.
        private static const FAST:uint = 0x32CD32;
        private static const FAIR:uint = 0xFFA500;
        private static const SLOW:uint = 0xFF4040;
        private static const UNKNOWN:uint = 0x8C8C8C;
        private static const RADIUS:Number = 4;
        // The space between the bullet's room and the name.
        private static const GAP:Number = 5;
        // How far the bullet sits left of where the name used to start, towards the icon.
        private static const LEAN:Number = 3;
        private static const BULLET_NAME:String = "grimPing";
        // The game area the tooltip stays inside.
        private static const AREA_WIDTH:Number = 960;
        private static const AREA_HEIGHT:Number = 550;
        private static const TIP_PADDING_X:Number = 6;
        private static const TIP_PADDING_Y:Number = 3;

        // The ServerList on screen, the one refresh re-marks.
        private static var current:*;
        // Each marked row's name position before the bullet and its ping, weakly keyed so a closed list can be collected.
        private static var marked:Dictionary = new Dictionary(true);
        private static var tip:Sprite;
        private static var tipText:TextField;

        // #endregion

        // #region Methods

        // Root calls this when a ServerList is added to the game (Server Selection, and again after its Refresh).
        public static function onListAdded(list:*):void
        {
            current = list;
            markAll(list);
        }

        // This function takes the bullets off the list on screen and puts them back with C#'s current answer, for when
        // Camouflage is turned on or off, or newer pings come in, while the list is showing.
        public static function refresh():void
        {
            if (current == null || current.stage == null || current.iList == null)
            {
                return;
            }
            var rows:* = current.iList;
            for (var i:int = 0; i < rows.numChildren; i++)
            {
                unmark(rows.getChildAt(i));
            }
            markAll(current);
        }

        // This function asks C# for the pings once and marks every row of the list that doesn't have a bullet yet.
        private static function markAll(list:*):void
        {
            if (list == null || list.iList == null)
            {
                return;
            }
            var state:Object = fetch();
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

        // This function puts the bullet where the name's first letter was, leaning a little towards the icon, and moves the
        // name right by the bullet and a gap.
        // Both are measured from parts the game lays out the same on every row (the name field and the bar behind the
        // row), not from the server-type icons, which differ in size and placement, so the bullets line up in one column,
        // level with the middle of each bar, and the names stay in one column after them.
        private static function mark(row:*, ping:int):void
        {
            var name:DisplayObject = row.tName as DisplayObject;
            var field:TextField = (name == null) ? null : row.tName.ti as TextField;
            if (field == null)
            {
                return;
            }
            var firstLetter:Rectangle = (field.length > 0) ? field.getCharBoundaries(0) : null;
            var letterX:Number = (firstLetter != null) ? firstLetter.x : 2;
            var textStart:Number = row.globalToLocal(field.localToGlobal(new Point(letterX, 0))).x;
            var bar:DisplayObject = ("bgOn" in row) ? row.bgOn as DisplayObject : null;
            var box:Rectangle = (bar != null) ? bar.getBounds(row) : row.getBounds(row);
            marked[row] = {nameX: name.x, ping: ping};
            name.x += RADIUS * 2 + GAP;
            var dot:Shape = new Shape();
            dot.name = BULLET_NAME;
            dot.graphics.beginFill(ping < 0 ? UNKNOWN : (ping <= 100 ? FAST : (ping <= 200 ? FAIR : SLOW)));
            dot.graphics.drawCircle(0, 0, RADIUS);
            dot.graphics.endFill();
            dot.x = textStart + RADIUS - LEAN;
            dot.y = box.y + box.height / 2;
            row.addChild(dot);
            row.addEventListener(MouseEvent.MOUSE_OVER, onRowOver, false, 0, true);
            row.addEventListener(MouseEvent.MOUSE_MOVE, onRowMove, false, 0, true);
            row.addEventListener(MouseEvent.MOUSE_OUT, onRowOut, false, 0, true);
        }

        private static function unmark(row:*):void
        {
            var before:Object = marked[row];
            if (before == null)
            {
                return;
            }
            var dot:DisplayObject = row.getChildByName(BULLET_NAME);
            if (dot != null)
            {
                row.removeChild(dot);
            }
            row.tName.x = before.nameX;
            row.removeEventListener(MouseEvent.MOUSE_OVER, onRowOver);
            row.removeEventListener(MouseEvent.MOUSE_MOVE, onRowMove);
            row.removeEventListener(MouseEvent.MOUSE_OUT, onRowOut);
            hideTip();
            delete marked[row];
        }

        private static function onRowOver(e:MouseEvent):void
        {
            var row:* = e.currentTarget;
            var info:Object = marked[row];
            if ((info == null) || (row.parent == null) || (row.parent.parent == null))
            {
                return;
            }
            showTip(row.parent.parent, (info.ping < 0) ? "Ping: unknown." : "Ping: " + info.ping + " ms.", e.stageX, e.stageY);
        }

        private static function onRowMove(e:MouseEvent):void
        {
            if ((tip != null) && tip.visible)
            {
                placeTip(e.stageX, e.stageY);
            }
        }

        private static function onRowOut(e:MouseEvent):void
        {
            hideTip();
        }

        // This function shows the tooltip on top of the server list: a dark translucent box with a thin light border and
        // white text, like the game's own tooltips, which can't be used on the login screen.
        private static function showTip(list:*, text:String, stageX:Number, stageY:Number):void
        {
            if (tip == null)
            {
                tip = new Sprite();
                tip.mouseEnabled = false;
                tip.mouseChildren = false;
                tipText = new TextField();
                tipText.selectable = false;
                tipText.autoSize = TextFieldAutoSize.LEFT;
                tipText.defaultTextFormat = new TextFormat("Arial", 12, 0xFFFFFF);
                tipText.x = TIP_PADDING_X;
                tipText.y = TIP_PADDING_Y;
                tip.addChild(tipText);
            }
            tipText.text = text;
            tip.graphics.clear();
            tip.graphics.lineStyle(1, 0xCCCCCC, 0.9);
            tip.graphics.beginFill(0x000000, 0.8);
            tip.graphics.drawRoundRect(0, 0, tipText.width + TIP_PADDING_X * 2, tipText.height + TIP_PADDING_Y * 2, 6, 6);
            tip.graphics.endFill();
            list.addChild(tip);
            tip.visible = true;
            placeTip(stageX, stageY);
        }

        // This function puts the tooltip above the cursor and centred on it, kept inside the game area, and below the
        // cursor when there's no room above.
        private static function placeTip(stageX:Number, stageY:Number):void
        {
            if (tip.parent == null)
            {
                return;
            }
            var x:Number = Math.max(0, Math.min(stageX - tip.width / 2, AREA_WIDTH - tip.width));
            var y:Number = stageY - tip.height - 15;
            if (y < 0)
            {
                y = Math.min(stageY + 20, AREA_HEIGHT - tip.height);
            }
            var local:Point = tip.parent.globalToLocal(new Point(x, y));
            tip.x = local.x;
            tip.y = local.y;
        }

        private static function hideTip():void
        {
            if (tip != null)
            {
                tip.visible = false;
            }
        }

        // #endregion
    }
}
