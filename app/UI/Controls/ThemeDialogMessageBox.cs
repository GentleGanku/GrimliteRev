using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	internal class ThemeDialogMessageBox : ThemeDialog
	{
		private const int MaximumWidth = 357;

		private IContainer components;

		private PictureBox picIcon;

		private ThemeLabel lblText;

		internal string Message { get; set; }

		internal new MessageBoxIcon Icon
		{
			set
			{
				switch (value)
				{
				case MessageBoxIcon.None:
					picIcon.Visible = false;
					lblText.Left = 10;
					break;
				case MessageBoxIcon.Question:
					picIcon.Image = MessageBoxIcons.question.SetOpacity(ThemeColors.Brightness);
					break;
				case MessageBoxIcon.Asterisk:
					picIcon.Image = MessageBoxIcons.info.SetOpacity(ThemeColors.Brightness);
					break;
				case MessageBoxIcon.Exclamation:
					picIcon.Image = MessageBoxIcons.warning.SetOpacity(ThemeColors.Brightness);
					break;
				case MessageBoxIcon.Hand:
					picIcon.Image = MessageBoxIcons.error.SetOpacity(ThemeColors.Brightness);
					break;
				default:
					throw new NotImplementedException(string.Concat("MessageBoxIcon ", value, " unavailable."));
				}
			}
		}

		internal ThemeDialogMessageBox()
		{
			InitializeComponent();
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			CalculateSize();
			if (Owner != null)
			{
				Location = new System.Drawing.Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
			}
		}

		private void CalculateSize()
		{
			int val = 260;
			int num = 124;
			base.Size = new Size(val, num);
			lblText.Text = string.Empty;
			lblText.AutoSize = true;
			lblText.Text = Message;
			int num2 = Math.Max(val, base.TotalButtonSize + 15);
			int num3 = lblText.Right + 25;
			if (num3 < 358)
			{
				val = num3;
				lblText.Top = picIcon.Top + picIcon.Height / 2 - lblText.Height / 2;
			}
			else
			{
				val = 358;
				int num4 = base.Height - picIcon.Height;
				lblText.AutoUpdateHeight = true;
				lblText.Width = val - lblText.Left - 25;
				num = num4 + lblText.Height;
			}
			if (val < num2)
			{
				val = num2;
			}
			base.Size = new Size(val, num);
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			picIcon = new System.Windows.Forms.PictureBox();
			lblText = new ThemeLabel();
			((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
			SuspendLayout();
			picIcon.Location = new System.Drawing.Point(10, 10);
			picIcon.Name = "picIcon";
			picIcon.Size = new System.Drawing.Size(32, 32);
			picIcon.TabIndex = 3;
			picIcon.TabStop = false;
			lblText.ForeColor = ThemeColors.LightMode ? Color.FromArgb(0, 0, 0) : System.Drawing.Color.FromArgb(220, 220, 220);
			lblText.Location = new System.Drawing.Point(50, 9);
			lblText.Name = "lblText";
			lblText.Size = new System.Drawing.Size(185, 15);
			lblText.TabIndex = 4;
			lblText.Text = "Something something something";
			base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(452, 130);
			base.Controls.Add(lblText);
			base.Controls.Add(picIcon);
			Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ThemeMessageBox";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
			Text = "Message box";
			base.Controls.SetChildIndex(picIcon, 0);
			base.Controls.SetChildIndex(lblText, 0);
			((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
			ResumeLayout(false);
		}
	}
}
