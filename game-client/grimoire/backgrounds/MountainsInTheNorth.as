package grimoire.backgrounds
{
    import flash.display.MovieClip;
    // import flash.events.MouseEvent;

    public class MountainsInTheNorth extends MovieClip
    {
        // #region Constructors

        // Uncomment the two listeners in this constructor, the import and the two handlers below to drag the background
        // into place and log its x and y.
        public function MountainsInTheNorth(name:String)
        {
            this.name = name;
            this.x = -1015.7;
            this.y = -252.1;

            // this.addEventListener(MouseEvent.MOUSE_DOWN, this.onDragStart);
            // this.addEventListener(MouseEvent.MOUSE_UP, this.onDragEnd);
        }

        // #endregion

        // #region Methods

        // This function drags the background's position to a corresponding x and y coordinate.
        // private function onDragStart(e:MouseEvent):void
        // {
        //     this.startDrag();
        // }

        // This function stops the background's position from being dragged, and logs the final x and y coordinates.
        // private function onDragEnd(e:MouseEvent):void
        // {
        //     this.stopDrag();
        //     trace("Background position has been changed to x: " + this.x + ", y: " + this.y + ".");
        // }

        // #endregion
    }
}
