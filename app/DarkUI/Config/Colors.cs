using System;
using System.Drawing;
using DarkUI.Extensions;
using Grimoire.UI;

namespace DarkUI.Config
{
	public static class Colors
	{
		public const float MaxBrightness = 1f;

		public const float MinBrightness = 0.5f;

		private static float _brightness = 1f;

		public static bool LightMode { get; set; } = Root.LightMode;

		public static bool LeanMode { get; set; } = Root.LeanMode;

		public static Color ButtonGreyBackground { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color GreyBackground { get; set; } = LightMode ? Color.FromArgb(28, 32, 40) : (LeanMode ? Color.FromArgb(17, 17, 17) : Color.FromArgb(28, 32, 40));


		//public static Color HeaderBackground { get; set; } = Color.FromArgb(28, 32, 40);
		public static Color HeaderBackground { get; set; } = LightMode ? Color.FromArgb(28, 32, 40) : (LeanMode ? Color.FromArgb(17, 17, 17) : Color.FromArgb(28, 32, 40));


		public static Color BlueBackground { get; set; } = Color.FromArgb(66, 77, 95);


		public static Color DarkBlueBackground { get; set; } = Color.FromArgb(52, 57, 66);


		public static Color DarkBackground { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color ProgressBarMediumBackground { get; set; } = Color.FromArgb(36, 41, 53);


		public static Color MediumBackground { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color ButtonLightBackground { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color LightBackground { get; set; } = LightMode ? Color.FromArgb(28, 32, 40) : (LeanMode ? Color.FromArgb(17, 17, 17) : Color.FromArgb(28, 32, 40));


		public static Color ProgressBarLighterBackground { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color LighterBackground { get; set; } = Color.FromArgb(95, 101, 102);


		public static Color LightestBackground { get; set; } = Color.FromArgb(85, 96, 125);


		public static Color LightBorder { get; set; } = LightMode ? Color.FromArgb(220, 220, 220) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(69, 79, 103));


		public static Color DarkBorder { get; set; } = LightMode ? Color.FromArgb(220, 220, 220) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(51, 51, 51));


		public static Color LightText { get; set; } = LightMode ? Color.FromArgb(220, 220, 220) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(220, 220, 220));


		public static Color MainText { get; set; } = LightMode ? Color.FromArgb(245, 32, 71) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(245, 32, 71));


		public static Color DisabledText { get; set; } = Color.FromArgb(81, 81, 81);


		public static Color BlueHighlight { get; set; } = Color.FromArgb(69, 79, 103);


		public static Color BlueSelection { get; set; } = Color.FromArgb(75, 110, 175);


		public static Color GreyHighlight { get; set; } = Color.FromArgb(45, 51, 66);


		public static Color MenuGreySelection { get; set; } = Color.FromArgb(36, 41, 53);


		public static Color GreySelection { get; set; } = Color.FromArgb(62, 70, 91);


		public static Color DarkGreySelection { get; set; } = Color.FromArgb(22, 25, 32);


		public static Color DarkBlueBorder { get; set; } = LightMode ? Color.FromArgb(220, 220, 220) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(51, 61, 78));


		public static Color LightBlueBorder { get; set; } = LightMode ? Color.FromArgb(220, 220, 220) : (LeanMode ? Color.FromArgb(124, 65, 153) : Color.FromArgb(86, 97, 114));


		public static Color ActiveControl { get; set; } = Color.FromArgb(159, 178, 196);


		public static Color HighlightBase { get; set; } = Color.FromArgb(95, 101, 102);


		public static Color HighlightFill => HighlightBase.Multiply(0.66f, 0.45f, 0.56f);

		public static Color DarkBase { get; set; } = LightMode ? Color.FromArgb(28, 32, 40) : (LeanMode ? Color.FromArgb(17, 17, 17) : Color.FromArgb(28, 32, 40));


		public static float AlphaBrightness => 1f - Brightness;

		public static float FontBrightness => Brightness + (1f - Brightness) * 0.35f;

		public static float Brightness
		{
			get
			{
				return _brightness;
			}
			set
			{
				_brightness = Math.Min(Math.Max(value, 0.5f), 1f);
				ButtonGreyBackground = DarkBase.Multiply(_brightness * 1f, _brightness * 1f, _brightness * 1f);
				ButtonLightBackground = DarkBase.Multiply(_brightness * 1.15f, _brightness * 1.159f, _brightness * 1.138f);
				GreyBackground = DarkBase.Multiply(_brightness * 1f, _brightness * 1f, _brightness * 1f);
				HeaderBackground = DarkBase.Multiply(_brightness * 0.95f, _brightness * 0.952f, _brightness * 0.954f);
				BlueBackground = DarkBase.Multiply(_brightness * 1.1f, _brightness * 1.222f, _brightness * 1.462f);
				DarkBlueBackground = DarkBase.Multiply(_brightness * 0.867f, _brightness * 0.905f, _brightness * 1.015f);
				DarkBackground = DarkBase.Multiply(_brightness * 0.717f, _brightness * 0.683f, _brightness * 0.662f);
				ProgressBarMediumBackground = DarkBase.Multiply(_brightness * 0.817f, _brightness * 0.81f, _brightness * 0.815f);
				MediumBackground = DarkBase.Multiply(_brightness * 0.817f, _brightness * 0.81f, _brightness * 0.815f);
				LightBackground = DarkBase.Multiply(_brightness * 1.15f, _brightness * 1.159f, _brightness * 1.138f);
				ProgressBarLighterBackground = DarkBase.Multiply(_brightness * 1.583f, _brightness * 1.603f, _brightness * 1.569f);
				LighterBackground = DarkBase.Multiply(_brightness * 1.583f, _brightness * 1.603f, _brightness * 1.569f);
				LightestBackground = DarkBase.Multiply(_brightness * 2.967f, _brightness * 2.825f, _brightness * 2.738f);
				LightBorder = DarkBase.Multiply(_brightness * 1.35f, _brightness * 1.286f, _brightness * 1.246f);
				DarkBorder = DarkBase.Multiply(_brightness * 0.85f, _brightness * 0.81f, _brightness * 0.785f);
				BlueHighlight = DarkBase.Multiply(_brightness * 1.733f, _brightness * 2.397f, _brightness * 2.877f);
				BlueSelection = DarkBase.Multiply(_brightness * 1.25f, _brightness * 1.746f, _brightness * 2.692f);
				GreyHighlight = DarkBase.Multiply(_brightness * 2.033f, _brightness * 2.032f, _brightness * 2.031f);
				GreySelection = DarkBase.Multiply(_brightness * 1.533f, _brightness * 1.46f, _brightness * 1.415f);
				DarkGreySelection = DarkBase.Multiply(_brightness * 1.367f, _brightness * 1.302f, _brightness * 1.262f);
				DarkBlueBorder = DarkBase.Multiply(_brightness * 0.85f, _brightness * 0.968f, _brightness * 1.2f);
				LightBlueBorder = DarkBase.Multiply(_brightness * 1.433f, _brightness * 1.54f, _brightness * 1.754f);
				ActiveControl = DarkBase.Multiply(_brightness * 2.65f, _brightness * 2.825f, _brightness * 3.015f);
				LightText = DarkBase.Multiply(FontBrightness * 3.667f, FontBrightness * 3.492f, FontBrightness * 3.385f);
				MainText = DarkBase.Multiply(FontBrightness * 3.667f, FontBrightness * 3.492f, FontBrightness * 3.385f);
				DisabledText = DarkBase.Multiply(FontBrightness * 2.55f, FontBrightness * 2.429f, FontBrightness * 2.354f);
			}
		}
	}
}
