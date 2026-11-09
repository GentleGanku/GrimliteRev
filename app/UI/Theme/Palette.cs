using System.Drawing;

namespace Grimoire.UI
{
    /// <summary>
    /// The colours of one interface theme. A new theme is one more instance of this class; <see cref="Dark"/> holds the
    /// exact values Grimlite Rev has always used.
    /// </summary>
    public sealed class Palette
    {
        #region Fields

        /// <summary>
        /// The look Grimlite Rev ships with.
        /// </summary>
        public static readonly Palette Dark = new Palette
        {
            Name = "Dark",
            Background = Color.FromArgb(28, 32, 40),
            Surface = Color.FromArgb(45, 51, 66),
            ChartBackground = Color.FromArgb(60, 63, 65),
            Text = Color.FromArgb(220, 220, 220),
            TextStrong = Color.FromArgb(255, 255, 255),
            TextDim = Color.FromArgb(200, 200, 200),
            TabText = Color.FromArgb(201, 203, 203),
            TabCloseMark = Color.FromArgb(245, 245, 245),
            Muted = Color.FromArgb(128, 128, 128),
            Accent = Color.FromArgb(245, 32, 71),
            AccentText = Color.FromArgb(246, 64, 97),
            Disabled = Color.FromArgb(81, 81, 81),
            Border = Color.FromArgb(54, 61, 78),
            TreeLine = Color.FromArgb(169, 169, 169),
            Success = Color.FromArgb(50, 205, 50),
            Shades = new ControlShades
            {
                BlueBackground = Color.FromArgb(66, 77, 95),
                DarkBlueBackground = Color.FromArgb(52, 57, 66),
                SunkenBackground = Color.FromArgb(36, 41, 53),
                LighterBackground = Color.FromArgb(95, 101, 102),
                LightestBackground = Color.FromArgb(85, 96, 125),
                LightBorder = Color.FromArgb(69, 79, 103),
                DarkBorder = Color.FromArgb(51, 51, 51),
                DarkBlueBorder = Color.FromArgb(51, 61, 78),
                LightBlueBorder = Color.FromArgb(86, 97, 114),
                BlueSelection = Color.FromArgb(75, 110, 175),
                GreySelection = Color.FromArgb(62, 70, 91),
                DarkGreySelection = Color.FromArgb(22, 25, 32),
                ActiveControl = Color.FromArgb(159, 178, 196)
            }
        };

        #endregion

        #region Constructors

        private Palette()
        {
        }

        #endregion

        #region Properties

        /// <summary>
        /// The theme's name as shown to the user.
        /// </summary>
        public string Name
        {
            get;
            private set;
        }

        /// <summary>
        /// Windows, lists, text boxes and menus.
        /// </summary>
        public Color Background
        {
            get;
            private set;
        }

        /// <summary>
        /// Buttons and raised areas.
        /// </summary>
        public Color Surface
        {
            get;
            private set;
        }

        /// <summary>
        /// The background of the DPS chart.
        /// </summary>
        public Color ChartBackground
        {
            get;
            private set;
        }

        /// <summary>
        /// Default text.
        /// </summary>
        public Color Text
        {
            get;
            private set;
        }

        /// <summary>
        /// Text that stands out from Text, such as the selected tab and the input box prompt.
        /// </summary>
        public Color TextStrong
        {
            get;
            private set;
        }

        /// <summary>
        /// The slightly dimmer text of the main window's travel buttons.
        /// </summary>
        public Color TextDim
        {
            get;
            private set;
        }

        /// <summary>
        /// Unselected tabs.
        /// </summary>
        public Color TabText
        {
            get;
            private set;
        }

        /// <summary>
        /// The close mark on tabs.
        /// </summary>
        public Color TabCloseMark
        {
            get;
            private set;
        }

        /// <summary>
        /// Grabber tree nodes that are still collapsed.
        /// </summary>
        public Color Muted
        {
            get;
            private set;
        }

        /// <summary>
        /// The brand red on menus and Bot Manager's section labels.
        /// </summary>
        public Color Accent
        {
            get;
            private set;
        }

        /// <summary>
        /// A lighter red for text in the accent colour, such as headings in Shortcuts.
        /// </summary>
        public Color AccentText
        {
            get;
            private set;
        }

        /// <summary>
        /// Text of controls that are turned off.
        /// </summary>
        public Color Disabled
        {
            get;
            private set;
        }

        /// <summary>
        /// Tab-control borders.
        /// </summary>
        public Color Border
        {
            get;
            private set;
        }

        /// <summary>
        /// The connecting lines of Bot Manager's bot tree.
        /// </summary>
        public Color TreeLine
        {
            get;
            private set;
        }

        /// <summary>
        /// Good state, such as the NEW! mark and the custom commands link.
        /// </summary>
        public Color Success
        {
            get;
            private set;
        }

        /// <summary>
        /// The extra shades DarkUI draws its controls with.
        /// </summary>
        public ControlShades Shades
        {
            get;
            private set;
        }

        #endregion

        #region Classes

        /// <summary>
        /// Shades DarkUI uses inside its controls (hover, pressed, selection and border tones). They're named after
        /// their <see cref="DarkUI.Config.Colors"/> properties because DarkUI doesn't document which state uses which.
        /// </summary>
        public sealed class ControlShades
        {
            #region Properties

            public Color BlueBackground
            {
                get;
                internal set;
            }

            public Color DarkBlueBackground
            {
                get;
                internal set;
            }

            /// <summary>
            /// DarkUI's ProgressBarMediumBackground and MenuGreySelection.
            /// </summary>
            public Color SunkenBackground
            {
                get;
                internal set;
            }

            /// <summary>
            /// DarkUI's LighterBackground and HighlightBase.
            /// </summary>
            public Color LighterBackground
            {
                get;
                internal set;
            }

            public Color LightestBackground
            {
                get;
                internal set;
            }

            /// <summary>
            /// DarkUI's LightBorder and BlueHighlight.
            /// </summary>
            public Color LightBorder
            {
                get;
                internal set;
            }

            public Color DarkBorder
            {
                get;
                internal set;
            }

            public Color DarkBlueBorder
            {
                get;
                internal set;
            }

            public Color LightBlueBorder
            {
                get;
                internal set;
            }

            public Color BlueSelection
            {
                get;
                internal set;
            }

            public Color GreySelection
            {
                get;
                internal set;
            }

            public Color DarkGreySelection
            {
                get;
                internal set;
            }

            public Color ActiveControl
            {
                get;
                internal set;
            }

            #endregion
        }

        #endregion
    }
}
