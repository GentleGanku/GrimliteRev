package grimoire.modifiers
{
    import flash.utils.clearTimeout;
    import flash.utils.getTimer;
    import flash.utils.setTimeout;
    import grimoire.Root;

    // Anti-AFK: cancels the AFK status the server sets on an idle player, through the game's own afkPostpone. The
    // player's own /afk is cancelled two seconds later, and never twice within a minute.
    public class AntiAfk
    {
        // #region Fields

        private static const MANUAL_DELAY_MS:int = 2000;
        // How long after the player's own AFK request the server's confirmation still counts as that request.
        private static const MANUAL_WINDOW_MS:int = 3000;
        private static const MIN_GAP_MS:int = 60000;
        // Lets the game write afk into the player's leaf before afkPostpone checks it.
        private static const SETTLE_MS:int = 50;

        private static var game:* = Root.Game;
        private static var enabled:Boolean = false;
        private static var manualAt:int = int.MIN_VALUE / 2;
        private static var lastCancelAt:int = int.MIN_VALUE / 2;
        private static var pending:uint = 0;

        // #endregion

        // #region Methods

        // This function turns Anti-AFK on or off. Turning it on cancels an AFK status the player already has, within the
        // same one-per-minute limit.
        public static function setEnabled(enable:Boolean):void
        {
            enabled = enable;
            if (!enable)
            {
                cancelPending();
                return;
            }
            var leaf:* = ownLeaf();
            if (leaf != null && leaf.afk == true)
            {
                schedule(SETTLE_MS);
            }
        }

        // This function notes the player's own AFK request (afk: true), so its cancel waits.
        public static function onManualAfk():void
        {
            manualAt = getTimer();
        }

        // This function catches an AFK status that arrived without a uotls packet. Root calls it every frame; it only
        // schedules when no cancel is pending, and costs one check while Anti-AFK is off.
        public static function update():void
        {
            if (!enabled || pending != 0)
            {
                return;
            }
            var leaf:* = ownLeaf();
            if (leaf != null && leaf.afk == true)
            {
                schedule((getTimer() - manualAt) <= MANUAL_WINDOW_MS ? MANUAL_DELAY_MS : SETTLE_MS);
            }
        }

        // This function schedules a cancel when a uotls packet (name, then "key:value,...") sets the player AFK.
        public static function onUserUpdate(name:String, props:String):void
        {
            if (enabled && props != null && props.indexOf("afk:true") > -1 && isOwnName(name))
            {
                schedule((getTimer() - manualAt) <= MANUAL_WINDOW_MS ? MANUAL_DELAY_MS : SETTLE_MS);
            }
        }

        // This function keeps one pending cancel, at the later of the delay and a minute after the last cancel.
        private static function schedule(delay:int):void
        {
            cancelPending();
            var now:int = getTimer();
            var at:int = Math.max(now + delay, lastCancelAt + MIN_GAP_MS);
            pending = setTimeout(cancelIfAfk, at - now);
        }

        // This function drops the waiting cancel.
        private static function cancelPending():void
        {
            if (pending != 0)
            {
                clearTimeout(pending);
                pending = 0;
            }
        }

        // This function cancels the AFK status through afkPostpone, which sends "not AFK" only while it is set.
        private static function cancelIfAfk():void
        {
            pending = 0;
            var leaf:* = ownLeaf();
            if (enabled && leaf != null && leaf.afk == true)
            {
                game.world.afkPostpone();
                lastCancelAt = getTimer();
            }
        }

        // This function returns whether name is the player's, ignoring case.
        private static function isOwnName(name:String):Boolean
        {
            return name != null && game.sfc != null && game.sfc.myUserName != null && name.toLowerCase() == String(game.sfc.myUserName).toLowerCase();
        }

        // This function returns the player's own entry in the world's user tree, or null before login. The game looks it up
        // by sfc.myUserName as is (afkPostpone) and elsewhere in lowercase, so both are tried.
        private static function ownLeaf():*
        {
            if (game == null || game.world == null || game.world.uoTree == null || game.sfc == null || game.sfc.myUserName == null)
            {
                return null;
            }
            var name:String = String(game.sfc.myUserName);
            return game.world.uoTree[name] || game.world.uoTree[name.toLowerCase()];
        }

        // #endregion
    }
}
