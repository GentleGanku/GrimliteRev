package grimoire.backgrounds
{
    import flash.display.DisplayObjectContainer;
    import flash.display.MovieClip;
    import flash.events.Event;

    // A custom background for the Log-in, Server Selection and Loading screens. The bridge keeps three copies (Root's
    // Main, Standby and Loader backgrounds) and shows at most one at a time, so a copy that isn't on screen stops every
    // clip in it that was playing and starts the same clips again when it's shown. Copies start paused, since they're
    // created off screen.
    public class Background extends MovieClip
    {
        // #region Fields

        // The clips this copy stopped, which are the ones it starts again.
        private var paused:Array = [];

        // #endregion

        // #region Constructors

        public function Background()
        {
            addEventListener(Event.ADDED_TO_STAGE, onShown);
            addEventListener(Event.REMOVED_FROM_STAGE, onHidden);
            pause(this);
        }

        // #endregion

        // #region Methods

        private function onShown(e:Event):void
        {
            for each (var clip:MovieClip in paused)
            {
                clip.play();
            }
            paused = [];
        }

        private function onHidden(e:Event):void
        {
            pause(this);
        }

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
