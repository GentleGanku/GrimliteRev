package grimoire.modifiers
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

    // Anonymous Mode hides the player's identity on screen. It rewrites only what is displayed, never game data, which
    // drives house editing, guild rank, the party menu and packets.
    public class Anonymous
    {
        // #region Fields

        // Veil words: "You" for the player, "Anonymous" for their guild and house, "None" for gear. The room and the gold
        // are the two exceptions.
        private static const LABEL:String = "You";
        private static const LABEL_UPPER:String = LABEL.toUpperCase();
        private static const AFK_PREFIX:String = "<AFK>";
        private static const AFK_LABEL:String = AFK_PREFIX + " " + LABEL;
        private static const GUILD_LABEL:String = "Anonymous";
        private static const GUILD_TAG:String = "< " + GUILD_LABEL + " >";
        private static const HOUSE_SUFFIX:String = "'s House";
        private static const HOUSE_LABEL:String = GUILD_LABEL + HOUSE_SUFFIX;
        private static const GEAR_LABEL:String = "None";
        private static const GOLD_LABEL:String = "0";
        private static const ROOM_LABEL:String = "ko-fi.com/gentleganku";
        private static const JOIN_NOTICE:String = "Joining ";
        private static const CHAR_PAGE_CLASS:String = "liteAssets.draw::charPage";
        private static const PAGE_NAME_FIELDS:Array = ["txtUserName", "txtGuildName"];
        // Gear fields open the wiki when clicked, so veiled ones stop taking clicks.
        private static const PAGE_GEAR_FIELDS:Array = ["txtWeapon", "txtArmor", "txtHelm", "txtCape", "txtPet", "txtMisc"];
        private static const PAGE_MODEL_CLASSES:Array = ["AvatarMC", "PetMC"];
        // Matched by shape, because the join message can arrive before strAreaName holds the new room.
        private static const JOIN_MESSAGE:RegExp = /(You joined ")[^"]*-\d+(?=")/;
        // What may precede the speaker: the classic chat's timestamp, a channel tag and a whisper's "From ".
        private static const SPEAKER_PREFIX:RegExp = /^(\d{1,2}:\d{2} [AP]M )?(\[[^\]]*\] )?(From )?$/;
        private static const EMOTE_PREFIX:RegExp = /^(\d{1,2}:\d{2} [AP]M )?\*$/;
        // Panel fields matched by instance name and whole text, so longer names and item names are never touched.
        private static const NAME_FIELDS:Object = { txtName: true, tName: true };
        private static const GUILD_FIELDS:Object = { tTitle: true };
        private static var game:* = Root.Game;
        private static var enabled:Boolean;
        private static var morphed:Boolean;
        private static var petHidden:Boolean;
        private static var targetVeiled:Boolean;
        private static var hookedFrame:*;
        // Lowercase name, guild and room, recomputed only when their source string changes.
        private static var nameSource:String;
        private static var nameLower:String;
        private static var guildSource:String;
        private static var guildLower:String;
        private static var roomSource:String;
        private static var roomShown:String;
        private static var roomLower:String;
        // Weakly keyed, so closed lists, pages and dropped chat lines can be collected.
        private static var veiledNames:Dictionary = new Dictionary(true);
        private static var charPages:Dictionary = new Dictionary(true);
        private static var ownPages:Dictionary = new Dictionary(true);
        private static var veiledSpeakers:Dictionary = new Dictionary(true);
        private static var veiledJoins:Dictionary = new Dictionary(true);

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
                trackOpenPages();
                veilChat();
                stamp();
            }
            else
            {
                game.removeEventListener(Event.EXIT_FRAME, onExitFrame);
                restore();
            }
        }

        // This function catches char pages and chat lines as the game attaches them.
        public static function onAdded(e:Event):void
        {
            if ((!enabled) || (game.ui == null))
            {
                return;
            }
            var parent:* = e.target.parent;
            if (parent == game.ui)
            {
                trackCharPage(e.target);
            }
            else if ((parent == chat2Lines()) || (parent == classicLines()))
            {
                veilLine(e.target);
            }
        }

        // This function runs after frame scripts and before drawing, so the game's text is replaced before it shows.
        private static function onExitFrame(e:Event):void
        {
            stamp();
        }

        // This function rewrites every surface the game may have redrawn this frame.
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
                stampCharPages(name);
            }
            stampCopies(name);
            stampJoinNotice();
            stampHouse(name);
        }

        // This function puts back what the mode changed. Join rooms go before speakers, since a speaker put back earlier in
        // the same line would move where its room starts.
        private static function restore():void
        {
            unhookListClicks();
            veiledNames = new Dictionary(true);
            charPages = new Dictionary(true);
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

        // This function returns the player's lowercase name, or null before login. sfc.myUserName is never faked.
        private static function ownName():String
        {
            var source:String = game.sfc.myUserName;
            if (source != nameSource)
            {
                nameSource = source;
                nameLower = ((source == null) || (source.length == 0)) ? null : source.toLowerCase();
            }
            return nameLower;
        }

        // This function returns the player's lowercase guild name, or null without a guild.
        private static function guildName():String
        {
            if ((game.world == null) || (game.world.myAvatar == null) || (game.world.myAvatar.objData == null))
            {
                return null;
            }
            var guild:* = game.world.myAvatar.objData.guild;
            var source:String = ((guild == null) || (guild.Name == null)) ? null : String(guild.Name);
            if (source != guildSource)
            {
                guildSource = source;
                guildLower = (source == null) ? null : source.toLowerCase();
            }
            return guildLower;
        }

        // This function returns the lowercase room as displayed, the part of strAreaName before a party's colon.
        private static function roomName():String
        {
            if ((game.world == null) || (game.world.strAreaName == null))
            {
                return null;
            }
            var source:String = game.world.strAreaName;
            if (source != roomSource)
            {
                roomSource = source;
                roomShown = source.split(":")[0];
                roomLower = roomShown.toLowerCase();
            }
            return roomLower;
        }

        // This function veils the nameplate and hides the model, tracking whether the game wants a morph showing.
        private static function stampAvatar(pMC:*):void
        {
            if (pMC.pname != null)
            {
                var plate:TextField = pMC.pname.ti;
                var text:String = plate.text;
                var veiled:String = (text.indexOf(AFK_PREFIX) == 0) ? AFK_LABEL : LABEL;
                if (text != veiled)
                {
                    plate.text = veiled;
                }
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

        // This function hides the pet, which the game shows again on map joins and equips.
        private static function stampPet(avatar:*):void
        {
            if ((avatar.petMC != null) && avatar.petMC.visible)
            {
                avatar.hidePetMC();
                petHidden = avatar.petMC.stage != null;
            }
        }

        // This function shows the player's model, morph and pet again, and redraws their nameplate, portrait and gold.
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

        // This function veils both portraits. The target's head is hidden while it shows the player, which on bChar maps is
        // any target, and handed back to the game afterwards.
        private static function stampPortraits(avatar:*, name:String):void
        {
            var portrait:* = game.ui.mcPortrait;
            if (portrait != null)
            {
                setText(portrait.strName, LABEL_UPPER);
                portrait.mcHead.visible = false;
            }

            var target:* = game.ui.mcPortraitTarget;
            if (target == null)
            {
                return;
            }
            var targetsSelf:Boolean = (avatar != null) && (avatar.target == avatar);
            if (targetsSelf || matches(target.strName, name))
            {
                setText(target.strName, LABEL_UPPER);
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

        // This function veils the monsters that copy the player on bChar maps.
        private static function stampCopies(name:String):void
        {
            if ((!copiesPlayer()) || (game.world.monsters == null))
            {
                return;
            }
            for (var i:int = 0; i < game.world.monsters.length; i++)
            {
                var monster:* = game.world.monsters[i];
                if ((monster.pMC != null) && (monster.pMC.pname != null) && matches(monster.pMC.pname.ti, name))
                {
                    monster.pMC.pname.ti.text = LABEL;
                }
            }
        }

        // This function returns whether the map's monsters copy the player (bChar maps).
        private static function copiesPlayer():Boolean
        {
            return (game.world.objExtra != null) && (Number(game.world.objExtra["bChar"]) == 1);
        }

        // This function replaces the room in the room label. A custom area name with no room number is left alone.
        private static function stampRoom():void
        {
            var mcInterface:* = game.ui.mcInterface;
            if ((mcInterface == null) || (mcInterface.areaList == null) || (mcInterface.areaList.title == null))
            {
                return;
            }

            var room:String = roomName();
            var label:* = mcInterface.areaList.title.t1;
            if ((room != null) && (room.lastIndexOf("-") > -1) && (label.text.indexOf(roomShown) > -1))
            {
                label.htmlText = label.htmlText.split(roomShown).join(veiledRoom(room));
            }
        }

        // This function returns what a room shows as. It takes the room in case the text should depend on it again.
        private static function veiledRoom(room:String):String
        {
            return ROOM_LABEL;
        }

        // This function shows the gold on the main interface as 0.
        private static function stampGold():void
        {
            var mcInterface:* = game.ui.mcInterface;
            if ((mcInterface != null) && (mcInterface.mcGold != null))
            {
                setText(mcInterface.mcGold.strGold, GOLD_LABEL);
            }
        }

        // This function veils the player's rows and guild in the open panels. Rows get their text after they're attached,
        // so they're checked every frame.
        private static function stampPanels(name:String):void
        {
            var guild:String = guildName();
            var ui:* = game.ui;
            hookListClicks(ui.mcOFrame);
            if ((ui.mcInterface != null) && (ui.mcInterface.areaList != null))
            {
                veilPanel(ui.mcInterface.areaList.cnt as DisplayObjectContainer, name, guild);
            }
            veilPanel(ui.mcOFrame as DisplayObjectContainer, name, guild);
            if (ui.mcPopup != null)
            {
                veilPanel(ui.mcPopup.GuildBG as DisplayObjectContainer, name, guild);
            }
        }

        // This function veils the matching fields in a visible panel and its children.
        private static function veilPanel(panel:DisplayObjectContainer, name:String, guild:String):void
        {
            if ((panel == null) || (!panel.visible))
            {
                return;
            }
            var count:int = panel.numChildren;
            for (var i:int = 0; i < count; i++)
            {
                var child:DisplayObject = panel.getChildAt(i);
                var field:TextField = child as TextField;
                if (field != null)
                {
                    veilField(field, name, guild);
                }
                else
                {
                    veilPanel(child as DisplayObjectContainer, name, guild);
                }
            }
        }

        // This function checks the instance name and length before reading any text, since most fields are neither.
        private static function veilField(field:TextField, name:String, guild:String):void
        {
            var key:String = field.name;
            if (NAME_FIELDS[key] == true)
            {
                if (matches(field, name))
                {
                    veiledNames[field] = field.text;
                    field.text = LABEL;
                }
            }
            else if ((GUILD_FIELDS[key] == true) && matches(field, guild))
            {
                field.text = GUILD_LABEL;
            }
        }

        // This function watches the /who and roster lists for clicks, once ui exists.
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

        // This function stops watching the /who and roster lists for clicks.
        private static function unhookListClicks():void
        {
            if (hookedFrame != null)
            {
                hookedFrame.removeEventListener(MouseEvent.CLICK, onListClick, true);
                hookedFrame = null;
            }
        }

        // This function puts the real name back on the clicked row before OFrameMC.uNameClick reads it. The next frame veils
        // it again before it's drawn.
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

        // This function records the char pages already open when the mode is turned on.
        private static function trackOpenPages():void
        {
            var ui:* = game.ui;
            if (ui == null)
            {
                return;
            }
            for (var i:int = 0; i < ui.numChildren; i++)
            {
                trackCharPage(ui.getChildAt(i));
            }
        }

        // This function records an item when it is a char page.
        private static function trackCharPage(item:*):void
        {
            if (getQualifiedClassName(item) == CHAR_PAGE_CLASS)
            {
                charPages[item] = true;
            }
        }

        // This function veils the player's own char page, recognised by its name once onCharPage fills it. Other players'
        // pages are left alone.
        private static function stampCharPages(name:String):void
        {
            for (var key:* in charPages)
            {
                if (key.parent != game.ui)
                {
                    continue;
                }
                var page:* = ownPages[key];
                if ((page == null) && matches(key.txtUserName, name))
                {
                    page = { texts: pageTexts(key), models: [], children: -1 };
                    ownPages[key] = page;
                }
                if (page != null)
                {
                    veilCharPage(key, page);
                }
            }
        }

        // This function returns a char page's name and gear texts, keyed by field, so they can be put back.
        private static function pageTexts(page:*):Object
        {
            var texts:Object = {};
            for each (var field:String in PAGE_NAME_FIELDS.concat(PAGE_GEAR_FIELDS))
            {
                texts[field] = page[field].text;
            }
            return texts;
        }

        // This function veils a char page's name, guild and gear, and hides its character and pet.
        private static function veilCharPage(page:*, record:Object):void
        {
            setText(page.txtUserName, LABEL);
            setText(page.txtGuildName, GUILD_LABEL);
            for each (var gearField:String in PAGE_GEAR_FIELDS)
            {
                var gear:TextField = page[gearField];
                setText(gear, GEAR_LABEL);
                if (gear.mouseEnabled)
                {
                    gear.mouseEnabled = false;
                }
            }
            for each (var model:DisplayObject in pageModels(page, record))
            {
                if (model.visible)
                {
                    model.visible = false;
                }
            }
        }

        // This function returns the page's character and pet, looked up again only when mcBG gains or loses children.
        private static function pageModels(page:*, record:Object):Array
        {
            if ((page.mcCharUI == null) || (page.mcCharUI.mcBG == null))
            {
                return record.models;
            }
            var bg:DisplayObjectContainer = page.mcCharUI.mcBG;
            if (bg.numChildren != record.children)
            {
                record.children = bg.numChildren;
                record.models = [];
                for (var i:int = 0; i < bg.numChildren; i++)
                {
                    var child:DisplayObject = bg.getChildAt(i);
                    if (PAGE_MODEL_CLASSES.indexOf(getQualifiedClassName(child)) > -1)
                    {
                        record.models.push(child);
                    }
                }
            }
            return record.models;
        }

        // This function puts back the texts, gear clicks and models of every veiled char page.
        private static function restoreCharPages():void
        {
            for (var page:* in ownPages)
            {
                var record:Object = ownPages[page];
                for (var field:String in record.texts)
                {
                    page[field].text = record.texts[field];
                }
                for each (var gearField:String in PAGE_GEAR_FIELDS)
                {
                    page[gearField].mouseEnabled = true;
                }
                record.children = -1;
                for each (var model:DisplayObject in pageModels(page, record))
                {
                    model.visible = true;
                }
            }
            ownPages = new Dictionary(true);
        }

        // This function returns the clip holding the new chat's lines, used when bChatUI is on.
        private static function chat2Lines():*
        {
            return (game.ui.nc == null) ? null : game.ui.nc.ncTextLine;
        }

        // This function returns the clip holding the classic chat's lines, the game's default.
        private static function classicLines():*
        {
            return (game.ui.mcInterface == null) ? null : game.ui.mcInterface.t1;
        }

        // This function veils the lines already in chat when the mode is turned on.
        private static function veilChat():void
        {
            if (game.ui != null)
            {
                veilLines(chat2Lines());
                veilLines(classicLines());
            }
        }

        // This function veils every line in a chat's line clip.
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

        // This function veils the player as a line's speaker and the room in a join message, leaving what players wrote.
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

        // This function veils the speaker and the room of a join message in one field, keeping both to put back.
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

        // This function veils the player's name before a line's first ": ", or at the start of an emote.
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

        // This function replaces the speaker's name at start with the label, keeping the name to put back.
        private static function veilSpeakerAt(field:TextField, start:int, length:int):void
        {
            veiledSpeakers[field] = { start: start, name: field.text.substr(start, length) };
            replaceRange(field, start, start + length, LABEL);
        }

        // This function puts the room back in every join message the chat still holds, including lines a filter tab hides.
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

        // This function puts the player's name back as the speaker of every veiled line still showing the label.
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

        // This function veils the room in the "Joining ..." notice, which hides itself, so nothing is restored.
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

        // This function puts the player's name back in their house's label.
        private static function restoreHouse():void
        {
            var house:* = game.world.objHouseData;
            var map:* = game.world.map;
            if ((house != null) && (map != null) && ("txtHouse" in map) && (house.unm == ownName()))
            {
                map.txtHouse.text = game.strToProperCase(house.unm) + HOUSE_SUFFIX;
            }
        }

        // This function returns whether a field holds exactly the lowercase word, checking the length before the text.
        private static function matches(field:TextField, word:String):Boolean
        {
            return (word != null) && (field.length == word.length) && (field.text.toLowerCase() == word);
        }

        // This function replaces a range and keeps its format, since Chat2 colours each part of a line separately.
        private static function replaceRange(field:TextField, begin:int, end:int, replacement:String):void
        {
            var format:TextFormat = field.getTextFormat(begin, end);
            field.replaceText(begin, end, replacement);
            field.setTextFormat(format, begin, begin + replacement.length);
        }

        // This function sets a field's text when the field exists and the text differs.
        private static function setText(field:*, text:String):void
        {
            if ((field != null) && (field.text != text))
            {
                field.text = text;
            }
        }

        // #endregion
    }
}
