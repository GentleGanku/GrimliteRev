using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkGroupBox : GroupBox
	{
		private Color _borderColor = Colors.LightBorder;

		[Category("Appearance")]
		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Color BorderColor
		{
			get
			{
				return _borderColor;
			}
			set
			{
				_borderColor = value;
				Invalidate();
			}
		}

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

		public DarkGroupBox()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, value: true);
			base.Paint += DarkGroupBox_Paint;
			ForeColor = Colors.LightText;
			BackColor = Colors.GreyBackground;
			base.ResizeRedraw = true;
			DoubleBuffered = true;
		}

		private void DarkGroupBox_Paint(object sender, PaintEventArgs e)
		{
			if (base.Parent != null)
			{
				e.Graphics.Clear(base.Parent.BackColor);
			}
			Size size = TextRenderer.MeasureText(Text, Font);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Y = clientRectangle.Y + size.Height / 2 + 1;
			clientRectangle.Height = clientRectangle.Height - size.Height / 2 - 1;
			e.Graphics.FillRectangle(new SolidBrush(BackColor), clientRectangle);
			ControlPaint.DrawBorder(e.Graphics, clientRectangle, _borderColor, ButtonBorderStyle.Solid);
			Rectangle clientRectangle2 = base.ClientRectangle;
			clientRectangle2.X += 6;
			clientRectangle2.Y += clientRectangle.Top;
			clientRectangle2.Width = size.Width + 2;
			clientRectangle2.Height = size.Height - clientRectangle.Top;
			e.Graphics.FillRectangle(new SolidBrush(BackColor), clientRectangle2);
			clientRectangle2 = base.ClientRectangle;
			clientRectangle2.X += 8;
			clientRectangle2.Width = size.Width + 6;
			clientRectangle2.Height = size.Height + 1;
			e.Graphics.DrawString(Text, Font, new SolidBrush(ForeColor), clientRectangle2);
		}
	}
}
