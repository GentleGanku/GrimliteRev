using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// The one way to show a message box. Each box opens centred on the main window.
    /// </summary>
    public static class Dialogs
    {
        #region Methods

        public static DialogResult Show(string message)
        {
            return ThemeMessageBox.Show(NewOwner(), message);
        }

        public static DialogResult Show(string message, string caption, MessageBoxIcon icon)
        {
            return ThemeMessageBox.Show(NewOwner(), message, caption, icon);
        }

        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return ThemeMessageBox.Show(NewOwner(), message, caption, buttons, icon);
        }

        /// <summary>
        /// A plain Windows message box, for the few places that have always used one.
        /// </summary>
        public static DialogResult ShowSystem(string message)
        {
            return MessageBox.Show(message);
        }

        /// <summary>
        /// A hidden owner covering the main window, so the box centres on the app. It's created on the calling thread
        /// because bot and network threads show message boxes too.
        /// </summary>
        private static Form NewOwner()
        {
            Form main = Root.Instance;
            bool onApp = main != null && main.Visible && main.WindowState != FormWindowState.Minimized;
            return new Form
            {
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Bounds = onApp ? main.Bounds : Screen.PrimaryScreen.WorkingArea
            };
        }

        #endregion
    }
}
