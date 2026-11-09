using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkTextBox : TextBox
	{
		private const uint RDW_INVALIDATE = 1u;

		private const uint RDW_IUPDATENOW = 256u;

		private const uint RDW_FRAME = 1024u;

		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Padding Padding
		{
			get
			{
				return base.Padding;
			}
			set
			{
				base.Padding = value;
			}
		}

		[DefaultValue(BorderStyle.FixedSingle)]
		public new BorderStyle BorderStyle
		{
			get
			{
				return base.BorderStyle;
			}
			set
			{
				base.BorderStyle = value;
			}
		}

		[DllImport("user32.dll")]
		private static extern IntPtr GetWindowDC(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

		[DllImport("user32.dll")]
		private static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprc, IntPtr hrgn, uint flags);

		public DarkTextBox()
		{
			BackColor = Colors.LightBackground;
			ForeColor = Colors.LightText;
			Padding = new Padding(2, 2, 2, 2);
			BorderStyle = BorderStyle.FixedSingle;
		}

		protected override void WndProc(ref Message m)
		{
			base.WndProc(ref m);
			if (base.IsDisposed || base.Disposing || m.Msg != 15 || BorderStyle != BorderStyle.FixedSingle)
			{
				return;
			}
			using Graphics graphics = Graphics.FromHdcInternal(GetWindowDC(base.Handle));
			Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width - 1, base.ClientSize.Height - 1);
			using Pen pen = new Pen(Colors.GreySelection);
			graphics.DrawRectangle(pen, rect);
		}
	}
}
