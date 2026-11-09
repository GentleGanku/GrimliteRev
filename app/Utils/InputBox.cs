using System.Windows.Forms;
using System.Drawing;
using Grimoire.UI;

namespace Grimoire.Utils
{
    public class InputBox
    {
        #region Fields

        private static int extraHeight = 20;
        private static int labelHeight = 20;

        #endregion

        #region Methods

        public static DialogResult InputDialog(ref string input, string prompt, string title = "Title", int width = 250, int height = 85, int eHeight = 20, int lHeight = 20)
        {
            extraHeight = eHeight;
            labelHeight = lHeight;
            return ShowInputDialogBox(ref input, prompt, title, width, height);
        }

        public static DialogResult ShowInputDialogBox(ref string input, string prompt, string title = "Title", int width = 250, int height = 85)
        {
            Size size = new Size(width, height);
            ThemeBaseForm inputBox = new ThemeBaseForm();

            inputBox.MaximizeBox = false;
            inputBox.MinimizeBox = false;
            inputBox.StartPosition = FormStartPosition.CenterScreen;
            inputBox.Load += (sender, e) => ThemedForm.CenterOnMainWindow(inputBox);
            inputBox.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputBox.ClientSize = size;
            inputBox.Text = title;

            RichTextBox label = new RichTextBox();
            label.Text = prompt;
            label.Location = new Point(Theme.Metrics.DialogMargin, Theme.Metrics.DialogMargin);
            label.Multiline = true;
            label.BorderStyle = BorderStyle.None;
            label.Size = new Size(size.Width - 2 * Theme.Metrics.DialogMargin, labelHeight);
            label.ReadOnly = true;
            label.ForeColor = Theme.Current.TextStrong;
            label.BackColor = Theme.Current.Background;
            label.TabIndex = 2;
            inputBox.Controls.Add(label);

            ThemeTextBox textBox = new ThemeTextBox();
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Size = new Size(size.Width - 2 * Theme.Metrics.DialogMargin, Theme.Metrics.ControlHeight);
            textBox.Location = new Point(Theme.Metrics.DialogMargin, label.Location.Y + extraHeight);
            textBox.Text = "";
            textBox.TabIndex = 1;
            inputBox.Controls.Add(textBox);

            ThemeButton okButton = new ThemeButton();
            okButton.DialogResult = DialogResult.OK;
            okButton.BackColor = Theme.Current.Surface;
            okButton.Name = "okButton";
            okButton.Size = new Size(Theme.Metrics.DialogButtonWidth, Theme.Metrics.ControlHeight);
            okButton.Text = "OK";
            okButton.Location = new Point(size.Width - 2 * Theme.Metrics.DialogButtonSlot, size.Height - Theme.Metrics.DialogButtonBottom);
            inputBox.Controls.Add(okButton);

            ThemeButton cancelButton = new ThemeButton();
            cancelButton.BackColor = Theme.Current.Surface;
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(Theme.Metrics.DialogButtonWidth, Theme.Metrics.ControlHeight);
            cancelButton.Text = "Cancel";
            cancelButton.Location = new Point(size.Width - Theme.Metrics.DialogButtonSlot, size.Height - Theme.Metrics.DialogButtonBottom);
            inputBox.Controls.Add(cancelButton);

            inputBox.AcceptButton = okButton;
            inputBox.CancelButton = cancelButton;

            DialogResult result = inputBox.ShowDialog();
            input = textBox.Text;

            return result;
        }

        #endregion
    }
}