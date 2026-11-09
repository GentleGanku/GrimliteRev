using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeContextMenu : ContextMenuStrip
	{
		public ThemeContextMenu()
		{
			base.Renderer = new ThemeMenuRenderer();
		}
	}
}
