using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
	public class ThemeMenuRenderer : ToolStripRenderer
	{
		protected override void Initialize(ToolStrip toolStrip)
		{
			base.Initialize(toolStrip);
			toolStrip.BackColor = ThemeColors.GreyBackground;
			toolStrip.ForeColor = ThemeColors.MainText;
		}

		protected override void InitializeItem(ToolStripItem item)
		{
			base.InitializeItem(item);
			item.BackColor = ThemeColors.GreyBackground;
			item.ForeColor = ThemeColors.LightText;
			if (item.GetType() == typeof(ToolStripSeparator))
			{
				item.Margin = new Padding(0, 0, 0, 1);
			}
		}

		protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			using SolidBrush brush = new SolidBrush(ThemeColors.GreyBackground);
			graphics.FillRectangle(brush, e.AffectedBounds);
		}

		protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
			using Pen pen = new Pen(ThemeColors.LightBorder);
			graphics.DrawRectangle(pen, rect);
		}

		protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(e.ImageRectangle.Left - 2, e.ImageRectangle.Top - 2, e.ImageRectangle.Width + 4, e.ImageRectangle.Height + 4);
			using (SolidBrush brush = new SolidBrush(ThemeColors.HighlightFill))
			{
				graphics.FillRectangle(brush, rect);
			}
			using (Pen pen = new Pen(ThemeColors.HighlightBase))
			{
				Rectangle rect2 = new Rectangle(rect.Left, rect.Top, rect.Width - 1, rect.Height - 1);
				graphics.DrawRectangle(pen, rect2);
			}
			if (e.Item.ImageIndex == -1 && string.IsNullOrEmpty(e.Item.ImageKey) && e.Item.Image == null)
			{
				graphics.DrawImage(MenuIcons.tick.SetOpacity(ThemeColors.Brightness), new Point(e.ImageRectangle.Left, e.ImageRectangle.Top));
			}
		}

		protected override void OnRenderItemImage(ToolStripItemImageRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			if (e.Image != null)
			{
				graphics.DrawImage(e.Image.SetOpacity(ThemeColors.Brightness), new Point(e.ImageRectangle.Left, e.ImageRectangle.Top));
			}
		}

		protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Rectangle rect = new Rectangle(1, 3, e.Item.Width, 1);
			using SolidBrush brush = new SolidBrush(ThemeColors.LightBorder);
			graphics.FillRectangle(brush, rect);
		}

		protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
		{
			e.ArrowColor = ThemeColors.LightText;
			e.ArrowRectangle = new Rectangle(new Point(e.ArrowRectangle.Left, e.ArrowRectangle.Top - 1), e.ArrowRectangle.Size);
			base.OnRenderArrow(e);
		}

		protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
		{
			Graphics graphics = e.Graphics;
			e.Item.ForeColor = (e.Item.Enabled ? ThemeColors.MainText : ThemeColors.DisabledText);
			if (!e.Item.Enabled)
			{
				return;
			}
			Color color = (e.Item.Selected ? ThemeColors.GreyHighlight : ThemeColors.GreyBackground);
			Rectangle rect = new Rectangle(2, 0, e.Item.Width - 3, e.Item.Height);
			using (SolidBrush brush = new SolidBrush(color))
			{
				graphics.FillRectangle(brush, rect);
			}
			ToolStripMenuItem toolStripMenuItem = e.Item as ToolStripMenuItem;
			if (toolStripMenuItem != null && toolStripMenuItem.DropDown.Visible && !toolStripMenuItem.IsOnDropDown)
			{
				using SolidBrush brush2 = new SolidBrush(ThemeColors.MenuGreySelection);
				graphics.FillRectangle(brush2, rect);
			}
		}
	}
}
