using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DarkUI.Controls;

namespace DarkUI.Forms
{
	public class DarkDialog : DarkForm
	{
		private MessageBoxButtons _dialogButtons;

		private IContainer components;

		private Panel pnlFooter;

		private FlowLayoutPanel flowInner;

		protected DarkButton btnYes;

		protected DarkButton btnNo;

		protected DarkButton btnOk;

		protected DarkButton btnCancel;

		protected DarkButton btnAbort;

		protected DarkButton btnRetry;

		protected DarkButton btnIgnore;

		private IEnumerable<DarkButton> Buttons => new DarkButton[7] { btnYes, btnNo, btnOk, btnAbort, btnRetry, btnIgnore, btnCancel };

		[Description("Determines the type of the dialog window.")]
		[DefaultValue(MessageBoxButtons.OK)]
		public MessageBoxButtons DialogButtons
		{
			get
			{
				return _dialogButtons;
			}
			set
			{
				if (_dialogButtons != value)
				{
					_dialogButtons = value;
					UpdateButtons();
				}
			}
		}

		[Description("Determines the type of the dialog window.")]
		[DefaultValue(MessageBoxDefaultButton.Button1)]
		public MessageBoxDefaultButton DefaultButton { get; set; }

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public int TotalButtonSize { get; private set; }

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new IButtonControl AcceptButton
		{
			get
			{
				return base.AcceptButton;
			}
			private set
			{
				base.AcceptButton = value;
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new IButtonControl CancelButton
		{
			get
			{
				return base.CancelButton;
			}
			private set
			{
				base.CancelButton = value;
			}
		}

		public DarkDialog()
		{
			InitializeComponent();
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			UpdateButtons();
			int num = 0;
			switch (DefaultButton)
			{
			case MessageBoxDefaultButton.Button1:
				num = 0;
				break;
			case MessageBoxDefaultButton.Button2:
				num = 1;
				break;
			case MessageBoxDefaultButton.Button3:
				num = 2;
				break;
			}
			int num2 = 0;
			foreach (DarkButton button in Buttons)
			{
				if (button.Visible && num2++ == num)
				{
					button.Select();
					break;
				}
			}
		}

		private void UpdateButtons()
		{
			foreach (DarkButton button in Buttons)
			{
				button.Visible = false;
			}
			switch (_dialogButtons)
			{
			case MessageBoxButtons.OK:
				ShowButton(btnOk, isLast: true);
				AcceptButton = btnOk;
				break;
			case MessageBoxButtons.OKCancel:
				ShowButton(btnOk);
				ShowButton(btnCancel, isLast: true);
				AcceptButton = btnOk;
				CancelButton = btnCancel;
				break;
			case MessageBoxButtons.AbortRetryIgnore:
				ShowButton(btnAbort);
				ShowButton(btnRetry);
				ShowButton(btnIgnore, isLast: true);
				AcceptButton = btnAbort;
				CancelButton = btnIgnore;
				break;
			case MessageBoxButtons.RetryCancel:
				ShowButton(btnRetry);
				ShowButton(btnCancel, isLast: true);
				AcceptButton = btnRetry;
				CancelButton = btnCancel;
				break;
			case MessageBoxButtons.YesNo:
				ShowButton(btnYes);
				ShowButton(btnNo, isLast: true);
				AcceptButton = btnYes;
				CancelButton = btnNo;
				break;
			case MessageBoxButtons.YesNoCancel:
				ShowButton(btnYes);
				ShowButton(btnNo);
				ShowButton(btnCancel, isLast: true);
				AcceptButton = btnYes;
				CancelButton = btnCancel;
				break;
			default:
				throw new NotImplementedException(string.Concat("MessageBoxButtons ", _dialogButtons, " unavailable."));
			}
			SetFlowSize();
		}

		private static void ShowButton(Control button, bool isLast = false)
		{
			button.SendToBack();
			if (!isLast)
			{
				button.Margin = new Padding(0, 0, 10, 0);
			}
			button.Visible = true;
		}

		private void SetFlowSize()
		{
			int num = flowInner.Padding.Horizontal;
			foreach (DarkButton button in Buttons)
			{
				if (button.Visible)
				{
					num += button.Width + button.Margin.Right;
				}
			}
			flowInner.Width = num;
			TotalButtonSize = num;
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
			pnlFooter = new System.Windows.Forms.Panel();
			flowInner = new System.Windows.Forms.FlowLayoutPanel();
			btnOk = new DarkUI.Controls.DarkButton();
			btnCancel = new DarkUI.Controls.DarkButton();
			btnYes = new DarkUI.Controls.DarkButton();
			btnNo = new DarkUI.Controls.DarkButton();
			btnAbort = new DarkUI.Controls.DarkButton();
			btnRetry = new DarkUI.Controls.DarkButton();
			btnIgnore = new DarkUI.Controls.DarkButton();
			pnlFooter.SuspendLayout();
			flowInner.SuspendLayout();
			SuspendLayout();
			pnlFooter.Controls.Add(flowInner);
			pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
			pnlFooter.Location = new System.Drawing.Point(0, 357);
			pnlFooter.Name = "pnlFooter";
			pnlFooter.Size = new System.Drawing.Size(767, 45);
			pnlFooter.TabIndex = 1;
			flowInner.Controls.Add(btnOk);
			flowInner.Controls.Add(btnCancel);
			flowInner.Controls.Add(btnYes);
			flowInner.Controls.Add(btnNo);
			flowInner.Controls.Add(btnAbort);
			flowInner.Controls.Add(btnRetry);
			flowInner.Controls.Add(btnIgnore);
			flowInner.Dock = System.Windows.Forms.DockStyle.Right;
			flowInner.Location = new System.Drawing.Point(104, 0);
			flowInner.Name = "flowInner";
			flowInner.Padding = new System.Windows.Forms.Padding(10);
			flowInner.Size = new System.Drawing.Size(663, 45);
			flowInner.TabIndex = 10014;
			btnYes.DialogResult = System.Windows.Forms.DialogResult.Yes;
			btnYes.Location = new System.Drawing.Point(235, 10);
			btnYes.Margin = new System.Windows.Forms.Padding(0);
			btnYes.Name = "btnYes";
			btnYes.Padding = new System.Windows.Forms.Padding(5);
			btnYes.Size = new System.Drawing.Size(75, 26);
			btnYes.TabIndex = 2;
			btnYes.Text = "Yes";
			btnNo.DialogResult = System.Windows.Forms.DialogResult.No;
			btnNo.Location = new System.Drawing.Point(310, 10);
			btnNo.Margin = new System.Windows.Forms.Padding(0);
			btnNo.Name = "btnNo";
			btnNo.Padding = new System.Windows.Forms.Padding(5);
			btnNo.Size = new System.Drawing.Size(75, 26);
			btnNo.TabIndex = 3;
			btnNo.Text = "No";
			btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
			btnOk.Location = new System.Drawing.Point(10, 10);
			btnOk.Margin = new System.Windows.Forms.Padding(0);
			btnOk.Name = "btnOk";
			btnOk.Padding = new System.Windows.Forms.Padding(5);
			btnOk.Size = new System.Drawing.Size(75, 26);
			btnOk.TabIndex = 4;
			btnOk.Text = "OK";
			btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
			btnCancel.Location = new System.Drawing.Point(85, 10);
			btnCancel.Margin = new System.Windows.Forms.Padding(0);
			btnCancel.Name = "btnCancel";
			btnCancel.Padding = new System.Windows.Forms.Padding(5);
			btnCancel.Size = new System.Drawing.Size(75, 26);
			btnCancel.TabIndex = 5;
			btnCancel.Text = "Cancel";
			btnAbort.DialogResult = System.Windows.Forms.DialogResult.Abort;
			btnAbort.Location = new System.Drawing.Point(385, 10);
			btnAbort.Margin = new System.Windows.Forms.Padding(0);
			btnAbort.Name = "btnAbort";
			btnAbort.Padding = new System.Windows.Forms.Padding(5);
			btnAbort.Size = new System.Drawing.Size(75, 26);
			btnAbort.TabIndex = 6;
			btnAbort.Text = "Abort";
			btnRetry.DialogResult = System.Windows.Forms.DialogResult.Retry;
			btnRetry.Location = new System.Drawing.Point(460, 10);
			btnRetry.Margin = new System.Windows.Forms.Padding(0);
			btnRetry.Name = "btnRetry";
			btnRetry.Padding = new System.Windows.Forms.Padding(5);
			btnRetry.Size = new System.Drawing.Size(75, 26);
			btnRetry.TabIndex = 7;
			btnRetry.Text = "Retry";
			btnIgnore.DialogResult = System.Windows.Forms.DialogResult.Ignore;
			btnIgnore.Location = new System.Drawing.Point(535, 10);
			btnIgnore.Margin = new System.Windows.Forms.Padding(0);
			btnIgnore.Name = "btnIgnore";
			btnIgnore.Padding = new System.Windows.Forms.Padding(5);
			btnIgnore.Size = new System.Drawing.Size(75, 26);
			btnIgnore.TabIndex = 8;
			btnIgnore.Text = "Ignore";
			base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(767, 402);
			base.Controls.Add(pnlFooter);
			base.Name = "DarkDialog";
			Text = "DarkDialog";
			pnlFooter.ResumeLayout(false);
			flowInner.ResumeLayout(false);
			ResumeLayout(false);
		}
	}
}
