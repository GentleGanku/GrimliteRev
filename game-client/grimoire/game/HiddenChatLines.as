package grimoire.game
{
    import flash.display.DisplayObject;
    import flash.display.DisplayObjectContainer;
    import flash.text.TextField;
    import grimoire.Root;

    // Chat lines Camouflage keeps out of sight: the bot's /help hint and the list /help prints. Chat2 lets them go
    // entirely: their clips are emptied and the chat is rebuilt without gaps. The classic chat (the game's default) keeps
    // its history private, so its lines are blanked in place and leave empty space until newer lines push them out; a
    // line it draws again when scrolled back into view is blanked as it's added.
    public class HiddenChatLines
    {
        // #region Fields

        private static var game:* = Root.Game;
        // The texts to hide, without whitespace, so a line split across fields or wrapped still matches.
        private static var fragments:Array = [];

        // #endregion

        // #region Methods

        // This function hides the lines already in chat that contain any of the texts (a JSON array of strings), and keeps
        // hiding them as the chat draws them again until stop is called.
        public static function hide(json:String):void
        {
            fragments = [];
            try
            {
                for each (var text:String in (JSON.parse(json) as Array))
                {
                    fragments.push(squeeze(text));
                }
            }
            catch (e:Error)
            {
            }
            if (fragments.length == 0 || game.ui == null)
            {
                return;
            }
            if (game.intChatMode == 1)
            {
                removeFromChat2();
            }
            else
            {
                var lines:* = classicLines();
                if (lines is DisplayObjectContainer)
                {
                    for (var i:int = 0; i < lines.numChildren; i++)
                    {
                        blankIfHidden(lines.getChildAt(i));
                    }
                }
            }
        }

        public static function stop():void
        {
            fragments = [];
        }

        // Root calls this for everything added to the game. While nothing is hidden it costs one check.
        public static function onAdded(target:*):void
        {
            if (fragments.length == 0 || game.ui == null || target.parent == null)
            {
                return;
            }
            if (target.parent == classicLines())
            {
                blankIfHidden(target);
            }
            else if (target.parent == chat2Lines() && matches(textOf(target)))
            {
                emptyMessage(target.parent, target.id);
            }
        }

        private static function removeFromChat2():void
        {
            var lines:* = chat2Lines();
            if (!(lines is DisplayObjectContainer))
            {
                return;
            }
            var found:Boolean = false;
            for (var i:int = 0; i < lines.numChildren; i++)
            {
                var line:* = lines.getChildAt(i);
                if (line.id != null && matches(textOf(line)))
                {
                    emptyMessage(lines, line.id);
                    found = true;
                }
            }
            if (found)
            {
                game.chatF.rebuild();
            }
        }

        // This function empties every clip of one Chat2 message: its text and, when timestamps are on, its time.
        private static function emptyMessage(lines:*, id:*):void
        {
            for (var i:int = 0; i < lines.numChildren; i++)
            {
                var clip:* = lines.getChildAt(i);
                if (clip.id == id && clip is DisplayObjectContainer)
                {
                    while (clip.numChildren > 0)
                    {
                        clip.removeChildAt(0);
                    }
                }
            }
        }

        private static function blankIfHidden(line:*):void
        {
            if (matches(textOf(line)))
            {
                blank(line);
            }
        }

        private static function blank(obj:DisplayObject):void
        {
            if (obj is TextField)
            {
                TextField(obj).text = "";
            }
            else if (obj is DisplayObjectContainer)
            {
                var container:DisplayObjectContainer = DisplayObjectContainer(obj);
                for (var i:int = 0; i < container.numChildren; i++)
                {
                    blank(container.getChildAt(i));
                }
            }
        }

        private static function matches(text:String):Boolean
        {
            var squeezed:String = squeeze(text);
            for each (var fragment:String in fragments)
            {
                if (fragment.length > 0 && squeezed.indexOf(fragment) > -1)
                {
                    return true;
                }
            }
            return false;
        }

        private static function textOf(obj:*):String
        {
            if (obj is TextField)
            {
                return TextField(obj).text;
            }
            var text:String = "";
            if (obj is DisplayObjectContainer)
            {
                for (var i:int = 0; i < obj.numChildren; i++)
                {
                    text += textOf(obj.getChildAt(i));
                }
            }
            return text;
        }

        private static function squeeze(text:String):String
        {
            return (text == null) ? "" : text.replace(/\s+/g, "");
        }

        private static function chat2Lines():*
        {
            return (game.ui.nc == null) ? null : game.ui.nc.ncTextLine;
        }

        private static function classicLines():*
        {
            return (game.ui.mcInterface == null) ? null : game.ui.mcInterface.t1;
        }

        // #endregion
    }
}
