using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkRadioButton : RadioButton
	{
		private DarkControlState _controlState;

		private bool _spacePressed;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Appearance Appearance => base.Appearance;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool AutoEllipsis => base.AutoEllipsis;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Image BackgroundImage => base.BackgroundImage;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ImageLayout BackgroundImageLayout => base.BackgroundImageLayout;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool FlatAppearance => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new FlatStyle FlatStyle => base.FlatStyle;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new Image Image => base.Image;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment ImageAlign => base.ImageAlign;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new int ImageIndex => base.ImageIndex;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new string ImageKey => base.ImageKey;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ImageList ImageList => base.ImageList;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ContentAlignment TextAlign => base.TextAlign;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new TextImageRelation TextImageRelation => base.TextImageRelation;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseCompatibleTextRendering => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseVisualStyleBackColor => false;

		public DarkRadioButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor | ControlStyles.OptimizedDoubleBuffer, value: true);
		}

		private void SetControlState(DarkControlState controlState)
		{
			if (_controlState != controlState)
			{
				_controlState = controlState;
				Invalidate();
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
					SetControlState(DarkControlState.Pressed);
				}
				else
				{
					SetControlState(DarkControlState.Hover);
				}
			}
			else
			{
				SetControlState(DarkControlState.Hover);
			}
		}

		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			if (base.ClientRectangle.Contains(e.Location))
			{
				SetControlState(DarkControlState.Pressed);
			}
		}

		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (!_spacePressed)
			{
				SetControlState(DarkControlState.Normal);
			}
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (!_spacePressed)
			{
				SetControlState(DarkControlState.Normal);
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
					SetControlState(DarkControlState.Normal);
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
				SetControlState(DarkControlState.Normal);
			}
			else
			{
				SetControlState(DarkControlState.Hover);
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
			int num = 12;
			Color color = Colors.LightText;
			Color color2 = Color.FromArgb(85, 96, 125);
			Color color3 = Colors.LightestBackground;
			if (base.Enabled)
			{
				if (Focused)
				{
					color2 = Colors.BlueHighlight;
					color3 = Colors.BlueSelection;
				}
				if (_controlState == DarkControlState.Hover)
				{
					color2 = Colors.BlueHighlight;
					color3 = Colors.BlueSelection;
				}
				else if (_controlState == DarkControlState.Pressed)
				{
					color2 = Colors.GreyHighlight;
					color3 = Colors.GreySelection;
				}
			}
			else
			{
				color = Colors.DisabledText;
				color2 = Colors.GreyHighlight;
				color3 = Colors.GreySelection;
			}
			using (SolidBrush brush = new SolidBrush(Colors.GreyBackground))
			{
				graphics.FillRectangle(brush, rect);
			}
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			using (Pen pen = new Pen(color2))
			{
				Rectangle rect2 = new Rectangle(0, rect.Height / 2 - num / 2, num, num);
				graphics.DrawEllipse(pen, rect2);
			}
			if (base.Checked)
			{
				using SolidBrush brush2 = new SolidBrush(color3);
				Rectangle rect3 = new Rectangle(3, rect.Height / 2 - (num - 7) / 2 - 1, num - 6, num - 6);
				graphics.FillEllipse(brush2, rect3);
			}
			graphics.SmoothingMode = SmoothingMode.Default;
			using SolidBrush brush3 = new SolidBrush(color);
			StringFormat format = new StringFormat
			{
				LineAlignment = StringAlignment.Center,
				Alignment = StringAlignment.Near
			};
			graphics.DrawString(layoutRectangle: new Rectangle(num + 4, 0, rect.Width - num, rect.Height), s: Text, font: Font, brush: brush3, format: format);
		}
	}
}
