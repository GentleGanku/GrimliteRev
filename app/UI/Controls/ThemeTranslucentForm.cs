using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeTranslucentForm : Form
	{
		protected override bool ShowWithoutActivation => true;

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams obj = base.CreateParams;
				obj.ExStyle |= 136;
				return obj;
			}
		}

		public ThemeTranslucentForm(Color backColor, double opacity = 0.6)
		{
			base.StartPosition = FormStartPosition.Manual;
			base.FormBorderStyle = FormBorderStyle.None;
			base.Size = new Size(1, 1);
			base.ShowInTaskbar = false;
			base.AllowTransparency = true;
			base.Opacity = opacity;
			BackColor = backColor;
		}

		public new void Show()
		{
			Native.ShowInactiveTopmost(this);
		}
	}
}
