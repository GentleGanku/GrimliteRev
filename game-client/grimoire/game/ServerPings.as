package grimoire.game
{
    import flash.events.Event;
    import flash.external.ExternalInterface;
    import flash.text.Font;
    import flash.text.TextField;
    import flash.utils.Dictionary;
    import grimoire.Root;

    // The Ping Indicator: on the Server Selection screen, each server's name starts with a bullet in its ping colour,
    // from the latency C# measured when the app opened (ServerDirectory). The bullet is part of the name's own text, so
    // the name keeps the game's font and colour, and the row's tooltip gains the value in milliseconds. Camouflage turns
    // the indicator off.
    public class ServerPings
    {
        // #region Fields

        // The same bands as the Ping Monitor: up to 100 ms, up to 200 ms, slower, and grey when unknown.
        private static const FAST:uint = 0x32CD32;
        private static const FAIR:uint = 0xFFA500;
        private static const SLOW:uint = 0xFF4040;
        private static const UNKNOWN:uint = 0x8C8C8C;

        private static var game:* = Root.Game;
        // Whether a pass over the list is waiting for the next frame.
        private static var pending:Boolean = false;
        // Each marked row's name text and tooltip before the bullet, weakly keyed so a closed list can be collected.
        private static var marked:Dictionary = new Dictionary(true);
        // The bullet character, chosen once for the font the server names use.
        private static var bullet:String;

        // #endregion

        // #region Methods

        // Root calls this for everything added to the game. The server list adds its rows before filling them in, so a
        // row added to it starts one pass over the whole list on the next frame, when every row has its server.
        public static function onAdded(target:*):void
        {
            if (pending || target.parent == null || target.parent.name != "iList")
            {
                return;
            }
            var list:* = serverList();
            if (list != null && target.parent == list.iList)
            {
                pending = true;
                game.addEventListener(Event.ENTER_FRAME, onNextFrame);
            }
        }

        // This function takes the bullets off the open list and puts them back with C#'s current answer, for when
        // Camouflage is turned on or off while the list is showing.
        public static function refresh():void
        {
            var list:* = serverList();
            if (list == null)
            {
                return;
            }
            var rows:* = list.iList;
            for (var i:int = 0; i < rows.numChildren; i++)
            {
                unmark(rows.getChildAt(i));
            }
            markAll();
        }

        private static function onNextFrame(e:Event):void
        {
            game.removeEventListener(Event.ENTER_FRAME, onNextFrame);
            pending = false;
            markAll();
        }

        // This function asks C# for the pings once and marks every row of the open list that doesn't have a bullet yet.
        private static function markAll():void
        {
            var list:* = serverList();
            if (list == null)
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

        // This function puts the bullet in front of the name inside the field's own HTML, so the name keeps the font and
        // colour the game gave it (gold for member servers). If the name isn't found there, the field is rewritten with
        // the bullet and the name in the field's colour.
        private static function mark(row:*, ping:int):void
        {
            var field:TextField = row.tName.ti as TextField;
            if (field == null)
            {
                return;
            }
            marked[row] = {html: field.htmlText, tooltip: row.ttStr};
            var colour:uint = ping < 0 ? UNKNOWN : (ping <= 100 ? FAST : (ping <= 200 ? FAIR : SLOW));
            var dot:String = "<font color=\"#" + hex(colour) + "\">" + bulletFor(field) + "</font> ";
            var name:String = escape(field.text);
            var html:String = field.htmlText;
            var at:int = (name.length > 0) ? html.indexOf(name) : -1;
            if (at > -1)
            {
                field.htmlText = html.substr(0, at) + dot + html.substr(at);
            }
            else
            {
                field.htmlText = dot + "<font color=\"#" + hex(field.textColor) + "\">" + name + "</font>";
            }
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
            row.tName.ti.htmlText = before.html;
            row.ttStr = before.tooltip;
            delete marked[row];
        }

        // This function picks "●", or "•" when the names use an embedded font that lacks it.
        private static function bulletFor(field:TextField):String
        {
            if (bullet == null)
            {
                bullet = "●";
                if (field.embedFonts)
                {
                    var fontName:String = field.getTextFormat().font;
                    for each (var font:Font in Font.enumerateFonts(false))
                    {
                        if (font.fontName == fontName)
                        {
                            bullet = font.hasGlyphs("●") ? "●" : "•";
                            break;
                        }
                    }
                }
            }
            return bullet;
        }

        private static function hex(colour:uint):String
        {
            return ("000000" + colour.toString(16).toUpperCase()).substr(-6);
        }

        private static function escape(text:String):String
        {
            return (text == null) ? "" : text.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
        }

        // #endregion
    }
}
