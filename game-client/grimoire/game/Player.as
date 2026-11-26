package grimoire.game
{
    import flash.filters.GlowFilter;
    import grimoire.Root;

    // The player's own state and actions, read from and done through the game's avatar.
    public class Player
    {
        // #region Fields

        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function returns whether the game is connected to a server.
        public static function isLoggedIn():String
        {
            return ((game != null) && (game.sfc != null) && game.sfc.isConnected) ? Root.trueString : Root.falseString;
        }

        // This function returns the player's cell.
        public static function cell():String
        {
            return Root.quote(game.world.strFrame);
        }

        // This function returns the player's factions as JSON.
        public static function factions():String
        {
            return JSON.stringify(game.world.myAvatar.factions);
        }

        // This function returns the player's pad.
        public static function pad():String
        {
            return Root.quote(game.world.strPad);
        }

        // This function returns the player's state (0 dead, 1 idle, 2 in combat).
        public static function state():int
        {
            return game.world.myAvatar.dataLeaf.intState;
        }

        // This function returns the player's health.
        public static function health():int
        {
            return game.world.myAvatar.dataLeaf.intHP;
        }

        // This function returns the player's maximum health.
        public static function maxHealth():int
        {
            return game.world.myAvatar.dataLeaf.intHPMax;
        }

        // This function returns the player's mana.
        public static function mana():int
        {
            return game.world.myAvatar.dataLeaf.intMP;
        }

        // This function returns the player's maximum mana.
        public static function maxMana():int
        {
            return game.world.myAvatar.dataLeaf.intMPMax;
        }

        // This function returns the name of the player's map.
        public static function map():String
        {
            return Root.quote(game.world.strMapName);
        }

        // This function returns the player's level.
        public static function level():int
        {
            return game.world.myAvatar.dataLeaf.intLevel;
        }

        // This function returns whether the player is a member.
        public static function isMember():String
        {
            return (game.world.myAvatar.objData.iUpgDays > -1) ? Root.trueString : Root.falseString;
        }

        // This function returns the player's gold.
        public static function gold():int
        {
            return game.world.myAvatar.objData.intGold;
        }

        // This function returns whether the player has a target.
        public static function hasTarget():String
        {
            return ((game.world.myAvatar.target != null) && (game.world.myAvatar.target.dataLeaf.intHP > 0)) ? Root.trueString : Root.falseString;
        }

        // This function returns whether the player is AFK.
        public static function isAFK():String
        {
            return (!game.world.myAvatar.dataLeaf.afk) ? Root.falseString : Root.trueString;
        }

        // This function returns the player's x and y as JSON.
        public static function position():String
        {
            return JSON.stringify([game.world.myAvatar.pMC.x, game.world.myAvatar.pMC.y]);
        }

        // This function walks the player to a point and tells the server, so other players see the move.
        public static function walkToPoint(tx:String, ty:String):void
        {
            game.world.myAvatar.pMC.walkTo(parseInt(tx), parseInt(ty), game.world.WALKSPEED);
            game.world.moveRequest({
                "mc":game.world.myAvatar.pMC,
                "tx":parseInt(tx),
                "ty":parseInt(ty),
                "sp":game.world.WALKSPEED
            });
        }

        // This function stops the player's auto attack.
        public static function cancelAutoAttack():void
        {
            game.world.cancelAutoAttack();
        }

        // This function clears the player's target.
        public static function cancelTarget():void
        {
            game.world.cancelTarget();
            if (game.world.myAvatar.target != null)
            {
                game.world.setTarget(null);
            }
        }

        // This function mutes the player's chat for five minutes, or unmutes it.
        public static function muteToggle():void
        {
            if (game.chatF.amIMute())
            {
                Root.Game.chatF.unmuteMe();
            }
            else
            {
                Root.Game.chatF.muteMe(300000);
            }
        }

        // This function targets and attacks the first living monster in the cell whose name contains monName.
        public static function attackMonster(monName:String):void
        {
            var monster:Object = World.getMonster(monName);
            if (monster != null)
            {
                game.world.setTarget(monster);
                game.world.approachTarget();
            }
        }

        // This function moves the player to a cell and pad in the current map.
        public static function jump(cell:String="Enter", pad:String="Spawn"):void
        {
            game.world.moveToCell(cell, pad);
        }

        // This function makes the player rest.
        public static function rest():void
        {
            game.world.rest();
        }

        // This function joins a map at the given cell and pad.
        public static function join(mapName:String, cell:String="Enter", pad:String="Spawn"):void
        {
            game.world.gotoTown(mapName, cell, pad);
        }

        // This function equips the inventory item with the given ID.
        public static function equipItem(itemID:String):void
        {
            game.world.sendEquipItemRequest({
                "ItemID":parseInt(itemID)
            });
        }

        // This function equips a potion or other usable item.
        public static function equipUseableItem(itemID:int, sDesc:String, sFile:String, sName:String):void
        {
            game.world.equipUseableItem({
                "ItemID":itemID,
                "sDesc":sDesc,
                "sFile":sFile,
                "sName":sName
            });
        }

        // This function unequips the inventory item with the given ID.
        public static function unequipItem(itemID:String):void
        {
            game.world.sendUnequipItemRequest({
                "ItemID":parseInt(itemID)
            });
        }

        // This function unequips the usable item with the given name.
        public static function unequipUseableItem(itemName:String):void
        {
            game.world.unequipUseableItem(Inventory.getItem(itemName));
        }

        // This function goes to the player with the given name.
        public static function goTo(playerName:String):void
        {
            game.world["goto"](playerName);
        }

        // This function uses the inventory boost with the given item ID.
        public static function useBoost(itemID:String):void
        {
            var item:Object = Inventory.getItemByID(parseInt(itemID));
            if (item != null)
            {
                game.world.sendUseItemRequest(item);
            }
        }

        // This function picks up the map item with the given ID.
        public static function getMapItem(itemID:String):void
        {
            game.world.getMapItem(parseInt(itemID));
        }

        // This function returns whether a gold, XP, rep or class boost is active, picked by a word in boostType.
        public static function hasActiveBoost(boostType:String):String
        {
            if (boostType.toLowerCase().indexOf("gold") > -1)
            {
                return (game.world.myAvatar.objData.iBoostG > 0) ? Root.trueString : Root.falseString;
            }
            else if (boostType.toLowerCase().indexOf("xp") > -1)
            {
                return (game.world.myAvatar.objData.iBoostXP > 0) ? Root.trueString : Root.falseString;
            }
            else if (boostType.toLowerCase().indexOf("rep") > -1)
            {
                return (game.world.myAvatar.objData.iBoostRep > 0) ? Root.trueString : Root.falseString;
            }
            else if (boostType.toLowerCase().indexOf("class") > -1)
            {
                return (game.world.myAvatar.objData.iBoostCP > 0) ? Root.trueString : Root.falseString;
            }
            return Root.falseString;
        }

        // This function returns the player's class name.
        public static function className():String
        {
            return Root.quote(game.world.myAvatar.objData.strClassName.toUpperCase());
        }

        // This function returns the player's user ID.
        public static function userID():int
        {
            return game.world.myAvatar.uid;
        }

        // This function returns the player's character ID.
        public static function charID():int
        {
            return game.world.myAvatar.objData.CharID;
        }

        // This function returns the player's gender.
        public static function gender():String
        {
            return Root.quote(game.world.myAvatar.objData.strGender.toUpperCase());
        }

        // This function returns the player's data object.
        public static function playerData():Object
        {
            return game.world.myAvatar.objData;
        }

        // This function shows an item in a gear slot on the player, client side only ("Off" for an off-hand weapon).
        public static function setEquip(slot:*, equip:*):void
        {
            if (game.world.myAvatar.pMC.pAV.objData.eqp.Weapon == null)
            {
                return;
            }
            if (slot == "Off")
            {
                game.world.myAvatar.pMC.pAV.objData.eqp.Weapon.sLink = equip.sLink;
                game.world.myAvatar.pMC.loadWeaponOff(equip.sFile, equip.sLink);
                game.world.myAvatar.pMC.pAV.getItemByEquipSlot("Weapon").sType = "Dagger";
            }
            else
            {
                game.world.myAvatar.objData.eqp[slot] = equip;
                game.world.myAvatar.loadMovieAtES(slot, equip.sFile, equip.sLink);
            }
        }

        // This function returns the gear of the avatar with the given ID as JSON, or null when it isn't in the room.
        public static function getEquip(itemID:int):String
        {
            var avatar:* = game.world.avatars[itemID];
            return JSON.stringify(((avatar == null) || (avatar.objData == null)) ? null : avatar.objData.eqp);
        }

        // This function changes the player's shown name, client side only.
        public static function changeName(name:String):void
        {
            game.world.myAvatar.pMC.pAV.objData.strUsername = name.toUpperCase();
            game.world.myAvatar.objData.strUsername = name.toUpperCase();
            game.world.myAvatar.pMC.pname.ti.text = name.toUpperCase();
            game.ui.mcPortrait.strName.text = name.toUpperCase();
        }

        // This function changes the player's shown guild name, client side only.
        public static function changeGuild(name:String):void
        {
            game.world.myAvatar.pMC.pname.tg.text = name.toUpperCase();
            game.world.myAvatar.objData.guild.Name = name.toUpperCase();
            game.world.myAvatar.pMC.pAV.objData.guild.Name = name.toUpperCase();
        }

        // This function shows the player as Non Member, Member or Moderator, client side only.
        public static function changeAccessLevel(type:String):void
        {
            if (type == "Non Member")
            {
                game.world.myAvatar.pMC.pname.ti.textColor = 0xFFFFFF;
                game.world.myAvatar.pMC.pname.filters = [new GlowFilter(0, 1, 3, 3, 64, 1)];
                game.world.myAvatar.objData.iUpgDays = -1;
                game.world.myAvatar.objData.iUpg = 0;
            }
            else if (type == "Member")
            {
                game.world.myAvatar.pMC.pname.ti.textColor = 9229823;
                game.world.myAvatar.pMC.pname.filters = [new GlowFilter(0, 1, 3, 3, 64, 1)];
                game.world.myAvatar.objData.iUpgDays = 30;
                game.world.myAvatar.objData.iUpg = 1;
            }
            else if (type == "Moderator")
            {
                game.world.myAvatar.pMC.pname.ti.textColor = 16698168;
                game.world.myAvatar.pMC.pname.filters = [new GlowFilter(0, 1, 3, 3, 64, 1)];
                game.world.myAvatar.objData.intAccessLevel = 60;
            }
        }

        // This function changes the player's shown class name, client side only.
        public static function changeClass(name:String):void
        {
            game.ui.mcPortrait.strClass.text = name;
            game.world.myAvatar.objData.strClassName = name;
        }

        // This function returns whether the player's target is the monster with the given ID.
        public static function hasTargetByID(monID:int):String
        {
            var monster:Object = game.world.getMonster(monID);
            return ((game.world.myAvatar.target == monster) && (game.world.myAvatar.target.dataLeaf.intHP > 0)) ? Root.trueString : Root.falseString;
        }

        // This function restarts the player's AFK timer. The player has no user tree entry until the map has loaded.
        public static function afkPostpone():void
        {
            var ts:* = new Date().getTime();
            var userTree:* = game.world.uoTree[game.sfc.myUserName];
            if (userTree != null)
            {
                userTree.afkts = ts;
            }
        }

        // This function clears the player's AFK status.
        public static function cancelAfk():void
        {
            game.world.afkPostpone();
        }

        // This function returns whether the player's avatar has loaded.
        public static function isAvatarLoaded():String
        {
            return ((game.world.myAvatar.invLoaded) || (game.world.myAvatar.pMC.artLoaded())) ? Root.trueString : Root.falseString;
        }

        // #endregion
    }
}
