using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Security;
using System.Windows.Forms;
using DarkUI.Config;
using DarkUI.Extensions;
using DarkUI.Icons;

namespace DarkUI.Controls
{
	public class DarkNumericUpDown : NumericUpDown
	{
		private bool _mouseDown;

		private Point? _mousePos;

		[Category("Data")]
		[Description("Determines increment value used with shift modifier.")]
		public decimal IncrementAlternate { get; set; } = 1.0m;


		[Category("Behavior")]
		[Description("Jumps to minimum value if maximum is reached.")]
		public bool LoopValues { get; set; }

		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color BackColor
		{
			get
			{
				return Colors.LightBackground;
			}
			set
			{
				base.BackColor = Colors.LightBackground;
			}
		}

		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Color ForeColor
		{
			get
			{
				return Colors.LightText;
			}
			set
			{
				base.ForeColor = Colors.LightText;
			}
		}

		public DarkNumericUpDown()
		{
			BackColor = Colors.LightBackground;
			ForeColor = Colors.LightText;
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			base.Controls[0].Paint += SubControlPaint_Paint;
			try
			{
				Type type = base.Controls[0].GetType();
				BindingFlags bindingAttr = BindingFlags.Instance | BindingFlags.NonPublic;
				MethodInfo method = type.GetMethod("SetStyle", bindingAttr);
				if (method != null)
				{
					object[] parameters = new object[2]
					{
						ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer,
						true
					};
					method.Invoke(base.Controls[0], parameters);
				}
			}
			catch (SecurityException)
			{
			}
		}

		private void SubControlPaint_Paint(object sender, PaintEventArgs e)
		{
			Rectangle rectangle = new Rectangle(0, 0, base.Controls[0].Width + 1, base.Controls[0].Height);
			Bitmap numericUpDown_arrow = NumericUpDownIcons.numericUpDown_arrow;
			numericUpDown_arrow.RotateFlip(RotateFlipType.Rotate180FlipX);
			RenderArrow(numericUpDown_arrow, new Rectangle(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height / 2), e);
			RenderArrow(NumericUpDownIcons.numericUpDown_arrow, new Rectangle(rectangle.X, rectangle.Y + rectangle.Height / 2, rectangle.Width, rectangle.Height - rectangle.Height / 2), e);
		}

		private void RenderArrow(Image image, Rectangle area, PaintEventArgs e)
		{
			using (Brush brush = new SolidBrush((!base.Enabled) ? Colors.DarkGreySelection : ((!_mousePos.HasValue || !area.Contains(_mousePos.Value)) ? Colors.LightBackground : (_mouseDown ? Colors.LightestBackground : Colors.LighterBackground))))
			{
				e.Graphics.FillRectangle(brush, area);
			}
			e.Graphics.DrawImage(image.SetOpacity(Colors.Brightness), new Point(area.X + (area.Width - image.Width) / 2, area.Y + (area.Height - image.Height) / 2));
			ControlPaint.DrawBorder(e.Graphics, area, Colors.GreySelection, ButtonBorderStyle.Solid);
		}

		protected override void OnMouseDown(MouseEventArgs mevent)
		{
			base.OnMouseDown(mevent);
			_mouseDown = true;
			base.Controls[0].Invalidate();
		}

		protected override void OnMouseUp(MouseEventArgs mevent)
		{
			base.OnMouseUp(mevent);
			_mouseDown = false;
			base.Controls[0].Invalidate();
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			_mousePos = new Point(e.Location.X - (base.Width - base.Controls[0].Width), e.Location.Y);
			base.Controls[0].Invalidate();
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			_mousePos = null;
			_mouseDown = false;
			base.Controls[0].Invalidate();
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			ControlPaint.DrawBorder(e.Graphics, base.ClientRectangle, Colors.GreySelection, ButtonBorderStyle.Solid);
		}

		protected override void OnMouseWheel(MouseEventArgs e)
		{
			decimal value = base.Value;
			if (e.Delta > 0)
			{
				value += ((Control.ModifierKeys == Keys.Shift) ? IncrementAlternate : base.Increment);
			}
			else
			{
				value -= ((Control.ModifierKeys == Keys.Shift) ? IncrementAlternate : base.Increment);
			}
			if (LoopValues)
			{
				base.Value = ((value > base.Maximum) ? (base.Minimum + value % base.Maximum) : ((value < base.Minimum) ? (base.Maximum + value % base.Maximum) : value));
			}
			else
			{
				base.Value = Math.Min(base.Maximum, Math.Max(base.Minimum, value));
			}
			HandledMouseEventArgs handledMouseEventArgs = e as HandledMouseEventArgs;
			if (handledMouseEventArgs != null)
			{
				handledMouseEventArgs.Handled = true;
			}
		}

		public override void UpButton()
		{
			decimal value = base.Value;
			value += ((Control.ModifierKeys == Keys.Shift) ? IncrementAlternate : base.Increment);
			if (LoopValues)
			{
				base.Value = ((value > base.Maximum) ? (base.Minimum + value % base.Maximum) : ((value < base.Minimum) ? (base.Maximum + value % base.Maximum) : value));
			}
			else
			{
				base.Value = Math.Min(base.Maximum, value);
			}
		}

		public override void DownButton()
		{
			decimal value = base.Value;
			value -= ((Control.ModifierKeys == Keys.Shift) ? IncrementAlternate : base.Increment);
			if (LoopValues)
			{
				base.Value = ((value > base.Maximum) ? (base.Minimum + value % base.Maximum) : ((value < base.Minimum) ? (base.Maximum + value % base.Maximum) : value));
			}
			else
			{
				base.Value = Math.Max(base.Minimum, value);
			}
		}
	}
}
