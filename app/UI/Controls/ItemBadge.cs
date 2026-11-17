using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// A small raised mark at the top-right of menu items, or a label beside other controls. NEW! marks the items that
    /// changed in the current version; DISABLED WHILE CAMOUFLAGED tells why options are greyed out while Camouflage is on.
    /// </summary>
    public sealed class ItemBadge
    {
        #region Fields

        public static readonly ItemBadge New = new ItemBadge("NEW!", ThemeRole.Success);
        public static readonly ItemBadge Camouflaged = new ItemBadge("DISABLED WHILE CAMOUFLAGED", ThemeRole.AccentText);

        private readonly string _text;
        private readonly ThemeRole _role;
        private readonly Size _size;

        #endregion

        #region Constructors

        private ItemBadge(string text, ThemeRole role)
        {
            _text = text;
            _role = role;
            _size = TextRenderer.MeasureText(text, Theme.Fonts.Badge, Size.Empty, TextFormatFlags.NoPadding);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Puts the badge on each item for good. Drop-down menus size themselves from text and shortcut widths only, so a
        /// blank shortcut text reserves the space; top-level items get extra right padding and left-aligned text, which
        /// keeps that space free for the badge.
        /// </summary>
        public void Attach(params ToolStripMenuItem[] items)
        {
            foreach (ToolStripMenuItem item in items)
            {
                if (item.IsOnDropDown)
                {
                    item.ShortcutKeyDisplayString = Room(item);
                }
                else
                {
                    Padding padding = item.Padding;
                    item.Padding = new Padding(padding.Left, padding.Top, padding.Right + _size.Width - 9, padding.Bottom);
                    item.TextAlign = ContentAlignment.MiddleLeft;
                }
                item.Paint += OnItemPaint;
            }
        }

        /// <summary>
        /// Shows or hides the badge on a drop-down item, for a badge that depends on a state.
        /// </summary>
        public void Show(ToolStripMenuItem item, bool shown)
        {
            item.Paint -= OnItemPaint;
            item.ShortcutKeyDisplayString = null;
            if (shown)
            {
                item.ShortcutKeyDisplayString = Room(item);
                item.Paint += OnItemPaint;
            }
            item.Invalidate();
        }

        /// <summary>
        /// A label showing the badge, for placing beside a control that isn't a menu item. It keeps the badge's colour
        /// through theme changes.
        /// </summary>
        public Label CreateLabel()
        {
            Label label = new Label
            {
                AutoSize = true,
                Font = Theme.Fonts.Badge,
                Text = _text,
                ForeColor = Theme.ColorOf(_role)
            };
            Theme.SetRole(label, _role);
            return label;
        }

        // Spaces in the item's font about as wide as the badge.
        private string Room(ToolStripItem item)
        {
            int space = TextRenderer.MeasureText("a a", item.Font).Width - TextRenderer.MeasureText("aa", item.Font).Width;
            return new string(' ', _size.Width / System.Math.Max(1, space));
        }

        // An item with a submenu keeps its arrow clear of the badge. AccentText only reads on Background (DESIGN.md), so on
        // a highlighted row (Surface) the badge is drawn in Text.
        private void OnItemPaint(object sender, PaintEventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            int right = item.HasDropDownItems ? 20 : 12;
            Point location = item.IsOnDropDown ? new Point(item.Width - _size.Width - right, 2) : new Point(item.Width - _size.Width - 1, 0);
            Color color = Theme.ColorOf(item.Selected && _role == ThemeRole.AccentText ? ThemeRole.Text : _role);
            TextRenderer.DrawText(e.Graphics, _text, Theme.Fonts.Badge, location, color, TextFormatFlags.NoPadding);
        }

        #endregion
    }
}
