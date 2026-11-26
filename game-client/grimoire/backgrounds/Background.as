package grimoire.backgrounds
{
    import flash.display.DisplayObject;
    import flash.display.DisplayObjectContainer;
    import flash.display.MovieClip;
    import flash.events.Event;
    import flash.external.ExternalInterface;
    import flash.utils.getQualifiedClassName;
    import grimoire.Root;

    // A custom background for the Log-in, Server Selection and Loading screens, and the switcher that shows them. Three
    // copies are kept (main, standby, loader) and at most one is on screen, so a copy off screen pauses its clips.
    public class Background extends MovieClip
    {
        // #region Fields

        public static var list:Array;
        // The shown background's place in list, or below 0 for the game's own backgrounds.
        public static var index:Number;
        public static var main:MovieClip;
        public static var standby:MovieClip;
        public static var loader:MovieClip;
        // The game's own connection and loading art, kept so setBackgroundIndex can put it back.
        private static var officialStandby:DisplayObject;
        private static var officialLoader:DisplayObject;
        // The clips this copy stopped, which are the ones it starts again.
        private var paused:Array = [];

        // #endregion

        // #region Constructors

        // This function creates a copy that starts paused, since copies are created off screen.
        public function Background()
        {
            addEventListener(Event.ADDED_TO_STAGE, onShown);
            addEventListener(Event.REMOVED_FROM_STAGE, onHidden);
            pause(this);
        }

        // #endregion

        // #region Methods

        // This function reads the background C# has set and creates its three copies. The list is filled here, not in
        // its declaration, since a base class can't build its subclasses while it is being defined.
        public static function init():void
        {
            index = Root.DebugMode ? 1 : Number(ExternalInterface.call("getBackgroundIndex"));
            list =
            [
                FabledForest,
                MountainsInTheNorth
            ];

            if (index >= 0)
            {
                main = new list[index]("MainBackground");
                standby = new list[index]("StandbyBackground");
                loader = new list[index]("LoaderBackground");
            }
        }

        // This function shows the backgrounds at the given places in list on the Log-in, connection and loading
        // screens, keeping the game's own art for setBackgroundIndex.
        public static function shiftBackgrounds(main:int = 0, standby:int = 0, loader:int = 0):void
        {
            var game:* = Root.Game;
            if (index < 0)
            {
                index = Root.DebugMode ? 0 : Number(ExternalInterface.call("getBackgroundIndex"));
            }

            if (index != main)
            {
                index = main;

                Background.main = new list[main]("MainBackground");
                Background.standby = new list[standby]("StandbyBackground");
                Background.loader = new list[loader]("LoaderBackground");
            }

            if (game.mcLogin)
            {
                game.mcLogin.mcTitle.removeChildAt(0);
                game.mcLogin.mcTitle.addChild(Background.main);
                game.mcLogin.mcTitle.visible = true;
            }

            if (!isCustomBackground(game.mcConnDetail.getChildAt(0)))
            {
                officialStandby = game.mcConnDetail.getChildAt(0);
            }
            game.mcConnDetail.removeChildAt(0);
            game.mcConnDetail.addChildAt(Background.standby, 0);

            if (!isCustomBackground(game.ldrMC.getChildAt(0)))
            {
                officialLoader = game.ldrMC.getChildAt(0);
            }
            game.ldrMC.removeChildAt(0);
            game.ldrMC.addChildAt(Background.loader, 0);
        }

        // This function switches to a custom background (index 0 and up) or back to the game's own (below 0) without
        // a restart.
        public static function setBackgroundIndex(index:Number):void
        {
            var game:* = Root.Game;
            if (index >= 0)
            {
                game.params.sBG = "";
                Background.index = index;
                main = new list[index]("MainBackground");
                standby = new list[index]("StandbyBackground");
                loader = new list[index]("LoaderBackground");
                shiftBackgrounds(index, index, index);
                return;
            }

            Background.index = index;
            game.params.sBG = game.params.vars.sBG;
            if (officialStandby && isCustomBackground(game.mcConnDetail.getChildAt(0)))
            {
                game.mcConnDetail.removeChildAt(0);
                game.mcConnDetail.addChildAt(officialStandby, 0);
            }
            if (officialLoader && isCustomBackground(game.ldrMC.getChildAt(0)))
            {
                game.ldrMC.removeChildAt(0);
                game.ldrMC.addChildAt(officialLoader, 0);
            }
            if (game.mcLogin)
            {
                game.loadTitle();
            }
        }

        // This function returns whether a display object is one of these custom backgrounds.
        private static function isCustomBackground(child:DisplayObject):Boolean
        {
            return getQualifiedClassName(child).indexOf("grimoire.backgrounds::") == 0;
        }

        // This function starts the clips this copy paused, now that it is on screen.
        private function onShown(e:Event):void
        {
            for each (var clip:MovieClip in paused)
            {
                clip.play();
            }
            paused = [];
        }

        // This function pauses this copy's playing clips once it leaves the screen.
        private function onHidden(e:Event):void
        {
            pause(this);
        }

        // This function stops every playing clip in container and its children, and remembers them.
        private function pause(container:DisplayObjectContainer):void
        {
            var clip:MovieClip = container as MovieClip;
            if ((clip != null) && clip.isPlaying)
            {
                clip.stop();
                paused.push(clip);
            }
            for (var i:int = 0; i < container.numChildren; i++)
            {
                var child:DisplayObjectContainer = container.getChildAt(i) as DisplayObjectContainer;
                if (child != null)
                {
                    pause(child);
                }
            }
        }

        // #endregion
    }
}
