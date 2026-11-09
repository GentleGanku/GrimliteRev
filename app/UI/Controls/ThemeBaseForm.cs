using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeBaseForm : Form
	{
		private bool _flatBorder;

		[Category("Appearance")]
		[Description("Determines whether a single pixel border should be rendered around the form.")]
		[DefaultValue(false)]
		public bool FlatBorder
		{
			get
			{
				return _flatBorder;
			}
			set
			{
				_flatBorder = value;
				Invalidate();
			}
		}

		public sealed override Color BackColor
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

		public ThemeBaseForm()
		{
			BackColor = ThemeColors.GreyBackground;
		}

		public new void Show(IWin32Window parent)
		{
			if (base.StartPosition == FormStartPosition.CenterParent && !base.Modal && parent != null && parent is ThemeBaseForm)
			{
				ThemeBaseForm darkForm = (ThemeBaseForm)parent;
				base.StartPosition = FormStartPosition.Manual;
				base.Location = new Point(darkForm.Location.X + (darkForm.Width - base.Width) / 2, darkForm.Location.Y + (darkForm.Height - base.Height) / 2);
			}
			base.Show(parent);
		}

		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			if (_flatBorder)
			{
				Graphics graphics = e.Graphics;
				using Pen pen = new Pen(ThemeColors.DarkBorder);
				Rectangle rect = new Rectangle(base.ClientRectangle.Location, new Size(base.ClientRectangle.Width - 1, base.ClientRectangle.Height - 1));
				graphics.DrawRectangle(pen, rect);
			}
		}
	}
}
