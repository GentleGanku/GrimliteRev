using Grimoire.UI;
using System.ComponentModel;
using System.Windows.Forms;

// Plugins that were compiled before these controls became part of Grimlite Rev still ask for them by these names.
namespace DarkUI.Controls
{
    public class DarkButton : ThemeButton { }
    public class DarkCheckBox : ThemeCheckBox { }
    public class DarkComboBox : ThemeComboBox { }
    public class DarkComboBox2 : ThemeComboBox2 { }
    public class DarkContextMenu : ThemeContextMenu { }
    public class DarkGroupBox : ThemeGroupBox { }
    public class DarkLabel : ThemeLabel { }
    public class DarkMenuStrip : ThemeMenuStrip { }
    public class DarkNumericUpDown : ThemeNumericUpDown { }
    public class DarkPanel : ThemePanel { }
    public class DarkProgressBar : ThemeProgressBar { }
    public class DarkRadioButton : ThemeRadioButton { }
    public class DarkTextBox : ThemeTextBox { }

    public class DarkListBox : ThemeListBox
    {
        public DarkListBox() { }
        public DarkListBox(IContainer container) : base(container) { }
    }
}

namespace DarkUI.Forms
{
    public class DarkForm : ThemeBaseForm { }
    public class DarkDialog : ThemeDialog { }

    public static class DarkMessageBox
    {
        public static DialogResult Show(string message) => ThemeMessageBox.Show(message);
        public static DialogResult Show(IWin32Window owner, string message) => ThemeMessageBox.Show(owner, message);
        public static DialogResult Show(string message, string caption) => ThemeMessageBox.Show(message, caption);
        public static DialogResult Show(IWin32Window owner, string message, string caption) => ThemeMessageBox.Show(owner, message, caption);
        public static DialogResult Show(string message, string caption, MessageBoxIcon icon) => ThemeMessageBox.Show(message, caption, icon);
        public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxIcon icon) => ThemeMessageBox.Show(owner, message, caption, icon);
        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons) => ThemeMessageBox.Show(message, caption, buttons);
        public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons) => ThemeMessageBox.Show(owner, message, caption, buttons);
        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => ThemeMessageBox.Show(message, caption, buttons, icon);
        public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon) => ThemeMessageBox.Show(owner, message, caption, buttons, icon);
        public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) => ThemeMessageBox.Show(message, caption, buttons, icon, defaultButton);
        public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton) => ThemeMessageBox.Show(owner, message, caption, buttons, icon, defaultButton);
    }
}
