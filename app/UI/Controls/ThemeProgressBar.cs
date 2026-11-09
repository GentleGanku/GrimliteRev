using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeProgressBar : ProgressBar
	{
		private static readonly StringFormat _textAlignment = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center
		};

		private ThemeProgressBarMode _textMode;

		private bool _lockGoingBack = true;

		private int _lastValue;

		[Category("Appearance")]
		[DefaultValue(ThemeProgressBarMode.NoText)]
		public ThemeProgressBarMode TextMode
		{
			get
			{
				return _textMode;
			}
			set
			{
				if (value != _textMode)
				{
					_textMode = value;
					Invalidate();
				}
			}
		}

		[Category("Appearance")]
		[DefaultValue(true)]
		public bool LockGoingBack
		{
			get
			{
				return _lockGoingBack;
			}
			set
			{
				if (value != _lockGoingBack)
				{
					_lockGoingBack = value;
					Invalidate();
				}
			}
		}

		[Category("Appearance")]
		[Browsable(true)]
		public new Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams obj = base.CreateParams;
				obj.ExStyle |= 33554432;
				return obj;
			}
		}

		public ThemeProgressBar()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		}

		protected override void WndProc(ref Message m)
		{
			base.WndProc(ref m);
			if (base.IsDisposed || base.Disposing || m.Msg != 15)
			{
				return;
			}
			if (_lockGoingBack)
			{
				if (_lastValue < base.Value)
				{
					_lastValue = base.Value;
				}
				else if (_lastValue > base.Value && _lastValue < base.Maximum)
				{
					base.Value = _lastValue;
				}
			}
			float num = (float)(base.Value - base.Minimum) / (float)(base.Maximum - base.Minimum);
			using Graphics graphics = CreateGraphics();
			Rectangle rectangle = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
			graphics.Clear(ThemeColors.ProgressBarMediumBackground);
			using (SolidBrush brush = new SolidBrush(ThemeColors.ProgressBarLighterBackground))
			{
				graphics.FillRectangle(brush, new Rectangle(rectangle.Left + 2, rectangle.Top + 2, (int)((float)(rectangle.Width - 4) * num), rectangle.Height - 4));
			}
			using (Pen pen = new Pen(ThemeColors.GreySelection))
			{
				graphics.DrawRectangle(pen, new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width - 1, rectangle.Height - 1));
			}
			if (_textMode == ThemeProgressBarMode.NoText)
			{
				return;
			}
			using SolidBrush brush2 = new SolidBrush(ThemeColors.LightText);
			switch (_textMode)
			{
			case ThemeProgressBarMode.Percentage:
				graphics.DrawString(float.IsNaN(num) ? "N/A" : (Math.Round(num * 100f) + "%"), Font, brush2, base.ClientRectangle, _textAlignment);
				break;
			case ThemeProgressBarMode.XOfN:
				graphics.DrawString(((base.Minimum == 0) ? (base.Value + 1) : base.Value) + " / " + ((base.Minimum == 0) ? (base.Maximum + 1) : base.Maximum), Font, brush2, base.ClientRectangle, _textAlignment);
				break;
			default:
				throw new NotImplementedException("Text mode: " + _textMode);
			}
		}
	}
}
