package grimoire.modifiers
{
    import flash.display.DisplayObject;
    import flash.display.DisplayObjectContainer;
    import flash.events.KeyboardEvent;
    import flash.events.MouseEvent;
    import flash.external.ExternalInterface;
    import flash.text.TextField;
    import flash.ui.Keyboard;
    import grimoire.Root;

    // What the bridge adds to the chat: lines it handles before the game sends them (.ct travel, gullible, /join
    // map-1e99, the bot's / commands), and the lines Camouflage hides (the /help hint and list). Chat2 drops hidden
    // lines and rebuilds; the classic chat keeps its history private, so they are blanked in place.
    public class Chat
    {
        // #region Fields

        public static var cTravelTriggers:String = "";
        private static var game:* = Root.Game;
        private static var hookedInterface:*;
        // The texts to hide, without whitespace, so a line split across fields or wrapped still matches.
        private static var fragments:Array = [];

        // #endregion

        // #region Methods

        // This function puts the chat listeners on each chat input the game builds, ahead of the game's own. Root
        // calls it every frame, which costs a few property reads.
        public static function hookChat():void
        {
            var mci:* = (game.ui == null) ? null : game.ui.mcInterface;
            if ((mci == null) || (mci == hookedInterface))
            {
                return;
            }
            hookedInterface = mci;
            if (("ncText" in mci) && (mci.ncText != null))
            {
                mci.ncText.addEventListener(KeyboardEvent.KEY_DOWN, onChatKey, false, 1);
            }
            if (("te" in mci) && (mci.te != null))
            {
                mci.te.addEventListener(KeyboardEvent.KEY_DOWN, onChatKey, false, 1);
            }
            if (("ncSendText" in mci) && (mci.ncSendText != null))
            {
                mci.ncSendText.addEventListener(MouseEvent.CLICK, onChatSend, false, 1);
            }
        }

        // This function keeps the Custom Travel list: entries split by "|", each one's fields by "`".
        public static function loadTravelTriggers(triggers:String):void
        {
            cTravelTriggers = triggers;
        }

        // This function joins the Custom Travel entry named by a ".ct<number>" chat line.
        public static function gotoCustomTravel(text:String):void
        {
            if ((cTravelTriggers != "") && (cTravelTriggers != null))
            {
                var triggerList:Array = cTravelTriggers.split("|");
                var travelIndex:int = text.split("t")[1];
                if (travelIndex <= (triggerList.length - 1))
                {
                    var target:String = triggerList[travelIndex];
                    var travel:Array = target.split("`");
                    game.world.gotoTown(travel[1], travel[2], travel[3]);
                }
            }
        }

        // This function plays the gullible easter egg: a fake "gullible-1" room on the limbo map.
        public static function gullible():void
        {
            game.world.strAreaName = "gullible-1";
            game.updateAreaName();
            game.world.loadMap("town-limbo.swf");
            game.chatF.pushMsg("server", 'You joined "gullible-1"', "SERVER", "", 0);
        }

        // This function hides the chat lines holding any of the texts (a JSON array of strings), now and as the chat
        // draws them again, until stop is called.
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

        // This function stops hiding chat lines.
        public static function stop():void
        {
            fragments = [];
        }

        // This function hides a newly drawn chat line that holds a hidden text. Root calls it for everything added to
        // the game, so while nothing is hidden it costs one check.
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

        // This function runs before the game's Enter handler and stops the key when the line was handled here.
        private static function onChatKey(e:KeyboardEvent):void
        {
            if ((e.keyCode == Keyboard.ENTER) && handleChatLine(e.currentTarget))
            {
                e.stopImmediatePropagation();
            }
        }

        // This function runs before the game's Send button handler and stops the click when the line was handled here.
        private static function onChatSend(e:MouseEvent):void
        {
            if (handleChatLine(game.ui.mcInterface.ncText))
            {
                e.stopImmediatePropagation();
            }
        }

        // This function handles a chat line before the game sends it, and returns true when the game must not see it.
        // "/join map-1e99" still reaches the game, with a random room from 1001 to 99999.
        private static function handleChatLine(field:*):Boolean
        {
            var text:String = field.text;
            if (text.indexOf(".ct") == 0)
            {
                gotoCustomTravel(text);
                clearChat(field);
                return true;
            }
            if (text.indexOf("/join gullible") == 0)
            {
                gullible();
                return true;
            }
            if ((text.indexOf("/join ") == 0) && (text.indexOf("-") > -1) && (text.split("-")[1].indexOf("1e99") == 0))
            {
                text = text.split("-")[0] + "-" + (Math.floor(Math.random() * 98999) + 1001);
                field.text = text;
            }
            if ((text.indexOf("/") == 0) && (ExternalInterface.call("chatCommand", text.substr(1)) == true))
            {
                clearChat(field);
                return true;
            }
            return false;
        }

        // This function empties the chat input after its line was handled here.
        private static function clearChat(field:*):void
        {
            field.text = "";
            game.stage.focus = null;
        }

        // This function empties the hidden Chat2 messages and rebuilds the chat without gaps.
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

        // This function blanks a classic chat line when it holds a hidden text.
        private static function blankIfHidden(line:*):void
        {
            if (matches(textOf(line)))
            {
                blank(line);
            }
        }

        // This function empties every text field in obj and its children.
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

        // This function returns whether a text holds any hidden text, ignoring whitespace.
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

        // This function returns the text of obj's fields, joined in display order.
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

        // This function returns text without whitespace.
        private static function squeeze(text:String):String
        {
            return (text == null) ? "" : text.replace(/\s+/g, "");
        }

        // This function returns the clip holding Chat2's lines, or null.
        private static function chat2Lines():*
        {
            return (game.ui.nc == null) ? null : game.ui.nc.ncTextLine;
        }

        // This function returns the clip holding the classic chat's lines, or null.
        private static function classicLines():*
        {
            return (game.ui.mcInterface == null) ? null : game.ui.mcInterface.t1;
        }

        // #endregion
    }
}
