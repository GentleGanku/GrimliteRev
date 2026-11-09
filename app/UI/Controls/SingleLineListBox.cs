using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Grimoire.UI
{
    /// <summary>
    /// A <see cref="ThemeListBox"/> that keeps each item on one line. ThemeListBox wraps text that is wider than the list,
    /// and the wrapped second line shows as slivers of letters inside the item's row; here a long item is cut with
    /// "…" instead. The colors are ThemeListBox's own.
    /// </summary>
    public class SingleLineListBox : ThemeListBox
    {
        #region Fields

        private static readonly StringFormat SingleLine = new StringFormat(StringFormat.GenericDefault)
        {
            FormatFlags = StringFormatFlags.NoWrap,
            Trimming = StringTrimming.EllipsisCharacter
        };

        #endregion

        #region Constructors

        public SingleLineListBox()
        {
        }

        public SingleLineListBox(IContainer container) : base(container)
        {
        }

        #endregion

        #region Methods

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                return;
            }
            Color background = (e.Index % 2 != 0) ? ThemeColors.GreyBackground : ThemeColors.HeaderBackground;
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            {
                background = Focused ? ThemeColors.BlueSelection : ThemeColors.GreySelection;
            }
            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            using (SolidBrush text = new SolidBrush(Theme.Current.TextStrong))
            {
                e.Graphics.DrawString(GetItemText(Items[e.Index]), e.Font, text, e.Bounds, SingleLine);
            }
        }

        #endregion
    }
}
