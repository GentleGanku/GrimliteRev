using System;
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
        /// A message box that answers itself with <paramref name="timeoutResult"/> after <paramref name="seconds"/>.
        /// The seconds left count down in its title, as "Caption (10)". The countdown runs from a clock started when the
        /// box appears, checked five times a second, so a busy UI thread (the game drawing) can delay a redraw but never
        /// stretch or skip a second.
        /// </summary>
        public static DialogResult ShowTimed(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, int seconds, DialogResult timeoutResult)
        {
            using (Form owner = NewOwner())
            using (ThemeDialogMessageBox box = new ThemeDialogMessageBox
            {
                Message = message,
                Text = $"{caption} ({seconds})",
                DialogButtons = buttons,
                Icon = icon,
                ClientSize = new System.Drawing.Size(357, 127)
            })
            using (Timer countdown = new Timer { Interval = 200 })
            {
                System.Diagnostics.Stopwatch clock = new System.Diagnostics.Stopwatch();
                int shown = seconds;
                countdown.Tick += (sender, e) =>
                {
                    double remaining = seconds - clock.Elapsed.TotalSeconds;
                    if (remaining <= 0)
                    {
                        countdown.Stop();
                        box.DialogResult = timeoutResult;
                        return;
                    }
                    int left = (int)Math.Ceiling(remaining);
                    if (left != shown)
                    {
                        shown = left;
                        box.Text = $"{caption} ({left})";
                    }
                };
                box.Shown += (sender, e) =>
                {
                    clock.Start();
                    countdown.Start();
                };
                return box.ShowDialog(owner);
            }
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
