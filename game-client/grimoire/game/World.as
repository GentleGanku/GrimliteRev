package grimoire.game
{
    import grimoire.Root;
    import grimoire.modifiers.Options;

    public class World
    {
        // #region Fields

        public static var mapCells:Array = [];
        public static var busy:Boolean = false;
        private static var game:* = Root.Game;
        private static var charPage:*;

        // #endregion

        // #region Methods

        // This function returns a boolean for whether the map has completely loaded or not.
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

        // This function returns a boolean for whether the corresponding action is available or not.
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

        // This function returns the players' datas in the current map.
        public static function playersInMap():String
        {
            return JSON.stringify(game.world.areaUsers);
        }

        // This function returns the monsters' datas in the current cell.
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

        // This function returns the visible monsters' datas in the current cell.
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

        // This function executes by setting the player's spawn point on the corresponding cell and pad.
        public static function setSpawnPoint():void
        {
            game.world.setSpawnPoint(game.world.strFrame, game.world.strPad);
        }

        // This function returns a boolean for whether the corresponding monster is available or not.
        public static function isMonsterAvailable(monName:String):String
        {
            return (getMonsterByName(monName) != null) ? Root.trueString : Root.falseString;
        }

        // This function returns the corresponding skill's name, or an empty name for a slot the class doesn't have.
        public static function getSkillName(index:String):String
        {
            var skill:* = Root.Game.world.actions.active[parseInt(index)];
            return Root.quote((skill == null) ? "" : skill.nam);
        }

        // This function returns the first living monster in the cell whose name contains the corresponding name ("*" or
        // an empty name for any). A dead monster is skipped, so AttackMonster doesn't target a corpse.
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

        // This function returns the monster object of the corresponding monster name.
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

        // This function returns the list of cells in the current map.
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

        // This function returns the list of pads in the current cell.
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

        // This function returns the list of on-screen map items in the current cell.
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

        // This function executes by scanning the map in frames.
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

        // This function returns the map cells.
        public static function getMapCells():String
        {
            return JSON.stringify(mapCells);
        }

        // This function returns the boolean whether the game client is busy or not.
        public static function isBusy():String
        {
            return busy ? Root.trueString : Root.falseString;
        }

        // This function returns the information of the corresponding cell.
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

        // This function returns the item tree of the corresponding item.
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

        // This function returns the room ID of the current map.
        public static function roomID():String
        {
            return game.world.curRoom.toString();
        }

        // This function returns the room number of the current map, or an empty string while the area name has none.
        public static function roomNumber():String
        {
            var areaName:String = game.world.strAreaName;
            return ((areaName == null) || (areaName.indexOf("-") < 0)) ? "" : areaName.split("-")[1];
        }

        // This function returns the players' datas in the current map, keyed by username. uoTree is a Dictionary, which
        // JSON.stringify writes as the string "Dictionary", so its entries are copied into a plain object first.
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

        // This function returns the corresponding monster's health.
        public static function monsterHealth(monName:String):int
        {
            var monster:Object = getMonsterByName(monName);
            if (monster != null)
            {
                return monster.dataLeaf.intHP;
            }
            return 0;
        }

        // This function returns a boolean for whether the corresponding player is in combat or not.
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

        // This function returns a boolean for whether the corresponding player has the corresponding class equipped or not.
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

        // This function returns the avatar object of the corresponding player's name.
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

        // This function executes by reloading the current map where the player is in.
        public static function reloadCurrentMap():void
        {
            game.world.reloadCurrentMap();
        }

        // This function executes by changing the area's name of the current map.
        public static function changeAreaName(name:String):void
        {
            game.world.strAreaName = name;
            game.updateAreaName();
        }

        // This function executes the game's Load Map function with the corresponding file path.
        public static function loadMap(filePath:String):void
        {
            game.world.loadMap(filePath);
        }

        // This function returns the list of avatars in the map.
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

        // This function returns the list of monsters in the map. A monster without a dataLeaf (the game leaves it null
        // when the map's monster IDs don't match) has no live data and is left out.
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

        // Test function.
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

        // This function returns the monster's data in the shape the monster lists send to C#. The property order is the
        // JSON key order. The cell and MonMapID come from the dataLeaf, so they follow the live monster; C# needs them to
        // count the monsters in a cell and to provoke them.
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
