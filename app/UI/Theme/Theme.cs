using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// Grimlite Rev's design system: the current palette, the type styles (<see cref="Fonts"/>) and the layout sizes
    /// (<see cref="Metrics"/>). Windows deriving from <see cref="ThemedForm"/> take their colours from here.
    /// </summary>
    public static partial class Theme
    {
        #region Fields

        private static readonly ConditionalWeakTable<object, Overrides> Styled = new ConditionalWeakTable<object, Overrides>();

        #endregion

        #region Events

        /// <summary>
        /// Raised on the UI thread after <see cref="Use"/> switched the palette. Every <see cref="ThemedForm"/> applies
        /// the new palette here.
        /// </summary>
        public static event EventHandler Changed;

        #endregion

        #region Properties

        /// <summary>
        /// The palette in use.
        /// </summary>
        public static Palette Current
        {
            get;
            private set;
        } = Palette.Dark;

        #endregion

        #region Methods

        /// <summary>
        /// Switches the interface to <paramref name="palette"/>: writes it into <see cref="ThemeColors"/>, raises
        /// <see cref="Changed"/> and repaints every open window. Call it on the UI thread, after the main window exists:
        /// ThemeColors reads Root.LightMode when it initialises, and Root's static list builds most windows.
        /// </summary>
        public static void Use(Palette palette)
        {
            Current = palette ?? throw new ArgumentNullException(nameof(palette));
            WriteDarkUiColors(palette);
            Changed?.Invoke(null, EventArgs.Empty);
            foreach (Form form in Application.OpenForms.Cast<Form>().ToArray())
            {
                form.Invalidate(true);
            }
        }

        /// <summary>
        /// Styles <paramref name="root"/> and everything inside it with the current palette. Windows deriving from
        /// <see cref="ThemedForm"/> do this by themselves.
        /// </summary>
        public static void Apply(Control root)
        {
            ThemeApplier.Apply(root, Current);
        }

        /// <summary>
        /// Gives <paramref name="target"/> (a control or a tool strip item) a text colour other than its type's default.
        /// </summary>
        public static void SetRole(object target, ThemeRole role)
        {
            OverridesOf(target).Text = role;
        }

        /// <summary>
        /// Gives <paramref name="target"/> (a control or a tool strip item) a background other than its type's default.
        /// </summary>
        public static void SetBackRole(object target, ThemeRole role)
        {
            OverridesOf(target).Back = role;
        }

        /// <summary>
        /// Runs <paramref name="style"/> each time <paramref name="target"/> is styled, for colours that aren't a plain
        /// text or background, such as a tree's lines.
        /// </summary>
        public static void Bind(object target, Action<Palette> style)
        {
            OverridesOf(target).Styles.Add(style);
        }

        /// <summary>
        /// The palette colour for <paramref name="role"/>.
        /// </summary>
        public static Color ColorOf(ThemeRole role)
        {
            switch (role)
            {
                case ThemeRole.Background:
                    return Current.Background;
                case ThemeRole.Surface:
                    return Current.Surface;
                case ThemeRole.Accent:
                    return Current.Accent;
                case ThemeRole.AccentText:
                    return Current.AccentText;
                case ThemeRole.Success:
                    return Current.Success;
                default:
                    return Current.Text;
            }
        }

        /// <summary>
        /// The text colour of <paramref name="target"/>: its role, or Text.
        /// </summary>
        internal static Color TextOf(object target)
        {
            return Styled.TryGetValue(target, out Overrides overrides) && overrides.Text.HasValue ? ColorOf(overrides.Text.Value) : Current.Text;
        }

        /// <summary>
        /// Applies what was set on <paramref name="target"/> with <see cref="SetRole"/>, <see cref="SetBackRole"/> and
        /// <see cref="Bind"/>. It runs after the type's own styling, so these always win.
        /// </summary>
        internal static void ApplyOverrides(object target, Action<Color> setText, Action<Color> setBack)
        {
            if (!Styled.TryGetValue(target, out Overrides overrides))
            {
                return;
            }
            if (overrides.Text.HasValue)
            {
                setText(ColorOf(overrides.Text.Value));
            }
            if (overrides.Back.HasValue)
            {
                setBack(ColorOf(overrides.Back.Value));
            }
            foreach (Action<Palette> style in overrides.Styles)
            {
                style(Current);
            }
        }

        private static Overrides OverridesOf(object target)
        {
            return Styled.GetValue(target, key => new Overrides());
        }

        /// <summary>
        /// Maps the palette onto <see cref="ThemeColors"/>. Several of its roles share one palette role, as they always
        /// have. Its Brightness setter is left alone because it recomputes every role from
        /// DarkBase.
        /// </summary>
        private static void WriteDarkUiColors(Palette palette)
        {
            Palette.ControlShades shades = palette.Shades;
            ThemeColors.GreyBackground = palette.Background;
            ThemeColors.HeaderBackground = palette.Background;
            ThemeColors.LightBackground = palette.Background;
            ThemeColors.DarkBase = palette.Background;
            ThemeColors.ButtonGreyBackground = palette.Surface;
            ThemeColors.DarkBackground = palette.Surface;
            ThemeColors.MediumBackground = palette.Surface;
            ThemeColors.ButtonLightBackground = palette.Surface;
            ThemeColors.ProgressBarLighterBackground = palette.Surface;
            ThemeColors.GreyHighlight = palette.Surface;
            ThemeColors.LightText = palette.Text;
            ThemeColors.MainText = palette.Accent;
            ThemeColors.DisabledText = palette.Disabled;
            ThemeColors.BlueBackground = shades.BlueBackground;
            ThemeColors.DarkBlueBackground = shades.DarkBlueBackground;
            ThemeColors.ProgressBarMediumBackground = shades.SunkenBackground;
            ThemeColors.MenuGreySelection = shades.SunkenBackground;
            ThemeColors.LighterBackground = shades.LighterBackground;
            ThemeColors.HighlightBase = shades.LighterBackground;
            ThemeColors.LightestBackground = shades.LightestBackground;
            ThemeColors.LightBorder = shades.LightBorder;
            ThemeColors.BlueHighlight = shades.LightBorder;
            ThemeColors.DarkBorder = shades.DarkBorder;
            ThemeColors.DarkBlueBorder = shades.DarkBlueBorder;
            ThemeColors.LightBlueBorder = shades.LightBlueBorder;
            ThemeColors.BlueSelection = shades.BlueSelection;
            ThemeColors.GreySelection = shades.GreySelection;
            ThemeColors.DarkGreySelection = shades.DarkGreySelection;
            ThemeColors.ActiveControl = shades.ActiveControl;
        }

        #endregion

        #region Classes

        private sealed class Overrides
        {
            #region Properties

            public ThemeRole? Text
            {
                get;
                set;
            }

            public ThemeRole? Back
            {
                get;
                set;
            }

            public List<Action<Palette>> Styles
            {
                get;
            } = new List<Action<Palette>>();

            #endregion
        }

        #endregion
    }
}
