using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DarkUI.Config;
using DarkUI.Extensions;
using DarkUI.Icons;


namespace DarkUI.Controls
{
	public class DarkComboBox : ComboBox
	{
		private static readonly Brush _focusBrush = new SolidBrush(SystemColors.Highlight);

		private Color _borderColor = Colors.GreySelection;

		private ButtonBorderStyle _borderStyle = ButtonBorderStyle.Solid;

		private Color _buttonColor = Colors.LightBackground;

		private Bitmap _buttonIcon = DefaultButtonIcon;

		private Padding _textPadding = new Padding(2);

		public bool onUnique { get; set; }

		public SolidBrush brush { get; set; } = new SolidBrush(Color.LightGreen);

		public static Bitmap DefaultButtonIcon => ComboBoxIcons.combobox_arrow;

		[DefaultValue(DrawMode.OwnerDrawVariable)]
		[RefreshProperties(RefreshProperties.Repaint)]
		public new DrawMode DrawMode
		{
			get
			{
				return base.DrawMode;
			}
			set
			{
				base.DrawMode = value;
			}
		}

		[DefaultValue(FlatStyle.Flat)]
		public new FlatStyle FlatStyle
		{
			get
			{
				return base.FlatStyle;
			}
			set
			{
				base.FlatStyle = value;
			}
		}

		[DefaultValue(ComboBoxStyle.DropDownList)]
		public new ComboBoxStyle DropDownStyle
		{
			get
			{
				return base.DropDownStyle;
			}
			set
			{
				base.DropDownStyle = value;
			}
		}

		[Category("Appearance")]
		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public sealed override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public sealed override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[ReadOnly(true)]
		public Color ButtonColor
		{
			get
			{
				return _buttonColor;
			}
			set
			{
				_buttonColor = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[ReadOnly(true)]
		public Bitmap ButtonIcon
		{
			get
			{
				return _buttonIcon;
			}
			set
			{
				_buttonIcon = value;
				Invalidate();
			}
		}

		[Category("Appearance")]
		[ReadOnly(true)]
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

		[Category("Appearance")]
		[DefaultValue(ButtonBorderStyle.Solid)]
		public ButtonBorderStyle BorderStyle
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

		[Category("Appearance")]
		[DefaultValue(false)]
		public bool DrawDropdownHoverOutline { get; set; }

		[Category("Appearance")]
		[DefaultValue(false)]
		public bool DrawFocusRectangle { get; set; }

		[Category("Appearance")]
		[ReadOnly(true)]
		public Padding TextPadding
		{
			get
			{
				return _textPadding;
			}
			set
			{
				_textPadding = value;
				Invalidate();
			}
		}

		public DarkComboBox()
		{
			SetStyle(ControlStyles.UserPaint, value: true);
			SetStyle(ControlStyles.OptimizedDoubleBuffer, value: true);
			SetStyle(ControlStyles.AllPaintingInWmPaint, value: true);
			SetStyle(ControlStyles.ResizeRedraw, value: true);
			SetStyle(ControlStyles.SupportsTransparentBackColor, value: true);
			DrawMode = DrawMode.OwnerDrawVariable;
			FlatStyle = FlatStyle.Flat;
			DropDownStyle = ComboBoxStyle.DropDownList;
			BackColor = Colors.LightBackground;
			ForeColor = Colors.LightText;
		}

		public new void Invalidate()
		{
			base.Invalidate();
		}

		protected override void OnTextChanged(EventArgs e)
		{
			Invalidate();
			base.OnTextChanged(e);
		}

		protected override void OnTextUpdate(EventArgs e)
		{
			Invalidate();
			base.OnTextUpdate(e);
		}

		protected override void OnSelectedValueChanged(EventArgs e)
		{
			Invalidate();
			base.OnSelectedValueChanged(e);
		}

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (!base.DroppedDown && !DrawDropdownHoverOutline)
            {
                using SolidBrush brush = new SolidBrush(BackColor);
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            else
            {
                e.DrawBackground();
            }
            if (base.Items.Count > e.Index && e.Index > -1)
            {
                using (SolidBrush brush2 = new SolidBrush(ForeColor))
                {
                    //ListControlConvertEventArgs listControlConvertEventArgs = new ListControlConvertEventArgs(null, typeof(string), base.Items[e.Index]);
                    //OnFormat(listControlConvertEventArgs);
                    string s = /*listControlConvertEventArgs.Value?.ToString() ?? base.Items[e.Index].ToString()*/this.GetItemText(this.Items[e.Index]);
                    if (onUnique)
                        e.Graphics.DrawString(s, e.Font, brush, e.Bounds, StringFormat.GenericDefault);
                    else
                        e.Graphics.DrawString(s, e.Font, brush2, e.Bounds, StringFormat.GenericDefault);
                }
                if (DrawDropdownHoverOutline)
                {
                    e.DrawFocusRectangle();
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
		{
			Rectangle rectangle = new Rectangle(base.ClientRectangle.Width - SystemInformation.VerticalScrollBarWidth, 0, SystemInformation.VerticalScrollBarWidth, base.ClientRectangle.Height);
			Rectangle rect = new Rectangle(rectangle.Left + (rectangle.Width - _buttonIcon.Width) / 2, rectangle.Top + (rectangle.Height / 2 - _buttonIcon.Height / 2), _buttonIcon.Width, _buttonIcon.Height);
			Rectangle rectangle2 = new Rectangle(1 + _textPadding.Left, 1 + _textPadding.Top, base.ClientRectangle.Width - (2 + rectangle.Width + _textPadding.Horizontal), base.ClientRectangle.Height - (2 + _textPadding.Vertical));
			using (SolidBrush brush = new SolidBrush(_buttonColor))
			{
				e.Graphics.FillRectangle(brush, rectangle);
			}
			e.Graphics.DrawImage(_buttonIcon.SetOpacity(Colors.Brightness), rect);
			ControlPaint.DrawBorder(e.Graphics, rectangle, _borderColor, ButtonBorderStyle.Solid);
			ControlPaint.DrawBorder(e.Graphics, base.ClientRectangle, _borderColor, ButtonBorderStyle.Solid);
			//string text = Text;
			//if (base.SelectedItem != null)
			//{
   //             ListControlConvertEventArgs listControlConvertEventArgs = new ListControlConvertEventArgs(null, typeof(string), base.SelectedItem);
   //             OnFormat(listControlConvertEventArgs);
   //             text = listControlConvertEventArgs.Value?.ToString() ?? base.SelectedItem.ToString();
			//}
			using (SolidBrush solidBrush = new SolidBrush(BackColor))
			{
				e.Graphics.FillRectangle((Focused && DrawFocusRectangle) ? _focusBrush : solidBrush, rectangle2);
			}
			using SolidBrush brush2 = new SolidBrush(base.Enabled ? ForeColor : Colors.DisabledText);
			e.Graphics.DrawString(/*text ?? */Text, Font, brush2, rectangle2, StringFormat.GenericDefault);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			e.Graphics.Clear(BackColor);
		}
	}
}
