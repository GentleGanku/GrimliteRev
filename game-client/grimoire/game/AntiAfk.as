package grimoire.game
{
    import flash.events.TimerEvent;
    import flash.utils.Timer;
    import grimoire.Root;

    // Anti-AFK. The AFK status comes from the server, which marks an idle player AFK (afk: true in their uotls). While
    // this is on, the bridge clears that status the frame it arrives, through the game's own afkPostpone, and sends the
    // game's "not AFK" message every few minutes as a keep-alive.
    public class AntiAfk
    {
        // #region Fields

        private static const KEEP_ALIVE_MS:int = 180000;

        private static var game:* = Root.Game;
        private static var enabled:Boolean = false;
        private static var keepAlive:Timer;

        // #endregion

        // #region Methods

        // This function turns Anti-AFK on or off. Turning it on clears an AFK status the player already has.
        public static function setEnabled(enable:Boolean):void
        {
            enabled = enable;
            if (keepAlive == null)
            {
                keepAlive = new Timer(KEEP_ALIVE_MS);
                keepAlive.addEventListener(TimerEvent.TIMER, onKeepAlive);
            }
            if (enable)
            {
                keepAlive.start();
                clear();
            }
            else
            {
                keepAlive.stop();
            }
        }

        // This function clears the AFK status the frame the server sets it. Root calls it every frame; while Anti-AFK is
        // off it costs one check.
        public static function update():void
        {
            if (enabled && isAfk())
            {
                clear();
            }
        }

        private static function isAfk():Boolean
        {
            var leaf:* = ownLeaf();
            return leaf != null && leaf.afk == true;
        }

        // afkPostpone sends "not AFK" only while the status is set, and at most twice a second.
        private static function clear():void
        {
            if (ownLeaf() != null)
            {
                game.world.afkPostpone();
            }
        }

        private static function onKeepAlive(e:TimerEvent):void
        {
            if (enabled && ownLeaf() != null)
            {
                game.sfc.sendXtMessage("zm", "afk", [false], "str", 1);
            }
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
