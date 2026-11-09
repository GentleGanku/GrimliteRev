using System.Drawing;
using System.Drawing.Imaging;

namespace DarkUI.Extensions
{
	public static class BitmapExtensions
	{
		internal static Bitmap SetColor(this Bitmap bitmap, Color color)
		{
			Bitmap bitmap2 = new Bitmap(bitmap.Width, bitmap.Height);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					if (bitmap.GetPixel(i, j).A > 0)
					{
						bitmap2.SetPixel(i, j, color);
					}
				}
			}
			return bitmap2;
		}

		public static Bitmap ChangeColor(this Bitmap bitmap, Color oldColor, Color newColor)
		{
			Bitmap bitmap2 = new Bitmap(bitmap.Width, bitmap.Height);
			for (int i = 0; i < bitmap.Width; i++)
			{
				for (int j = 0; j < bitmap.Height; j++)
				{
					if (bitmap.GetPixel(i, j) == oldColor)
					{
						bitmap2.SetPixel(i, j, newColor);
					}
				}
			}
			return bitmap2;
		}

		public static Bitmap SetOpacity(this Bitmap image, float opacity)
		{
			try
			{
				Bitmap bitmap = new Bitmap(image.Width, image.Height);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					ColorMatrix colorMatrix = new ColorMatrix();
					colorMatrix.Matrix33 = opacity;
					ImageAttributes imageAttributes = new ImageAttributes();
					imageAttributes.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
					graphics.DrawImage(image, new Rectangle(0, 0, bitmap.Width, bitmap.Height), 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, imageAttributes);
				}
				return bitmap;
			}
			catch
			{
				return null;
			}
		}

		internal static Image SetOpacity(this Image image, float opacity)
		{
			return ((Bitmap)image).SetOpacity(opacity);
		}
	}
}
