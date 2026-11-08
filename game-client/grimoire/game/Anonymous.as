package grimoire.game
{
    import flash.display.DisplayObject;
    import flash.display.DisplayObjectContainer;
    import flash.events.Event;
    import flash.events.MouseEvent;
    import flash.text.TextField;
    import flash.text.TextFormat;
    import flash.utils.Dictionary;
    import flash.utils.getQualifiedClassName;
    import grimoire.Root;

    // Anonymous Mode hides the player's own identity from the screen. It only rewrites what is displayed and never changes
    // game data: objData.strUsername and the uoTree entries drive house editing, guild rank, the party menu and packets.
    public class Anonymous
    {
        // #region Fields

        // The veil uses three words: "You" for the player, "Anonymous" for what belongs to them (guild and house) and
        // "None" for gear. The room and the gold are the two exceptions.
        private static const LABEL:String = "You";
        private static const GUILD_LABEL:String = "Anonymous";
        private static const GUILD_TAG:String = "< " + GUILD_LABEL + " >";
        private static const HOUSE_LABEL:String = GUILD_LABEL + "'s House";
        private static const AFK_PREFIX:String = "<AFK>";
        private static const JOIN_NOTICE:String = "Joining ";
        private static const CHAR_PAGE_CLASS:String = "liteAssets.draw::charPage";
        private static const GEAR_LABEL:String = "None";
        private static const GOLD_LABEL:String = "0";
        // The char page's own text fields. Gear fields open the wiki when clicked, so veiled ones stop taking clicks.
        private static const PAGE_NAME_FIELDS:Array = ["txtUserName", "txtGuildName"];
        private static const PAGE_GEAR_FIELDS:Array = ["txtWeapon", "txtArmor", "txtHelm", "txtCape", "txtPet", "txtMisc"];
        // The character and pet the char page draws inside mcCharUI.mcBG.
        private static const PAGE_MODEL_CLASSES:Array = ["AvatarMC", "PetMC"];
        // Shown in place of the whole room, map name included.
        private static const ROOM_LABEL:String = "ko-fi.com/gentleganku";
        // The server's join message can arrive before strAreaName holds the new room, so the quoted room is matched by shape.
        private static const JOIN_MESSAGE:RegExp = /(You joined ")[^"]*-\d+(?=")/;
        // What may come before the speaker's name in a chat line: the classic chat's timestamp ("10:02 PM "), a channel tag
        // and a whisper's "From ". An emote line puts "*" before the name instead.
        private static const SPEAKER_PREFIX:RegExp = /^(\d{1,2}:\d{2} [AP]M )?(\[[^\]]*\] )?(From )?$/;
        private static const EMOTE_PREFIX:RegExp = /^(\d{1,2}:\d{2} [AP]M )?\*$/;
        // Panel fields are matched by instance name and whole text, so a longer name or an item name is never touched.
        private static const NAME_FIELDS:Object = { txtName: true, tName: true };
        private static const GUILD_FIELDS:Object = { tTitle: true };
        private static var game:* = Root.Game;
        private static var enabled:Boolean;
        private static var morphed:Boolean;
        private static var petHidden:Boolean;
        private static var targetVeiled:Boolean;
        // The real text of each veiled name field, weakly keyed so closed lists can be collected.
        private static var veiledNames:Dictionary = new Dictionary(true);
        // The player's own open char pages, each with the original text of its veiled fields, weakly keyed.
        private static var ownPages:Dictionary = new Dictionary(true);
        // Each chat field where the player was veiled as the speaker, with where the name starts and the name as shown.
        private static var veiledSpeakers:Dictionary = new Dictionary(true);
        // Each veiled join message's field, with where the room starts, the room and what was shown. Weak keys drop the lines
        // the chat has let go of; the rest get their room back when the mode is turned off.
        private static var veiledJoins:Dictionary = new Dictionary(true);
        private static var hookedFrame:*;

        // #endregion

        // #region Methods

        // This function turns the mode on or off.
        public static function setMode(enable:Boolean = true):void
        {
            Root.ShouldBeAnonymous = enable ? Root.trueString : Root.falseString;
            if (enable == enabled)
            {
                return;
            }

            enabled = enable;
            if (enable)
            {
                game.addEventListener(Event.EXIT_FRAME, onExitFrame);
                veilChat();
                stamp();
            }
            else
            {
                game.removeEventListener(Event.EXIT_FRAME, onExitFrame);
                restore();
            }
        }

        // This function veils a chat line while the game attaches it. Chat2 reads each line's height when it places the next
        // one, so a later swap would leave a line that wrapped overlapping the one below it.
        public static function onAdded(e:Event):void
        {
            if ((!enabled) || (game.ui == null))
            {
                return;
            }
            var parent:* = e.target.parent;
            if ((parent == chat2Lines()) || (parent == classicLines()))
            {
                veilLine(e.target);
            }
        }

        // This function runs after frame scripts and before the frame is drawn, so text the game wrote earlier in the frame
        // is replaced before it can appear. It runs only while the mode is on.
        private static function onExitFrame(e:Event):void
        {
            stamp();
        }

        // This function returns the player's lowercase name, or null before login. sfc.myUserName is never faked, so it
        // stays correct even when the Bot Manager's Change Name has overwritten objData.strUsername.
        private static function ownName():String
        {
            var name:String = game.sfc.myUserName;
            return ((name == null) || (name.length == 0)) ? null : name.toLowerCase();
        }

        // This function returns the player's lowercase guild name, or null without a guild.
        private static function guildName():String
        {
            if ((game.world == null) || (game.world.myAvatar == null) || (game.world.myAvatar.objData == null))
            {
                return null;
            }
            var guild:* = game.world.myAvatar.objData.guild;
            return ((guild == null) || (guild.Name == null)) ? null : String(guild.Name).toLowerCase();
        }

        // This function returns the lowercase room as the game displays it. A party room is "map-1234:party", and
        // updateAreaName shows only the part before the colon.
        private static function roomName():String
        {
            if ((game.world == null) || (game.world.strAreaName == null))
            {
                return null;
            }
            return game.world.strAreaName.split(":")[0].toLowerCase();
        }

        // This function rewrites every surface the game may have redrawn. Each part can meet missing objects, because the
        // mode stays on through logins and map loads.
        private static function stamp():void
        {
            var name:String = ownName();
            if ((name == null) || (game.world == null))
            {
                return;
            }

            var avatar:* = game.world.myAvatar;
            if ((avatar != null) && (avatar.pMC != null))
            {
                stampAvatar(avatar.pMC);
                stampPet(avatar);
            }
            if (game.ui != null)
            {
                stampPortraits(avatar, name);
                stampRoom();
                stampGold();
                stampPanels(name);
            }
            stampCopies(name);
            stampJoinNotice();
            stampHouse(name);
        }

        // This function veils the room in the "Joining ..." notice that World.gotoTown and the travel menu show through
        // MsgBox.notify. The notice hides itself after a moment, so nothing is put back when the mode is turned off.
        private static function stampJoinNotice():void
        {
            var box:* = game.MsgBox;
            if ((box == null) || (!box.visible) || (box.mcNoticeBubble == null) || (box.mcNoticeBubble.strNotice == null))
            {
                return;
            }
            var field:* = box.mcNoticeBubble.strNotice;
            if (field.text.indexOf(JOIN_NOTICE) == 0)
            {
                setText(field, JOIN_NOTICE + veiledRoom(field.text.substr(JOIN_NOTICE.length)));
            }
        }

        // This function hides the pet with the rest of the character. The game shows it again on map joins and equips.
        private static function stampPet(avatar:*):void
        {
            if ((avatar.petMC != null) && avatar.petMC.visible)
            {
                avatar.hidePetMC();
                petHidden = avatar.petMC.stage != null;
            }
        }

        // This function veils the monsters that copy the player on bChar maps, which World creates with the player's name.
        private static function stampCopies(name:String):void
        {
            if ((!copiesPlayer()) || (game.world.monsters == null))
            {
                return;
            }
            for (var i:int = 0; i < game.world.monsters.length; i++)
            {
                var monster:* = game.world.monsters[i];
                if ((monster.pMC != null) && (monster.pMC.pname != null) && (monster.pMC.pname.ti.text.toLowerCase() == name))
                {
                    monster.pMC.pname.ti.text = LABEL;
                }
            }
        }

        private static function copiesPlayer():Boolean
        {
            return (game.world.objExtra != null) && (Number(game.world.objExtra["bChar"]) == 1);
        }

        // This function veils the nameplate and hides the model, keeping track of whether the game wants a morph showing.
        private static function stampAvatar(pMC:*):void
        {
            if (pMC.pname != null)
            {
                setText(pMC.pname.ti, (pMC.pname.ti.text.indexOf(AFK_PREFIX) == 0) ? (AFK_PREFIX + " " + LABEL) : LABEL);
                setText(pMC.pname.tg, GUILD_TAG);
            }
            if (pMC.mcChar == null)
            {
                return;
            }

            var morph:DisplayObject = pMC.getChildByName("morphMC");
            if ((morph != null) && morph.visible)
            {
                morphed = true;
                morph.visible = false;
            }
            else if (pMC.mcChar.visible)
            {
                morphed = false;
            }
            pMC.mcChar.visible = false;
        }

        // This function veils the player's portrait, and the target portrait while it shows the player: when they target
        // themselves, or any target on a bChar map, where the game draws the player's head for it. The target's head comes
        // back only when that ends, since the game owns it the rest of the time.
        private static function stampPortraits(avatar:*, name:String):void
        {
            var portrait:* = game.ui.mcPortrait;
            if (portrait != null)
            {
                setText(portrait.strName, LABEL.toUpperCase());
                portrait.mcHead.visible = false;
            }

            var target:* = game.ui.mcPortraitTarget;
            if (target == null)
            {
                return;
            }
            var targetsSelf:Boolean = (avatar != null) && (avatar.target == avatar);
            if (targetsSelf || (target.strName.text.toLowerCase() == name))
            {
                setText(target.strName, LABEL.toUpperCase());
            }
            if (targetsSelf || ((avatar != null) && (avatar.target != null) && copiesPlayer()))
            {
                target.mcHead.visible = false;
                targetVeiled = true;
            }
            else if (targetVeiled)
            {
                target.mcHead.visible = true;
                targetVeiled = false;
            }
        }

        // This function replaces the room in the room label. The Bot Manager's custom area name has no room number, so it's
        // left alone.
        private static function stampRoom():void
        {
            var mcInterface:* = game.ui.mcInterface;
            if ((mcInterface == null) || (mcInterface.areaList == null) || (mcInterface.areaList.title == null))
            {
                return;
            }

            var room:String = roomName();
            var label:* = mcInterface.areaList.title.t1;
            if ((room != null) && (room.lastIndexOf("-") > -1) && (label.text.toLowerCase().indexOf(room) > -1))
            {
                label.htmlText = label.htmlText.split(game.world.strAreaName.split(":")[0]).join(veiledRoom(room));
            }
        }

        // This function veils the player's rows and guild in the open panels. Rows get their text after they're attached, and
        // OFrameMC keeps its list internal, so they're found through the display list on every frame.
        private static function stampPanels(name:String):void
        {
            var guild:String = guildName();
            var ui:* = game.ui;
            hookListClicks(ui.mcOFrame);
            if ((ui.mcInterface != null) && (ui.mcInterface.areaList != null))
            {
                veilPanel(ui.mcInterface.areaList.cnt, name, guild);
            }
            veilPanel(ui.mcOFrame, name, guild);
            if (ui.mcPopup != null)
            {
                veilPanel(ui.mcPopup.GuildBG, name, guild);
            }
            stampCharPages(name);
        }

        // This function watches the /who and roster lists for clicks. ui doesn't exist yet at the login screen, so it runs
        // from the frame stamp and not from setMode.
        private static function hookListClicks(frame:*):void
        {
            if (frame == hookedFrame)
            {
                return;
            }
            unhookListClicks();
            if (frame != null)
            {
                frame.addEventListener(MouseEvent.CLICK, onListClick, true);
                hookedFrame = frame;
            }
        }

        private static function unhookListClicks():void
        {
            if (hookedFrame != null)
            {
                hookedFrame.removeEventListener(MouseEvent.CLICK, onListClick, true);
                hookedFrame = null;
            }
        }

        // This function puts the real name back on the clicked row, in the capture phase, because OFrameMC.uNameClick builds
        // the row's menu from the visible text. The next frame stamp veils it again before anything is drawn.
        private static function onListClick(e:MouseEvent):void
        {
            var row:* = e.target;
            while ((row != null) && (row != e.currentTarget))
            {
                if (("txtName" in row) && (veiledNames[row.txtName] != null))
                {
                    row.txtName.text = veiledNames[row.txtName];
                    return;
                }
                row = row.parent;
            }
        }

        // This function veils the player's own char page, which the game adds to ui. A page is recognised by its name once
        // charPage.onCharPage fills it, which also fills the gear and adds the model. The pet loads later, so the model is
        // hidden on every frame. Other players' pages stay as they are, even when they share the player's guild.
        private static function stampCharPages(name:String):void
        {
            var ui:* = game.ui;
            for (var i:int = 0; i < ui.numChildren; i++)
            {
                var page:* = ui.getChildAt(i);
                if (getQualifiedClassName(page) != CHAR_PAGE_CLASS)
                {
                    continue;
                }
                if ((ownPages[page] == null) && (page.txtUserName.text.toLowerCase() == name))
                {
                    ownPages[page] = pageTexts(page);
                }
                if (ownPages[page] != null)
                {
                    veilCharPage(page);
                }
            }
        }

        private static function pageTexts(page:*):Object
        {
            var texts:Object = {};
            for each (var field:String in PAGE_NAME_FIELDS.concat(PAGE_GEAR_FIELDS))
            {
                texts[field] = page[field].text;
            }
            return texts;
        }

        private static function veilCharPage(page:*):void
        {
            setText(page.txtUserName, LABEL);
            setText(page.txtGuildName, GUILD_LABEL);
            for each (var gearField:String in PAGE_GEAR_FIELDS)
            {
                setText(page[gearField], GEAR_LABEL);
                page[gearField].mouseEnabled = false;
            }
            showPageModel(page, false);
        }

        private static function showPageModel(page:*, show:Boolean):void
        {
            if ((page.mcCharUI == null) || (page.mcCharUI.mcBG == null))
            {
                return;
            }
            var bg:* = page.mcCharUI.mcBG;
            for (var i:int = 0; i < bg.numChildren; i++)
            {
                var child:DisplayObject = bg.getChildAt(i);
                if (PAGE_MODEL_CLASSES.indexOf(getQualifiedClassName(child)) > -1)
                {
                    child.visible = show;
                }
            }
        }

        // This function shows the gold on the main interface as 0. The game writes it through setGoldDisplay.
        private static function stampGold():void
        {
            var mcInterface:* = game.ui.mcInterface;
            if ((mcInterface != null) && (mcInterface.mcGold != null))
            {
                setText(mcInterface.mcGold.strGold, GOLD_LABEL);
            }
        }

        // This function veils the label of the player's own house.
        private static function stampHouse(name:String):void
        {
            var house:* = game.world.objHouseData;
            var map:* = game.world.map;
            if ((house != null) && (map != null) && ("txtHouse" in map) && (house.unm == name))
            {
                setText(map.txtHouse, HOUSE_LABEL);
            }
        }

        // This function walks a visible panel and veils the fields that hold exactly the player's name or guild.
        private static function veilPanel(panel:*, name:String, guild:String):void
        {
            if ((!(panel is DisplayObjectContainer)) || (!panel.visible))
            {
                return;
            }
            for (var i:int = 0; i < panel.numChildren; i++)
            {
                var child:DisplayObject = panel.getChildAt(i);
                if (child is TextField)
                {
                    veilField(TextField(child), name, guild);
                }
                else
                {
                    veilPanel(child, name, guild);
                }
            }
        }

        private static function veilField(field:TextField, name:String, guild:String):void
        {
            var text:String = field.text.toLowerCase();
            if ((NAME_FIELDS[field.name] == true) && (text == name))
            {
                veiledNames[field] = field.text;
                field.text = LABEL;
            }
            else if ((GUILD_FIELDS[field.name] == true) && (text == guild))
            {
                field.text = GUILD_LABEL;
            }
        }

        // This function returns the clip that holds the lines of the new chat, which the game uses when bChatUI is on.
        private static function chat2Lines():*
        {
            return (game.ui.nc == null) ? null : game.ui.nc.ncTextLine;
        }

        // This function returns the clip that holds the lines of the classic chat, which is the game's default.
        private static function classicLines():*
        {
            return (game.ui.mcInterface == null) ? null : game.ui.mcInterface.t1;
        }

        // This function veils the lines already in the chat when the mode is turned on.
        private static function veilChat():void
        {
            if (game.ui != null)
            {
                veilLines(chat2Lines());
                veilLines(classicLines());
            }
        }

        private static function veilLines(lines:*):void
        {
            if (!(lines is DisplayObjectContainer))
            {
                return;
            }
            for (var i:int = 0; i < lines.numChildren; i++)
            {
                veilLine(lines.getChildAt(i));
            }
        }

        // This function veils the player as the speaker of a chat line, and the room in the server's join message. What
        // players write is left as it is, even when it names the player or a room. The text field sits directly in a Chat2
        // line and one clip deeper in a classic line, so the whole line is walked.
        private static function veilLine(line:*):void
        {
            var name:String = ownName();
            if ((name == null) || (!(line is DisplayObjectContainer)))
            {
                return;
            }
            for (var i:int = 0; i < line.numChildren; i++)
            {
                var child:DisplayObject = line.getChildAt(i);
                if (child is TextField)
                {
                    veilLineField(TextField(child), name);
                }
                else
                {
                    veilLine(child);
                }
            }
        }

        private static function veilLineField(field:TextField, name:String):void
        {
            veilSpeaker(field, name);
            var join:Object = JOIN_MESSAGE.exec(field.text);
            if (join != null)
            {
                var start:int = join.index + join[1].length;
                var room:String = join[0].substr(join[1].length);
                var shown:String = veiledRoom(room);
                replaceRange(field, start, join.index + join[0].length, shown);
                veiledJoins[field] = { start: start, room: room, shown: shown };
            }
        }

        // This function puts the room back in every join message the chat still holds, where the line still shows the veiled
        // room in that place. That includes lines a Chat2 filter tab has taken off screen, since Chat2 keeps them in its
        // messages and re-attaches the same line later. Lines the classic chat drops are rebuilt from the game's own text.
        private static function restoreJoins():void
        {
            for (var key:* in veiledJoins)
            {
                var field:TextField = TextField(key);
                var join:Object = veiledJoins[key];
                if (field.text.substr(join.start, join.shown.length) == join.shown)
                {
                    replaceRange(field, join.start, join.start + join.shown.length, join.room);
                }
            }
            veiledJoins = new Dictionary(true);
        }

        // This function veils the name before a line's first ": " when it's the player's and only a timestamp, tag or "From "
        // comes before it, and the name that opens an emote ("*Bob waves*").
        private static function veilSpeaker(field:TextField, name:String):void
        {
            var text:String = field.text;
            var start:int = text.indexOf(": ") - name.length;
            if ((start >= 0) && (text.substr(start, name.length).toLowerCase() == name) && SPEAKER_PREFIX.test(text.substring(0, start)))
            {
                veilSpeakerAt(field, start, name.length);
                return;
            }
            var star:int = text.indexOf("*");
            if ((star > -1) && EMOTE_PREFIX.test(text.substring(0, star + 1))
                && (text.substr(star + 1, name.length).toLowerCase() == name) && (text.charAt(star + 1 + name.length) == " "))
            {
                veilSpeakerAt(field, star + 1, name.length);
            }
        }

        private static function veilSpeakerAt(field:TextField, start:int, length:int):void
        {
            veiledSpeakers[field] = { start: start, name: field.text.substr(start, length) };
            replaceRange(field, start, start + length, LABEL);
        }

        // This function puts the player's name back as the speaker of every chat line veiled while the mode was on, where
        // the line still shows the label in that place.
        private static function restoreSpeakers():void
        {
            for (var key:* in veiledSpeakers)
            {
                var field:TextField = TextField(key);
                var speaker:Object = veiledSpeakers[key];
                if (field.text.substr(speaker.start, LABEL.length) == LABEL)
                {
                    replaceRange(field, speaker.start, speaker.start + LABEL.length, speaker.name);
                }
            }
            veiledSpeakers = new Dictionary(true);
        }

        // This function replaces a range of text and keeps its format. Chat2 colours the parts of a line with setTextFormat,
        // so the new text would otherwise take on another part's colour.
        private static function replaceRange(field:TextField, begin:int, end:int, replacement:String):void
        {
            var format:TextFormat = field.getTextFormat(begin, end);
            field.replaceText(begin, end, replacement);
            field.setTextFormat(format, begin, begin + replacement.length);
        }

        private static function setText(field:*, text:String):void
        {
            if ((field != null) && (field.text != text))
            {
                field.text = text;
            }
        }

        // This function returns what a room shows as while the mode is on. Every room replacement goes through it, so the
        // room label and chat stay the same. It takes the room in case the text should depend on it again.
        private static function veiledRoom(room:String):String
        {
            return ROOM_LABEL;
        }

        // This function brings the player's identity back when the mode is turned off. Chat lines get the player's name back
        // as their speaker, and join messages get their room back. Open lists show the real names when they are next opened.
        // Join messages go first, because a speaker put back earlier in the same field would move where its room starts.
        private static function restore():void
        {
            unhookListClicks();
            veiledNames = new Dictionary(true);
            restoreCharPages();
            restoreJoins();
            restoreSpeakers();
            if (game.world == null)
            {
                return;
            }

            var avatar:* = game.world.myAvatar;
            if ((avatar != null) && (avatar.pMC != null))
            {
                restoreAvatar(avatar);
            }
            if (game.ui != null)
            {
                if (game.ui.mcPortrait != null)
                {
                    game.ui.mcPortrait.mcHead.visible = true;
                }
                if (targetVeiled && (game.ui.mcPortraitTarget != null))
                {
                    game.ui.mcPortraitTarget.mcHead.visible = true;
                }
                game.updateAreaName();
            }
            targetVeiled = false;
            restoreHouse();
        }

        private static function restoreAvatar(avatar:*):void
        {
            var pMC:* = avatar.pMC;
            if (pMC.mcChar != null)
            {
                var morph:DisplayObject = pMC.getChildByName("morphMC");
                if (morphed && (morph != null))
                {
                    morph.visible = true;
                }
                else
                {
                    pMC.mcChar.visible = true;
                }
            }
            morphed = false;

            if (petHidden)
            {
                avatar.showPetMC();
                petHidden = false;
            }
            if (pMC.pname != null)
            {
                pMC.pname.tg.text = "";
                pMC.updateName();
            }
            if ((avatar.objData != null) && (game.ui != null))
            {
                game.world.updatePortrait(avatar);
                game.setGoldDisplay(avatar.objData.intGold);
            }
        }

        private static function restoreCharPages():void
        {
            for (var page:* in ownPages)
            {
                var texts:Object = ownPages[page];
                for (var field:String in texts)
                {
                    page[field].text = texts[field];
                }
                for each (var gearField:String in PAGE_GEAR_FIELDS)
                {
                    page[gearField].mouseEnabled = true;
                }
                showPageModel(page, true);
            }
            ownPages = new Dictionary(true);
        }

        private static function restoreHouse():void
        {
            var house:* = game.world.objHouseData;
            var map:* = game.world.map;
            if ((house != null) && (map != null) && ("txtHouse" in map) && (house.unm == ownName()))
            {
                map.txtHouse.text = game.strToProperCase(house.unm) + "'s House";
            }
        }

        // #endregion
    }
}
