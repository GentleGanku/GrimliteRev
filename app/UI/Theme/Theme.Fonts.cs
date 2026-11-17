using System.Drawing;

namespace Grimoire.UI
{
    public static partial class Theme
    {
        #region Classes

        /// <summary>
        /// The type styles in use. Windows keep their own font; these are for the controls that differ from it. Nothing
        /// here is applied automatically, because changing a window's font rescales its layout (AutoScaleMode.Font).
        /// </summary>
        public static class Fonts
        {
            #region Fields

            private const string SansSerif = "Microsoft Sans Serif";
            private const string SegoeUi = "Segoe UI";

            #endregion

            #region Properties

            /// <summary>
            /// Default text, for controls that shouldn't follow the font picked in config.json.
            /// </summary>
            public static Font Body
            {
                get;
            } = new Font(SansSerif, 8.25F);

            /// <summary>
            /// Checkboxes and labels in Bot Manager's dense columns.
            /// </summary>
            public static Font Compact
            {
                get;
            } = new Font(SansSerif, 8F);

            /// <summary>
            /// Emphasised options, such as the custom options in Fast travels.
            /// </summary>
            public static Font Bold
            {
                get;
            } = new Font(SansSerif, 8.25F, FontStyle.Bold);

            /// <summary>
            /// Section labels in Bot Manager.
            /// </summary>
            public static Font Underline
            {
                get;
            } = new Font(SansSerif, 8.25F, FontStyle.Underline);

            /// <summary>
            /// Controls hit at a glance, such as the Go button in Fast travels.
            /// </summary>
            public static Font Large
            {
                get;
            } = new Font(SansSerif, 12F);

            /// <summary>
            /// The version line on the About window.
            /// </summary>
            public static Font Subtitle
            {
                get;
            } = new Font(SansSerif, 9.75F);

            /// <summary>
            /// The name on the About window.
            /// </summary>
            public static Font Title
            {
                get;
            } = new Font(SansSerif, 15.75F);

            /// <summary>
            /// The Hotkeys and Packet spammer lists.
            /// </summary>
            public static Font List
            {
                get;
            } = new Font(SegoeUi, 8.25F);

            /// <summary>
            /// The first item of the main menu.
            /// </summary>
            public static Font Menu
            {
                get;
            } = new Font(SegoeUi, 9F, FontStyle.Bold);

            /// <summary>
            /// The small badges on menu items: NEW! and DISABLED WHILE CAMOUFLAGED (ItemBadge).
            /// </summary>
            public static Font Badge
            {
                get;
            } = new Font(SegoeUi, 6F, FontStyle.Bold);

            #endregion
        }

        #endregion
    }
}
