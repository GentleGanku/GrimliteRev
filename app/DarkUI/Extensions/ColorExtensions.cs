using System.Drawing;

namespace DarkUI.Extensions
{
	public static class ColorExtensions
	{
		public static Color Multiply(this Color color, float mulR, float mulG, float mulB, float mulA)
		{
			int num = (int)((float)(int)color.A * mulA);
			if (num > 255)
			{
				num = 255;
			}
			if (num < 0)
			{
				num = 0;
			}
			int num2 = (int)((float)(int)color.R * mulR);
			if (num2 > 255)
			{
				num2 = 255;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			int num3 = (int)((float)(int)color.G * mulG);
			if (num3 > 255)
			{
				num3 = 255;
			}
			if (num3 < 0)
			{
				num3 = 0;
			}
			int num4 = (int)((float)(int)color.B * mulB);
			if (num4 > 255)
			{
				num4 = 255;
			}
			if (num4 < 0)
			{
				num4 = 0;
			}
			return Color.FromArgb(num, num2, num3, num4);
		}

		public static Color Multiply(this Color color, float mul)
		{
			return color.Multiply(mul, mul, mul, 1f);
		}

		public static Color Multiply(this Color color, float mulR, float mulG, float mulB)
		{
			return color.Multiply(mulR, mulG, mulB, 1f);
		}

		public static Color MultiplyAlpha(this Color color, float mul)
		{
			return color.Multiply(1f, 1f, 1f, mul);
		}
	}
}
