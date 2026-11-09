using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DarkUI.Config;

namespace DarkUI.Controls
{
	public class DarkListBox : ListBox
	{
		public DarkListBox()
		{
			BackColor = Colors.LightBackground;
			ForeColor = Colors.LightText;
			base.Padding = new Padding(2, 2, 2, 2);
			base.BorderStyle = BorderStyle.FixedSingle;
			DrawMode = DrawMode.OwnerDrawFixed;
			ItemHeight = 15;
		}

		public DarkListBox(IContainer container)
		{
			container.Add(this);
		}

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (((e.Index >= 0) ? e.Index : 0) <= base.Items.Count - 1)
            {
                Rectangle rectangle = new Rectangle(e.Bounds.X, e.Bounds.Y, e.Bounds.Width, e.Bounds.Height);
                Color color = ((e.Index % 2 == 0) ? Colors.HeaderBackground : Colors.GreyBackground);
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    color = (Focused ? Colors.BlueSelection : Colors.GreySelection);
                }
                using (SolidBrush brush = new SolidBrush(color))
                {
                    e.Graphics.FillRectangle(brush, rectangle);
                }
                ListControlConvertEventArgs listControlConvertEventArgs = new ListControlConvertEventArgs(null, typeof(string), base.Items[e.Index]);
                OnFormat(listControlConvertEventArgs);
                string s = listControlConvertEventArgs.Value?.ToString() ?? base.Items[e.Index].ToString();
                e.Graphics.DrawString(s, e.Font, Brushes.White, rectangle, StringFormat.GenericDefault);
            }
        }
    }
}
