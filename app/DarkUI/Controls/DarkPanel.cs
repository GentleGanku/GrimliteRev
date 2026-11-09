using System.Drawing;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkPanel : Panel
	{
		public new BorderStyle BorderStyle { get; set; }

		public DarkPanel()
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
				using Pen pen = new Pen(Colors.GreySelection, 1f);
				e.Graphics.DrawRectangle(pen, 0, 0, base.ClientSize.Width - 1, base.ClientSize.Height - 1);
			}
		}
	}
}
