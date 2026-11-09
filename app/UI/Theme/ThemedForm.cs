using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// Base of Grimlite Rev's windows. It sets the app icon, applies the current palette when it loads and whenever
    /// <see cref="Theme.Changed"/> fires, and centres the window on the main window the first time it opens. It leaves
    /// the window's font and owner alone. Nothing runs inside the WinForms designer.
    /// </summary>
    public class ThemedForm : ThemeBaseForm
    {
        #region Constructors

        public ThemedForm()
        {
            if (IsDesignTime)
            {
                return;
            }
            Icon = global::Properties.Resources.GrimoireIcon;
            Theme.Changed += OnThemeChanged;
            Disposed += (sender, e) => Theme.Changed -= OnThemeChanged;
        }

        #endregion

        #region Properties

        protected static bool IsDesignTime
        {
            get
            {
                return LicenseManager.UsageMode == LicenseUsageMode.Designtime;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Centres <paramref name="window"/> on the main window, kept inside that screen's working area. While the main
        /// window is hidden or minimized the window stays where Windows put it.
        /// </summary>
        public static void CenterOnMainWindow(Form window)
        {
            Form main = Root.Instance;
            if (main == null || main == window || !main.Visible || main.WindowState == FormWindowState.Minimized)
            {
                return;
            }
            Rectangle area = Screen.FromRectangle(main.Bounds).WorkingArea;
            int x = main.Left + (main.Width - window.Width) / 2;
            int y = main.Top + (main.Height - window.Height) / 2;
            window.StartPosition = FormStartPosition.Manual;
            window.Location = new Point(Math.Max(area.Left, Math.Min(x, area.Right - window.Width)), Math.Max(area.Top, Math.Min(y, area.Bottom - window.Height)));
        }

        /// <summary>
        /// Load fires once per window, so a window the user has moved stays there when it's hidden and shown again.
        /// </summary>
        protected override void OnLoad(EventArgs e)
        {
            if (!IsDesignTime)
            {
                Theme.Apply(this);
            }
            base.OnLoad(e);
            if (!IsDesignTime)
            {
                CenterOnMainWindow(this);
            }
        }

        private void OnThemeChanged(object sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                Theme.Apply(this);
            }
        }

        #endregion
    }
}
