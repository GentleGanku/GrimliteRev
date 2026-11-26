package grimoire.game
{
    import grimoire.Root;
    import grimoire.modifiers.Options;

    // The current map: its cells, pads, items, monsters and the other players in it.
    public class World
    {
        // #region Fields

        public static var mapCells:Array = [];
        public static var busy:Boolean = false;
        private static var game:* = Root.Game;
        private static var charPage:*;

        // #endregion

        // #region Methods

        // This function returns whether the map has loaded and the connection screen is gone.
        public static function mapLoadComplete():String
        {
            if (!game.world.mapLoadInProgress)
            {
                try
                {
                    return (game.getChildAt((game.numChildren - 1)) != game.mcConnDetail) ? Root.trueString : Root.falseString;
                }
                catch(e)
                {
                    return Root.falseString;
                }
            }
            return Root.falseString;
        }

        // This function returns whether a game action (such as "tryQuestComplete") is off its cooldown.
        public static function isActionAvailable(action:String):String
        {
            var lock:*;
            var date:*;
            var now:*;
            var elapsed:*;
            lock = game.world.lock[action];
            date = new Date();
            now = date.getTime();
            elapsed = (now - lock.ts);
            return (elapsed < lock.cd) ? Root.falseString : Root.trueString;
        }

        // This function returns the players in the map as JSON.
        public static function playersInMap():String
        {
            return JSON.stringify(game.world.areaUsers);
        }

        // This function returns the monsters in the player's cell as JSON.
        public static function getMonstersInCell():String
        {
            var key:* = null;
            var monsters:Array = game.world.getMonstersByCell(Root.Game.world.strFrame);
            var list:Array = [];
            for (key in monsters)
            {
                list.push(monsterInfo(monsters[key]));
            }
            return JSON.stringify(list);
        }

        // This function returns the living, visible monsters in the player's cell as JSON.
        public static function getVisibleMonstersInCell():String
        {
            var key:* = null;
            var monster:Object;
            var monsters:Array = Root.Game.world.getMonstersByCell(Root.Game.world.strFrame);
            var list:Array = [];
            for (key in monsters)
            {
                monster = monsters[key];
                if (!(((monster.pMC == null) || (!(monster.pMC.visible))) || (monster.dataLeaf.intState <= 0)))
                {
                    list.push(monsterInfo(monster));
                }
            }
            return JSON.stringify(list);
        }

        // This function sets the player's spawn point to their cell and pad.
        public static function setSpawnPoint():void
        {
            game.world.setSpawnPoint(game.world.strFrame, game.world.strPad);
        }

        // This function returns whether a living monster whose name contains monName is in the cell.
        public static function isMonsterAvailable(monName:String):String
        {
            return (getMonsterByName(monName) != null) ? Root.trueString : Root.falseString;
        }

        // This function returns the name of the skill at index, or an empty name for a slot the class doesn't have.
        public static function getSkillName(index:String):String
        {
            var skill:* = Root.Game.world.actions.active[parseInt(index)];
            return Root.quote((skill == null) ? "" : skill.nam);
        }

        // This function returns the first living monster in the cell whose name contains name ("*" or empty for any).
        // A dead one is skipped, so AttackMonster never targets a corpse.
        public static function getMonster(name:String):Object
        {
            var mon:Object;
            var monName:String;
            var monster:Object = game.world.getMonstersByCell(game.world.strFrame);
            for each (mon in monster)
            {
                if (mon.pMC)
                {
                    if (name)
                    {
                        monName = Root.nameKey(mon.pMC.pname.ti.text);
                        if (((monName.indexOf(Root.nameKey(name)) > -1) || (name == "*")) && (mon.dataLeaf.intState > 0))
                        {
                            return mon;
                        }
                    }
                    else
                    {
                        if (mon.dataLeaf.intState > 0)
                        {
                            return mon;
                        }
                    }
                }
            }
            return null;
        }

        // This function returns the first living monster in the cell whose name contains name, or null.
        public static function getMonsterByName(name:String):Object
        {
            var monster:Object;
            var monName:String;
            for each (monster in game.world.getMonstersByCell(game.world.strFrame))
            {
                monName = Root.nameKey(monster.pMC.pname.ti.text);
                if ((((monName.indexOf(Root.nameKey(name)) > -1) || (name == "*")) && (monster.dataLeaf.intState > 0)))
                {
                    return monster;
                }
            }
            return null;
        }

        // This function returns the map's cells as JSON.
        public static function getCells():String
        {
            var label:Object;
            var cells:Array = [];
            for each (label in game.world.map.currentScene.labels)
            {
                cells.push(label.name);
            }
            return JSON.stringify(cells);
        }

        // This function returns the pads in the current cell, as JSON unless json is false.
        public static function getPads(json:Boolean=true):*
        {
            var pads:Array = [];
            var i:int = 0;
            while (i < game.world.map.numChildren)
            {
                if (game.world.map.getChildAt(i).toString().split(" ")[1].toLowerCase().indexOf("pad") > -1)
                {
                    pads.push(game.world.map.getChildAt(i).name);
                }
                i++;
            }
            if (!json)
            {
                return pads;
            }
            return JSON.stringify(pads);
        }

        // This function returns the map items in the current cell, as JSON unless json is false.
        public static function getMapItems(json:Boolean=true):*
        {
            var mapItem:Object;
            var mapItems:Array = [];
            var ID:int = 0;
            var i:int = 0;
            while (i < game.world.map.numChildren)
            {
                try
                {
                    game.world.map.getChildAt(i)["componentInspectorSetting"] = true;
                }
                catch(err:Error){}
                if ("mapItem" in game.world.map.getChildAt(i) && ID != game.world.map.getChildAt(i).mapItem)
                {
                    mapItem = new Object();
                    mapItem.ID = game.world.map.getChildAt(i).mapItem;
                    mapItem.name = game.world.map.getChildAt(i).strName.replace(/(^[a-z]|\s[a-z])/g, function():String{ return arguments[1].toUpperCase(); });
                    mapItem.qID = game.world.map.getChildAt(i).intQuest;
                    mapItem.itemName = game.world.map.getChildAt(i).strItemName;
                    mapItem.collectMsg = game.world.map.getChildAt(i).strCollectMsg;
                    mapItems.push(mapItem);
                    ID = game.world.map.getChildAt(i).mapItem;
                }
                try
                {
                    game.world.map.getChildAt(i)["componentInspectorSetting"] = false;
                }
                catch(err:Error){}
                i++;
            }
            if (!json)
            {
                return mapItems;
            }
            return JSON.stringify(mapItems);
        }

        // This function reads every cell's pads and items into mapCells at 60 FPS, and returns them as JSON when
        // getInfo is true. busy is set while it runs.
        public static function scanMap(getInfo:Boolean=false):*
        {
            var cell:Object;
            var fps:int = game.stage.frameRate;
            busy = true;
            mapCells = [];
            game.stage.frameRate = 60;
            for each (cell in game.world.map.currentScene.labels)
            {
                if (cell.name != "Wait" && cell.name != "Blank")
                {
                    mapCells.push(getCellInfo(cell.name, false));
                }
            }
            game.stage.frameRate = fps;
            busy = false;
            if (getInfo)
            {
                return JSON.stringify(mapCells);
            }
        }

        // This function returns the cells found by the last scanMap as JSON.
        public static function getMapCells():String
        {
            return JSON.stringify(mapCells);
        }

        // This function returns whether scanMap is running.
        public static function isBusy():String
        {
            return busy ? Root.trueString : Root.falseString;
        }

        // This function returns a cell's name, pads and map items, visiting other cells out of sight.
        public static function getCellInfo(name:String, json:Boolean=true):*
        {
            game.world.visible = false;
            if (game.world.strFrame != name)
            {
                game.world.map.gotoAndPlay(name);
            }
            var cell:Object = new Object();
            cell.name = game.world.map.currentLabel;
            try
            {
                cell.pads = getPads(false);
            }
            catch(e:Error)
            {
                cell.pads = ["Left"];
            }
            try
            {
                cell.mapItems = getMapItems(false);
            }
            catch(e:Error)
            {
                cell.mapItems = [];
            }
            if (game.world.strFrame != name)
            {
                game.world.exitCell();
                game.world.map.gotoAndPlay("Blank");
            }
            game.world.visible = Options._visibility;
            if (!json)
            {
                return cell;
            }
            return JSON.stringify(cell);
        }

        // This function returns every item the game knows of (the item tree) as JSON.
        public static function getItemTree():String
        {
            var key:* = null;
            var items:Array = [];
            for (key in game.world.invTree)
            {
                items.push(game.world.invTree[key]);
            }
            return JSON.stringify(items);
        }

        // This function returns the current room's ID.
        public static function roomID():String
        {
            return game.world.curRoom.toString();
        }

        // This function returns the room number in the area name, or an empty string when it has none.
        public static function roomNumber():String
        {
            var areaName:String = game.world.strAreaName;
            return ((areaName == null) || (areaName.indexOf("-") < 0)) ? "" : areaName.split("-")[1];
        }

        // This function returns the players in the map keyed by username, as JSON. uoTree is a Dictionary, which
        // JSON.stringify can't write, so its entries are copied first.
        public static function players():String
        {
            var key:*;
            var tree:Object = {};
            for (key in game.world.uoTree)
            {
                tree[key] = game.world.uoTree[key];
            }
            return JSON.stringify(tree);
        }

        // This function returns the health of the first living monster whose name contains monName, or 0.
        public static function monsterHealth(monName:String):int
        {
            var monster:Object = getMonsterByName(monName);
            if (monster != null)
            {
                return monster.dataLeaf.intHP;
            }
            return 0;
        }

        // This function returns whether the player with the given name is in combat.
        public static function isPlayerInCombat(name:String):String
        {
            var player:Object;
            var key:Object;
            var list:Object = game.world.uoTree;
            var bool:String = Root.falseString;
            for (key in list)
            {
                player = list[key];
                if ((player.strUsername.toLowerCase() == name.toLowerCase()) && (player.intState == 2))
                {
                    bool = Root.trueString;
                }
            }
            return bool;
        }

        // This function returns whether the player with the given name has the given class equipped.
        public static function isPlayerWithClass(name:String, cName:String):String
        {
            var avatar:Object = getAvatar(name);
            var bool:String = Root.falseString;
            if ((avatar != null) && (avatar.objData.strClassName.toLowerCase() == cName.toLowerCase()))
            {
                bool = Root.trueString;
            }
            return bool;
        }

        // This function returns the avatar whose name contains name ("*" or empty for any), or null.
        public static function getAvatar(name:String):Object
        {
            var avatar:*;
            var uName:String;
            var avatars:* = game.world.avatars;
            for each (avatar in avatars)
            {
                if (avatar.pMC)
                {
                    if (name)
                    {
                        uName = avatar.pnm.toLowerCase();
                        if ((uName.indexOf(name.toLowerCase()) > -1) || (name == "*"))
                        {
                            return avatar;
                        }
                    }
                    else
                    {
                        return avatar;
                    }
                }
            }
            return null;
        }

        // This function opens the game's char page for the player with the given name.
        public static function displayCharPage(name:String):void
        {
            var cls:Class = Class(Root.gameDomain.getDefinition("liteAssets.draw.charPage"));
            charPage = new cls(game, name);
            game.ui.addChild(charPage);
        }

        // This function reloads the current map.
        public static function reloadCurrentMap():void
        {
            game.world.reloadCurrentMap();
        }

        // This function changes the shown area name.
        public static function changeAreaName(name:String):void
        {
            game.world.strAreaName = name;
            game.updateAreaName();
        }

        // This function loads a map SWF by its file path.
        public static function loadMap(filePath:String):void
        {
            game.world.loadMap(filePath);
        }

        // This function returns the avatars in the map as JSON.
        public static function avatarsInMap():String
        {
            var target:*;
            var avatar:Object;
            var avatarList:Array = [];
            for each (target in game.world.avatars)
            {
                avatar = new Object();
                avatar.uoName = target.dataLeaf.uoName;
                avatar.strUsername = target.dataLeaf.strUsername;
                avatar.intHP = target.dataLeaf.intHP;
                avatar.intHPMax = target.dataLeaf.intHPMax;
                avatar.intMP = target.dataLeaf.intMP;
                avatar.afk = target.dataLeaf.afk;
                avatar.entID = target.dataLeaf.entID;
                avatar.intLevel = target.dataLeaf.intLevel;
                avatar.strFrame = target.dataLeaf.strFrame;
                avatar.strPad = target.dataLeaf.strPad;
                avatar.intState = target.dataLeaf.intState;
                avatarList.push(avatar);
            }
            return JSON.stringify(avatarList);
        }

        // This function returns the monsters in the map as JSON. One without a dataLeaf (the map's monster IDs
        // didn't match) has no live data and is left out.
        public static function monstersInMap():String
        {
            var target:*;
            var monsterList:Array = [];
            for each (target in game.world.monsters)
            {
                if (target.dataLeaf != null)
                {
                    monsterList.push(monsterInfo(target));
                }
            }
            return JSON.stringify(monsterList);
        }

        // This function returns whether the player with the given name is in the player's cell. Kept for testing.
        public static function GetCellPlayers(name:*):*
        {
            var player:*;
            var key:*;
            var users:* = Root.Game.world.uoTree;
            var result:String = Root.falseString;
            for (key in users)
            {
                player = users[key];
                if (player.strUsername.toLowerCase() == name.toLowerCase())
                {
                    if (player.strFrame.toLowerCase() == Root.Game.world.strFrame.toLowerCase())
                    {
                        result = Root.trueString;
                    }
                }
            }
            return result;
        }

        // This function returns a monster in the shape C# reads; the property order is the JSON key order.
        private static function monsterInfo(monster:*):Object
        {
            var info:Object = new Object();
            info.sRace = monster.objData.sRace;
            info.strMonName = monster.objData.strMonName;
            info.MonID = monster.dataLeaf.MonID;
            info.MonMapID = monster.dataLeaf.MonMapID;
            info.strFrame = monster.dataLeaf.strFrame;
            info.iLvl = monster.dataLeaf.iLvl;
            info.intState = monster.dataLeaf.intState;
            info.intHP = monster.dataLeaf.intHP;
            info.intHPMax = monster.dataLeaf.intHPMax;
            return info;
        }

        // #endregion
    }
}
