package grimoire.modifiers
{
    import flash.events.MouseEvent;
    import flash.net.SharedObject;
    import grimoire.Root;
    import grimoire.game.Skill;

    // The client options C# switches: infinite range, Lag Killer, hidden players, cutscene skipping, walk speed,
    // the game's preferences while a bot runs, and the Custom Drops UI.
    public class Options
    {
        // #region Fields

        public static var _visibility:Boolean = true;
        public static var oneTime:Object = {lagKiller:false, setFPS:false};
        private static var game:* = Root.Game;

        // #endregion

        // #region Methods

        // This function sets the six skills' range to 20000, or back to the ranges Skill.getRange kept.
        public static function toggleInfiniteRange(toggle:Boolean):void
        {
            var i:int = 0;
            var originalRange:int;
            while (i < 6)
            {
                if (toggle)
                {
                    game.world.actions.active[i].range = 20000;
                }
                else
                {
                    originalRange = parseInt(Skill.skillRange.split(";")[i]);
                    game.world.actions.active[i].range = originalRange;
                }
                i++;
            }
        }

        // This function moves the target onto the player, client side only.
        public static function setEnemyMagnet():void
        {
            if (game.world.myAvatar.target != null)
            {
                game.world.myAvatar.target.pMC.x = game.world.myAvatar.pMC.x;
                game.world.myAvatar.target.pMC.y = game.world.myAvatar.pMC.y;
            }
        }

        // This function hides the game world (Lag Killer) when visibility is false, with a one-time notice.
        public static function toggleLagKiller(visibility:Boolean):void
        {
            if (!visibility && !oneTime.lagKiller)
            {
                Root.msgBox("The game screen is on Lag Killer mode. This mode improves the client's performance. You can turn it off by going to the Options tab on the main menu and untick the option.");
                oneTime.lagKiller = true;
            }
            _visibility = visibility;
            game.world.visible = visibility;
        }

        // This function hides or shows every other player's avatar in the room. Plugins call it as DestroyPlayers.
        public static function hidePlayers(hide:Boolean):void
        {
            var avatar:*;
            for each (avatar in game.world.avatars)
            {
                if (avatar != null && avatar.pnm != null && !avatar.isMyAvatar)
                {
                    if (hide)
                    {
                        avatar.hideMC();
                    }
                    else
                    {
                        avatar.showMC();
                    }
                }
            }
        }

        // This function removes the playing cutscene, moves to cell and pad when needed, and shows the interface again.
        public static function skipCutscenes(cell:String, pad:String):void
        {
            while (game.mcExtSWF.numChildren > 0)
            {
                game.mcExtSWF.removeChildAt(0);
            }
            if (game.world.strFrame != cell)
            {
                game.world.moveToCell(cell, pad);
            }
            if (_visibility)
            {
                game.world.visible = true;
            }
            game.showInterface();
        }

        // This function sets the player's walk speed.
        public static function setWalkSpeed(speed:int):void
        {
            game.world.WALKSPEED = speed;
        }

        // This function switches off Untarget Dead, Reaccept Quest and Decline Warning while a bot runs, then back on.
        // A SharedObject keeps them too, so a crash mid-bot can't save them switched off.
        public static function toggleAdvancedOpt(running:Boolean = false):void
        {
            var data:* = game.litePreference.data;
            var store:SharedObject = SharedObject.getLocal("grimliteAdvancedOpt");
            var saved:Object = store.data.saved;
            var key:String;
            if (running)
            {
                if (saved == null)
                {
                    saved = {"bUntargetDead": data.bUntargetDead, "bReaccept": data.bReaccept};
                    if (data.bCustomDrops)
                    {
                        saved.warnDecline = data.dOptions["warnDecline"];
                    }
                    store.data.saved = saved;
                    store.flush();
                }
                for (key in saved)
                {
                    if (key == "warnDecline")
                    {
                        data.dOptions["warnDecline"] = false;
                    }
                    else
                    {
                        data[key] = false;
                    }
                }
            }
            else if (saved != null)
            {
                for (key in saved)
                {
                    if (key == "warnDecline")
                    {
                        data.dOptions["warnDecline"] = saved[key];
                    }
                    else
                    {
                        data[key] = saved[key];
                    }
                }
                delete store.data.saved;
                store.flush();
            }
        }

        // This function returns whether the Custom Drops UI's menu is open (false while that UI is off).
        public static function isDropMenuOpen():String
        {
            return (game.litePreference.data.bCustomDrops && game.cDropsUI && game.cDropsUI.isMenuOpen()) ? Root.trueString : Root.falseString;
        }

        // This function clicks the Custom Drops UI's menu open when it is closed, or regardless when force is true.
        public static function toggleDropUIOpt(force:Boolean):void
        {
            var data:* = game.litePreference.data;
            if (data.bCustomDrops)
            {
                if (force || (data.dOptions["dragMode"] && !game.cDropsUI.isMenuOpen()))
                {
                    game.cDropsUI.mcDraggable.menuBar.dispatchEvent(new MouseEvent(MouseEvent.CLICK));
                }
                else if (force || (!data.dOptions["dragMode"] && !game.cDropsUI.isMenuOpen()))
                {
                    game.cDropsUI.inner_menu.dispatchEvent(new MouseEvent(MouseEvent.CLICK));
                }
            }
        }

        // This function turns off the game's death ad.
        public static function disableDeathAd():void
        {
            game.userPreference.data.bDeathAd = false;
        }

        // This function lets the player chat by setting their activation flag to 5.
        public static function enableChat():void
        {
            if (game.world.myAvatar.objData.intActivationFlag != 5)
            {
                game.world.myAvatar.objData.intActivationFlag = 5;
            }
        }

        // #endregion
    }
}
