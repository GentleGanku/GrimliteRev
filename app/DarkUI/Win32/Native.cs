using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DarkUI.Win32
{
	internal static class Native
	{
		internal const int GW_CHILD = 5;

		internal const int SW_HIDE = 0;

		internal const int SW_SHOWNOACTIVATE = 4;

		internal const int HWND_TOPMOST = -1;

		internal const uint SWP_NOACTIVATE = 16u;

		[DllImport("user32.dll")]
		internal static extern IntPtr WindowFromPoint(Point point);

		[DllImport("user32.dll", CharSet = CharSet.Auto)]
		internal static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

		[DllImport("user32")]
		internal static extern IntPtr GetWindow(IntPtr hWnd, int wCmd);

		[DllImport("user32")]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool ShowWindow(IntPtr hWnd, int wCmd);

		[DllImport("user32.dll")]
		private static extern bool SetWindowPos(int hWnd, int hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

		internal static void ShowInactiveTopmost(Form frm)
		{
			ShowWindow(frm.Handle, 4);
			SetWindowPos(frm.Handle.ToInt32(), -1, frm.Left, frm.Top, frm.Width, frm.Height, 16u);
		}
	}
}
