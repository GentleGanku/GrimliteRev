using DarkUI.Forms;
using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// The one way to show a message box. Each box is owned by a hidden top-most window centred on the screen, so it
    /// appears above the game and other windows wherever it was asked for.
    /// </summary>
    public static class Dialogs
    {
        #region Methods

        public static DialogResult Show(string message)
        {
            return DarkMessageBox.Show(NewOwner(), message);
        }

        public static DialogResult Show(string message, string caption, MessageBoxIcon icon)
        {
            return DarkMessageBox.Show(NewOwner(), message, caption, icon);
        }

        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            return DarkMessageBox.Show(NewOwner(), message, caption, buttons, icon);
        }

        /// <summary>
        /// A plain Windows message box, for the few places that have always used one.
        /// </summary>
        public static DialogResult ShowSystem(string message)
        {
            return MessageBox.Show(message);
        }

        private static Form NewOwner()
        {
            return new Form { TopMost = true, StartPosition = FormStartPosition.CenterScreen };
        }

        #endregion
    }
}
