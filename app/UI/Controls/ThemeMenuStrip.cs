using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeMenuStrip : MenuStrip
	{
		public ThemeMenuStrip()
		{
			base.Renderer = new ThemeMenuRenderer();
			base.Padding = new Padding(3, 2, 0, 2);
		}
	}
}
