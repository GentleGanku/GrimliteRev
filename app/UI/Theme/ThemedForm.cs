using DarkUI.Forms;
using System;
using System.ComponentModel;

namespace Grimoire.UI
{
    /// <summary>
    /// Base of Grimlite Rev's windows. It sets the app icon and applies the current palette when it loads and whenever
    /// <see cref="Theme.Changed"/> fires, so a window never sets its own colours. It leaves the window's font, position,
    /// owner and TopMost alone. Nothing runs inside the WinForms designer.
    /// </summary>
    public class ThemedForm : DarkForm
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

        protected override void OnLoad(EventArgs e)
        {
            if (!IsDesignTime)
            {
                Theme.Apply(this);
            }
            base.OnLoad(e);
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
