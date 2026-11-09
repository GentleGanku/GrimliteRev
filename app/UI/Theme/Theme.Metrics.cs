namespace Grimoire.UI
{
    public static partial class Theme
    {
        #region Classes

        /// <summary>
        /// Layout sizes in pixels for windows built in code and for new windows. Windows laid out in the designer keep
        /// their own sizes.
        /// </summary>
        public static class Metrics
        {
            #region Fields

            /// <summary>
            /// Height of buttons and single-line text boxes.
            /// </summary>
            public const int ControlHeight = 23;

            /// <summary>
            /// Width of a dialog's OK and Cancel buttons.
            /// </summary>
            public const int DialogButtonWidth = 75;

            /// <summary>
            /// Space from a dialog's right edge to the left edge of its last button; each button further left adds this
            /// again.
            /// </summary>
            public const int DialogButtonSlot = 80;

            /// <summary>
            /// Space from a dialog's bottom edge to the top of its buttons.
            /// </summary>
            public const int DialogButtonBottom = 30;

            /// <summary>
            /// Space between a dialog's edge and its content.
            /// </summary>
            public const int DialogMargin = 5;

            /// <summary>
            /// Space above a section heading in a list of rows.
            /// </summary>
            public const int SectionGap = 12;

            /// <summary>
            /// Space above the first heading in a list of rows, and below every heading.
            /// </summary>
            public const int HeadingGap = 4;

            /// <summary>
            /// Space above and below a row in a list of rows.
            /// </summary>
            public const int RowGap = 2;

            /// <summary>
            /// Space between a row's two columns.
            /// </summary>
            public const int ColumnGap = 16;

            #endregion
        }

        #endregion
    }
}
