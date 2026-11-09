using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	[ToolboxBitmap(typeof(Button))]
	[DefaultEvent("Click")]
	public class ThemeButton : Button
	{
		private bool _useGenericBackColor = true;

		private ThemeButtonStyle _style;

		private ThemeControlState _buttonState;

		private bool _isDefault;

		private bool _spacePressed;

		private const int _padding = 5;

		private int _imagePadding = 5;

		private bool _checked;

		public EventHandler CheckedChanged;

		public bool Checked
		{
			get
			{
				return _checked;
			}
			set
			{
				if (value != _checked)
				{
					_checked = value;
					CheckedChanged?.Invoke(this, new EventArgs());
					Invalidate();
				}
			}
		}

		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
				Invalidate();
			}
		}

		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				Invalidate();
			}
		}

		[Localizable(true)]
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

		[Category("Appearance")]
		[Description("Determines if button can be selectable or not.")]
		[DefaultValue(true)]
		public bool Selectable
		{
			get
			{
				return GetStyle(ControlStyles.Selectable);
			}
			set
			{
				SetStyle(ControlStyles.Selectable, value);
			}
		}

		[Category("Appearance")]
		[Description("Determines if system BackColor should be used or not.")]
		[DefaultValue(true)]
		public bool BackColorUseGeneric
		{
			get
			{
				return _useGenericBackColor;
			}
			set
			{
				_useGenericBackColor = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[Description("Determines the style of the button.")]
		[DefaultValue(ThemeButtonStyle.Normal)]
		public ThemeButtonStyle ButtonStyle
		{
			get
			{
				return _style;
			}
			set
			{
				_style = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[Description("Determines the amount of padding between the image and text.")]
		[DefaultValue(5)]
		public int ImagePadding
		{
			get
			{
				return _imagePadding;
			}
			set
			{
				_imagePadding = value;
				Invalidate();
			}
		}

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool AutoEllipsis => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ThemeControlState ButtonState => _buttonState;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment ImageAlign => base.ImageAlign;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool FlatAppearance => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new FlatStyle FlatStyle => base.FlatStyle;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment TextAlign => base.TextAlign;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseCompatibleTextRendering => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseVisualStyleBackColor => false;

		[Category("Appearance")]
		[DefaultValue(false)]
		public bool UseForeColor { get; set; }

		public ThemeButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, value: true);
			base.UseVisualStyleBackColor = false;
			base.UseCompatibleTextRendering = false;
			SetButtonState(ThemeControlState.Normal);
			Padding = new Padding(5);
		}

		private void SetButtonState(ThemeControlState buttonState)
		{
			if (_buttonState != buttonState)
			{
				_buttonState = buttonState;
				Invalidate();
			}
		}

		protected override void OnCreateControl()
		{
			base.OnCreateControl();
			Form form = FindForm();
			if (form != null && form.AcceptButton == this)
			{
				_isDefault = true;
			}
		}

		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (_spacePressed)
			{
				return;
			}
			if (e.Button == MouseButtons.Left)
			{
				if (base.ClientRectangle.Contains(e.Location))
				{
					SetButtonState(ThemeControlState.Pressed);
				}
				else
				{
					SetButtonState(ThemeControlState.Hover);
				}
			}
			else
			{
				SetButtonState(ThemeControlState.Hover);
			}
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (base.ClientRectangle.Contains(e.Location))
			{
				SetButtonState(ThemeControlState.Pressed);
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (!_spacePressed)
			{
				SetButtonState(ThemeControlState.Normal);
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (!_spacePressed)
			{
				SetButtonState(ThemeControlState.Normal);
			}
		}

		protected override void OnMouseCaptureChanged(EventArgs e)
		{
			base.OnMouseCaptureChanged(e);
			if (!_spacePressed)
			{
				Point position = Cursor.Position;
				if (!base.ClientRectangle.Contains(position))
				{
					SetButtonState(ThemeControlState.Normal);
				}
			}
		}

		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			Invalidate();
		}

		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			_spacePressed = false;
			Point position = Cursor.Position;
			if (!base.ClientRectangle.Contains(position))
			{
				SetButtonState(ThemeControlState.Normal);
			}
			else
			{
				SetButtonState(ThemeControlState.Hover);
			}
		}

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.Space)
			{
				_spacePressed = true;
				SetButtonState(ThemeControlState.Pressed);
			}
		}

		protected override void OnKeyUp(KeyEventArgs e)
		{
			base.OnKeyUp(e);
			if (e.KeyCode == Keys.Space)
			{
				_spacePressed = false;
				Point position = Cursor.Position;
				if (!base.ClientRectangle.Contains(position))
				{
					SetButtonState(ThemeControlState.Normal);
				}
				else
				{
					SetButtonState(ThemeControlState.Hover);
				}
			}
		}

		public override void NotifyDefault(bool value)
		{
			base.NotifyDefault(value);
			if (base.DesignMode)
			{
				_isDefault = value;
				Invalidate();
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
			Color color = (UseForeColor ? ForeColor : ThemeColors.LightText);
			Color color2 = ThemeColors.GreySelection;
			Color color3 = ((!_useGenericBackColor) ? BackColor.Multiply(ThemeColors.Brightness) : (_isDefault ? ThemeColors.DarkBlueBackground : ThemeColors.LightBackground));
			Color color4 = ((!_useGenericBackColor) ? ControlPaint.Light(BackColor.Multiply(ThemeColors.Brightness)) : (_isDefault ? ThemeColors.BlueBackground : ThemeColors.LighterBackground));
			if (Enabled)
			{
				if (Checked)
				{
					color3 = ThemeColors.HighlightFill;
					switch (ButtonState)
					{
					case ThemeControlState.Hover:
						color2 = ThemeColors.GreyHighlight;
						break;
					case ThemeControlState.Normal:
						color2 = ThemeColors.HighlightBase;
						break;
					}
				}
				else
				{
					switch (ButtonStyle)
					{
					case ThemeButtonStyle.Normal:
						if (Focused && base.TabStop)
						{
							color2 = ThemeColors.BlueHighlight;
						}
						switch (ButtonState)
						{
						case ThemeControlState.Hover:
							color3 = color4;
							break;
						case ThemeControlState.Pressed:
							color3 = ThemeColors.DarkBackground;
							break;
						}
						break;
					case ThemeButtonStyle.Flat:
						switch (ButtonState)
						{
						case ThemeControlState.Normal:
							color3 = ThemeColors.ButtonGreyBackground;
							break;
						case ThemeControlState.Hover:
							color3 = ThemeColors.MediumBackground;
							break;
						case ThemeControlState.Pressed:
							color3 = ThemeColors.DarkBackground;
							break;
						}
						break;
					}
				}
			}
			else
			{
				color = ThemeColors.DisabledText;
				color3 = ThemeColors.DarkGreySelection;
			}
			using (SolidBrush brush = new SolidBrush(color3))
			{
				graphics.FillRectangle(brush, rect);
			}
			if (ButtonStyle == ThemeButtonStyle.Normal)
			{
				using Pen pen = new Pen(color2, 1f);
				Rectangle rect2 = new Rectangle(rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
				graphics.DrawRectangle(pen, rect2);
			}
			int num = 0;
			int num2 = 0;
			if (base.Image != null)
			{
				SizeF sizeF = graphics.MeasureString(Text, Font, rect.Size);
				int num3 = base.ClientSize.Width / 2 - base.Image.Size.Width / 2;
				int num4 = base.ClientSize.Height / 2 - base.Image.Size.Height / 2;
				switch (base.TextImageRelation)
				{
				case TextImageRelation.ImageAboveText:
					num2 = base.Image.Size.Height / 2 + ImagePadding / 2;
					num4 -= (int)(sizeF.Height / 2f) + ImagePadding / 2;
					break;
				case TextImageRelation.TextAboveImage:
					num2 = (base.Image.Size.Height / 2 + ImagePadding / 2) * -1;
					num4 = num4 + (int)(sizeF.Height / 2f) + ImagePadding / 2;
					break;
				case TextImageRelation.ImageBeforeText:
					num = base.Image.Size.Width + ImagePadding / 2;
					num3 = ImagePadding;
					break;
				case TextImageRelation.TextBeforeImage:
					num3 += (int)sizeF.Width;
					break;
				}
				Rectangle rect3 = new Rectangle(num3, num4, base.Image.Width, base.Image.Height);
				graphics.DrawImage(base.Image, rect3);
				using SolidBrush brush2 = new SolidBrush(color3.MultiplyAlpha(1f - ThemeColors.Brightness));
				graphics.FillRectangle(brush2, rect3);
			}
			using SolidBrush brush3 = new SolidBrush(color);
			Rectangle rectangle = new Rectangle(rect.Left + num + Padding.Left, rect.Top + num2 + Padding.Top, rect.Width - Padding.Horizontal, rect.Height - Padding.Vertical);
			if (base.Image != null)
			{
				StringFormat format = new StringFormat
				{
					LineAlignment = StringAlignment.Center,
					Alignment = StringAlignment.Near,
					Trimming = StringTrimming.EllipsisCharacter
				};
				graphics.DrawString(Text, Font, brush3, rectangle, format);
			}
			else
			{
				StringFormat format2 = new StringFormat
				{
					LineAlignment = StringAlignment.Center,
					Alignment = StringAlignment.Center,
					Trimming = StringTrimming.EllipsisCharacter
				};
				graphics.DrawString(Text, Font, brush3, rectangle, format2);
			}
		}
	}
}
