using DarkUI.Controls;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Grimoire.UI
{
    /// <summary>
    /// Styles a control tree with a palette, by control type. A type is listed only when its colours can't be left to
    /// WinForms inheritance or to DarkUI's own colour table. Differences from a type's default go through
    /// <see cref="Theme.SetRole"/>, <see cref="Theme.SetBackRole"/> and <see cref="Theme.Bind"/>.
    /// </summary>
    internal static class ThemeApplier
    {
        #region Methods

        public static void Apply(Control control, Palette palette)
        {
            Style(control, palette);
            Theme.ApplyOverrides(control, color => SetText(control, color), color => SetBack(control, color));
            foreach (Control child in control.Controls)
            {
                Apply(child, palette);
            }
        }

        /// <summary>
        /// DarkLabel hides ForeColor and BackColor with its own properties and keeps separate values behind them, so
        /// setting them through a Control reference would leave those values stale.
        /// </summary>
        private static void SetText(Control control, Color color)
        {
            if (control is DarkLabel label)
            {
                label.ForeColor = color;
            }
            else
            {
                control.ForeColor = color;
            }
        }

        private static void SetBack(Control control, Color color)
        {
            if (control is DarkLabel label)
            {
                label.BackColor = color;
            }
            else
            {
                control.BackColor = color;
            }
        }

        /// <summary>
        /// DarkButton draws its text from DarkUI's colour table and only paints its own BackColor when
        /// BackColorUseGeneric is off. DarkUI's text, list, numeric and combo boxes and group boxes copy their colours
        /// once, when created, so they're set here for a theme switch to reach them.
        /// </summary>
        private static void Style(Control control, Palette palette)
        {
            switch (control)
            {
                case Form form:
                    form.BackColor = palette.Background;
                    break;
                case DarkButton button:
                    if (!button.BackColorUseGeneric)
                    {
                        button.BackColor = palette.Surface;
                    }
                    break;
                case VisualStudioTabControl.VisualStudioTabControl tabs:
                    tabs.ActiveColor = palette.Surface;
                    tabs.BackTabColor = palette.Background;
                    tabs.HeaderColor = palette.Background;
                    tabs.HorizontalLineColor = palette.Surface;
                    tabs.BorderColor = palette.Border;
                    tabs.TextColor = palette.TabText;
                    tabs.SelectedTextColor = palette.TextStrong;
                    tabs.ClosingButtonColor = palette.TabCloseMark;
                    break;
                case LinkLabel link:
                    link.LinkColor = Theme.TextOf(link);
                    break;
                case DarkGroupBox group:
                    group.BackColor = palette.Background;
                    group.ForeColor = palette.Text;
                    group.BorderColor = palette.Shades.LightBorder;
                    break;
                case DarkComboBox combo:
                    combo.BackColor = palette.Background;
                    combo.ForeColor = palette.Text;
                    combo.BorderColor = palette.Shades.GreySelection;
                    combo.ButtonColor = palette.Background;
                    break;
                case DarkComboBox2 combo2:
                    combo2.BackColor = palette.Background;
                    combo2.ForeColor = palette.Text;
                    combo2.BorderColor = palette.Shades.GreySelection;
                    combo2.ButtonColor = palette.Background;
                    break;
                case Label _:
                case RadioButton _:
                    SetText(control, palette.Text);
                    break;
                case TabPage _:
                case TextBox _:
                case DarkNumericUpDown _:
                case ListBox _:
                case RichTextBox _:
                case TreeView _:
                    control.BackColor = palette.Background;
                    control.ForeColor = palette.Text;
                    break;
                case ToolStrip strip:
                    StyleToolStrip(strip, palette);
                    break;
                case Chart chart:
                    chart.BackColor = palette.ChartBackground;
                    break;
            }
        }

        /// <summary>
        /// Colours a strip and its items, drop-downs included. Menu item text is left alone because DarkUI's renderer
        /// recolours it whenever it paints.
        /// </summary>
        private static void StyleToolStrip(ToolStrip strip, Palette palette)
        {
            strip.BackColor = palette.Background;
            strip.ForeColor = palette.Text;
            foreach (ToolStripItem item in strip.Items)
            {
                StyleToolStripItem(item, palette);
            }
        }

        private static void StyleToolStripItem(ToolStripItem item, Palette palette)
        {
            item.BackColor = palette.Background;
            if (!(item is ToolStripMenuItem))
            {
                item.ForeColor = palette.Text;
            }
            Theme.ApplyOverrides(item, color => item.ForeColor = color, color => item.BackColor = color);
            if (item is ToolStripDropDownItem dropDownItem && dropDownItem.HasDropDownItems)
            {
                foreach (ToolStripItem child in dropDownItem.DropDownItems)
                {
                    StyleToolStripItem(child, palette);
                }
            }
        }

        #endregion
    }
}
