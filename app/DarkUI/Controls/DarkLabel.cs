using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DarkUI.Config;
using DarkUI.Extensions;

namespace DarkUI.Controls
{
	public class DarkLabel : Label
	{
		private BorderStyle _borderStyle;

		private bool _autoUpdateHeight;

		private bool _isGrowing;

		private Color? _backColor;

		private Color? _foreColor;

		[Category("Layout")]
		[Description("Enables automatic height sizing based on the contents of the label.")]
		[DefaultValue(false)]
		public bool AutoUpdateHeight
		{
			get
			{
				return _autoUpdateHeight;
			}
			set
			{
				_autoUpdateHeight = value;
				if (_autoUpdateHeight)
				{
					AutoSize = false;
					ResizeLabel();
				}
			}
		}

		public new BorderStyle BorderStyle
		{
			get
			{
				return _borderStyle;
			}
			set
			{
				_borderStyle = value;
				Invalidate();
			}
		}

		public new bool AutoSize
		{
			get
			{
				return base.AutoSize;
			}
			set
			{
				base.AutoSize = value;
				if (AutoSize)
				{
					AutoUpdateHeight = false;
				}
			}
		}

		public new Color BackColor
		{
			get
			{
				if (!_backColor.HasValue)
				{
					return base.BackColor;
				}
				return _backColor.Value;
			}
			set
			{
				base.BackColor = value.Multiply(Colors.FontBrightness);
				_backColor = value;
			}
		}

		public new Color ForeColor
		{
			get
			{
				if (!_foreColor.HasValue)
				{
					return base.ForeColor;
				}
				return _foreColor.Value;
			}
			set
			{
				base.ForeColor = value.Multiply(Colors.FontBrightness);
				_foreColor = value;
			}
		}

		public DarkLabel()
		{
			ForeColor = Colors.LightText;
			base.BorderStyle = BorderStyle.None;
		}

		private void ResizeLabel()
		{
			if (_autoUpdateHeight && !_isGrowing)
			{
				try
				{
					_isGrowing = true;
					base.Height = TextRenderer.MeasureText(proposedSize: new Size(base.Width, int.MaxValue), text: Text, font: Font, flags: TextFormatFlags.WordBreak).Height + base.Padding.Vertical;
				}
				finally
				{
					_isGrowing = false;
				}
			}
		}

		protected override void OnTextChanged(EventArgs e)
		{
			base.OnTextChanged(e);
			ResizeLabel();
		}

		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			ResizeLabel();
		}

		protected override void OnSizeChanged(EventArgs e)
		{
			base.OnSizeChanged(e);
			ResizeLabel();
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (BorderStyle != 0)
			{
				Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width - 1, base.ClientSize.Height - 1);
				using Pen pen = new Pen(Colors.GreySelection);
				e.Graphics.DrawRectangle(pen, rect);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			if (base.Enabled)
			{
				base.OnPaint(e);
				return;
			}
			using SolidBrush brush = new SolidBrush(Colors.DisabledText);
			e.Graphics.DrawString(Text, Font, brush, base.ClientRectangle);
		}
	}
}
