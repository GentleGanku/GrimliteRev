using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemePanel : Panel
	{
		public new BorderStyle BorderStyle { get; set; }

		public ThemePanel()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
			base.BorderStyle = BorderStyle.None;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			using (SolidBrush brush = new SolidBrush(BackColor))
			{
				e.Graphics.FillRectangle(brush, base.ClientRectangle);
			}
			if (BorderStyle == BorderStyle.FixedSingle)
			{
				using Pen pen = new Pen(ThemeColors.GreySelection, 1f);
				e.Graphics.DrawRectangle(pen, 0, 0, base.ClientSize.Width - 1, base.ClientSize.Height - 1);
			}
		}
	}
}
