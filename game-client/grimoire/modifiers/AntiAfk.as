package grimoire.modifiers
{
    import flash.utils.clearTimeout;
    import flash.utils.getTimer;
    import flash.utils.setTimeout;
    import grimoire.Root;

    // Anti-AFK. The AFK status comes from the server, which marks an idle player AFK (afk: true in their uotls); the game
    // client has no AFK timer of its own running (World.afkTimerHandler is never wired up). While this is on, the bridge
    // cancels the status through the game's own afkPostpone: at once when the server set it, two seconds later when the
    // player asked for it (/afk or the AFK toggle; the game answers "too soon" to a quicker second request), and never
    // twice within a minute.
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

        // Root calls this when the game sends the player's own AFK request (afk: true).
        public static function onManualAfk():void
        {
            manualAt = getTimer();
        }

        // Root calls this every frame, for an AFK status that arrives some other way than a uotls packet. It only schedules
        // when no cancel is pending, so it never pushes a waiting cancel back; while Anti-AFK is off it costs one check.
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

        // Root calls this for every uotls packet (name, then "key:value,..."). When it sets the player AFK, the cancel is
        // scheduled.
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

        private static function cancelPending():void
        {
            if (pending != 0)
            {
                clearTimeout(pending);
                pending = 0;
            }
        }

        // afkPostpone sends "not AFK" only while the status is set.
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
