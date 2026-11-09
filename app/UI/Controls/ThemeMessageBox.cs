using System;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public static class ThemeMessageBox
	{
		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				ClientSize = new System.Drawing.Size(357, 127)
		};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}

		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message, string caption)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				StartPosition = FormStartPosition.CenterScreen,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message, string caption)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}

		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message, string caption, MessageBoxIcon icon)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				Icon = icon,
				StartPosition = FormStartPosition.CenterScreen,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxIcon icon)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				Icon = icon,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}

		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message, string caption, MessageBoxButtons buttons)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				StartPosition = FormStartPosition.CenterScreen,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}

		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				Icon = icon,
				StartPosition = FormStartPosition.CenterScreen,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				Icon = icon,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}

		[Obsolete("It is recommended to specify the \"owner\" of the message box. This way the message box can be opened on top of the currently active window.")]
		public static DialogResult Show(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				Icon = icon,
				DefaultButton = defaultButton,
				StartPosition = FormStartPosition.CenterScreen,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog();
		}

		public static DialogResult Show(IWin32Window owner, string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
		{
			using ThemeDialogMessageBox darkDialogMessageBox = new ThemeDialogMessageBox
			{
				Message = message,
				Text = caption,
				DialogButtons = buttons,
				Icon = icon,
				DefaultButton = defaultButton,
				ClientSize = new System.Drawing.Size(357, 127)
			};
			return darkDialogMessageBox.ShowDialog(owner);
		}
	}
}
