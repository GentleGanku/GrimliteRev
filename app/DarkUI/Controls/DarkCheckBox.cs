using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkCheckBox : CheckBox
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
		public new bool ThreeState => base.ThreeState;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseCompatibleTextRendering => false;

		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseVisualStyleBackColor => false;

		public DarkCheckBox()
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

		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.KeyCode == Keys.Space)
			{
				_spacePressed = true;
				SetControlState(DarkControlState.Pressed);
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
					SetControlState(DarkControlState.Normal);
				}
				else
				{
					SetControlState(DarkControlState.Hover);
				}
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(0, 0, base.ClientSize.Width, base.ClientSize.Height);
			Color color = Colors.LightText;
			Color color2 = Colors.LightestBackground;
			Color color3 = Colors.LightestBackground;
			ContentAlignment contentAlignment = base.CheckAlign;
			Rectangle rect2;
			Rectangle rectangle;
			Rectangle rectangle2;
			StringAlignment alignment;
			if (contentAlignment != ContentAlignment.MiddleLeft && contentAlignment == ContentAlignment.MiddleRight)
			{
				rect2 = new Rectangle(rect.Width - 12 - 2, rect.Height / 2 - 6, 12, 12);
				rectangle = new Rectangle(rect.Width - 12, rect.Height / 2 - 4, 9, 9);
				rectangle2 = new Rectangle(0, 0, rect.Width - 12 - 5, rect.Height);
				alignment = StringAlignment.Far;
			}
			else
			{
				rect2 = new Rectangle(0, rect.Height / 2 - 6, 12, 12);
				rectangle = new Rectangle(2, rect.Height / 2 - 4, 9, 9);
				rectangle2 = new Rectangle(16, 0, rect.Width - 12, rect.Height);
				alignment = StringAlignment.Near;
			}
			if (base.Enabled)
			{
				if (Focused)
				{
					color2 = Colors.BlueHighlight;
					color3 = Colors.BlueSelection;
				}
				switch (_controlState)
				{
				case DarkControlState.Hover:
					color2 = Colors.BlueHighlight;
					color3 = Colors.BlueSelection;
					break;
				case DarkControlState.Pressed:
					color2 = Colors.GreyHighlight;
					color3 = Colors.GreySelection;
					break;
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
			using (Pen pen = new Pen(color2))
			{
				graphics.DrawRectangle(pen, rect2);
			}
			switch (base.CheckState)
			{
			case CheckState.Checked:
			{
				Rectangle rectangle3 = rectangle;
				rectangle3.Inflate(new Size(-1, -1));
				using (Pen pen2 = new Pen(color3, 2f)
				{
					StartCap = LineCap.Round,
					EndCap = LineCap.Round
				})
				{
					graphics.SmoothingMode = SmoothingMode.HighQuality;
					graphics.DrawLines(pen2, new Point[3]
					{
						new Point(rectangle3.Left - 1, rectangle3.Bottom - rectangle3.Height / 2 - 1),
						new Point(rectangle3.Left + rectangle3.Width / 2 - 1, rectangle3.Bottom - 1),
						new Point(rectangle3.Right - 1, rectangle3.Top)
					});
					graphics.SmoothingMode = SmoothingMode.Default;
				}
				break;
			}
			case CheckState.Indeterminate:
			{
				using (SolidBrush brush2 = new SolidBrush(color3))
				{
					graphics.FillRectangle(brush2, rectangle);
				}
				break;
			}
			}
			using SolidBrush brush3 = new SolidBrush(color);
			StringFormat format = new StringFormat
			{
				LineAlignment = StringAlignment.Center,
				Alignment = alignment
			};
			graphics.DrawString(Text, Font, brush3, rectangle2, format);
		}
	}
}
