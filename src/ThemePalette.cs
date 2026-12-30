using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace Win11Farsi
{
    public class ThemePalette
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }
        public bool IsDark { get; set; }
        public Color GlassBg { get; set; }
        public Color CardBg { get; set; }
        public Color CardHoverBg { get; set; }
        public Color BorderColor { get; set; }
        public Color AccentColor { get; set; }
        public Color TextPrimary { get; set; }
        public Color TextSecondary { get; set; }
        public Color Bloom1 { get; set; }
        public Color Bloom2 { get; set; }
        public Color Bloom3 { get; set; }
        public Color BgBase1 { get; set; }
        public Color BgBase2 { get; set; }

        public SolidColorBrush GlassBrush { get { return new SolidColorBrush(GlassBg); } }
        public SolidColorBrush CardBrush { get { return new SolidColorBrush(CardBg); } }
        public SolidColorBrush CardHoverBrush { get { return new SolidColorBrush(CardHoverBg); } }
        public SolidColorBrush BorderBrush { get { return new SolidColorBrush(BorderColor); } }
        public SolidColorBrush AccentBrush { get { return new SolidColorBrush(AccentColor); } }
        public SolidColorBrush TextPrimaryBrush { get { return new SolidColorBrush(TextPrimary); } }
        public SolidColorBrush TextSecondaryBrush { get { return new SolidColorBrush(TextSecondary); } }

        public static ThemePalette Get(string key)
        {
            switch (key)
            {
                case "AuroraPurple":
                    return new ThemePalette
                    {
                        Key = "AuroraPurple",
                        DisplayName = "شفق بنفش",
                        IsDark = true,
                        GlassBg = Color.FromArgb(212, 24, 20, 38),
                        CardBg = Color.FromArgb(34, 255, 255, 255),
                        CardHoverBg = Color.FromArgb(56, 255, 255, 255),
                        BorderColor = Color.FromArgb(50, 255, 255, 255),
                        AccentColor = Color.FromRgb(167, 139, 250),
                        TextPrimary = Color.FromRgb(248, 250, 252),
                        TextSecondary = Color.FromRgb(196, 181, 253),
                        Bloom1 = Color.FromArgb(190, 139, 92, 246),
                        Bloom2 = Color.FromArgb(170, 236, 72, 153),
                        Bloom3 = Color.FromArgb(150, 56, 189, 248),
                        BgBase1 = Color.FromRgb(12, 10, 29),
                        BgBase2 = Color.FromRgb(28, 18, 52)
                    };
                case "EmeraldNight":
                    return new ThemePalette
                    {
                        Key = "EmeraldNight",
                        DisplayName = "شب زمردی",
                        IsDark = true,
                        GlassBg = Color.FromArgb(212, 15, 28, 26),
                        CardBg = Color.FromArgb(32, 255, 255, 255),
                        CardHoverBg = Color.FromArgb(54, 255, 255, 255),
                        BorderColor = Color.FromArgb(48, 255, 255, 255),
                        AccentColor = Color.FromRgb(52, 211, 153),
                        TextPrimary = Color.FromRgb(240, 253, 250),
                        TextSecondary = Color.FromRgb(153, 246, 228),
                        Bloom1 = Color.FromArgb(185, 16, 185, 129),
                        Bloom2 = Color.FromArgb(160, 6, 182, 212),
                        Bloom3 = Color.FromArgb(140, 59, 130, 246),
                        BgBase1 = Color.FromRgb(7, 20, 22),
                        BgBase2 = Color.FromRgb(14, 38, 36)
                    };
                case "WarmSunset":
                    return new ThemePalette
                    {
                        Key = "WarmSunset",
                        DisplayName = "غروب گرم",
                        IsDark = true,
                        GlassBg = Color.FromArgb(212, 32, 20, 22),
                        CardBg = Color.FromArgb(32, 255, 255, 255),
                        CardHoverBg = Color.FromArgb(54, 255, 255, 255),
                        BorderColor = Color.FromArgb(48, 255, 255, 255),
                        AccentColor = Color.FromRgb(251, 146, 60),
                        TextPrimary = Color.FromRgb(255, 247, 237),
                        TextSecondary = Color.FromRgb(253, 186, 116),
                        Bloom1 = Color.FromArgb(190, 249, 115, 22),
                        Bloom2 = Color.FromArgb(170, 225, 29, 72),
                        Bloom3 = Color.FromArgb(150, 168, 85, 247),
                        BgBase1 = Color.FromRgb(24, 12, 16),
                        BgBase2 = Color.FromRgb(44, 20, 26)
                    };
                case "LightGlass":
                    return new ThemePalette
                    {
                        Key = "LightGlass",
                        DisplayName = "شیشه روشن (ویندوز ۱۱)",
                        IsDark = false,
                        GlassBg = Color.FromArgb(228, 243, 246, 252),
                        CardBg = Color.FromArgb(165, 255, 255, 255),
                        CardHoverBg = Color.FromArgb(225, 255, 255, 255),
                        BorderColor = Color.FromArgb(90, 148, 163, 184),
                        AccentColor = Color.FromRgb(0, 103, 192),
                        TextPrimary = Color.FromRgb(24, 24, 27),
                        TextSecondary = Color.FromRgb(82, 82, 91),
                        Bloom1 = Color.FromArgb(195, 96, 165, 250),
                        Bloom2 = Color.FromArgb(175, 56, 189, 248),
                        Bloom3 = Color.FromArgb(165, 192, 132, 252),
                        BgBase1 = Color.FromRgb(219, 234, 254),
                        BgBase2 = Color.FromRgb(239, 246, 255)
                    };
                default: // BloomBlue
                    return new ThemePalette
                    {
                        Key = "BloomBlue",
                        DisplayName = "آبی ویندوز ۱۱ (Bloom)",
                        IsDark = true,
                        GlassBg = Color.FromArgb(215, 22, 26, 36),
                        CardBg = Color.FromArgb(30, 255, 255, 255),
                        CardHoverBg = Color.FromArgb(52, 255, 255, 255),
                        BorderColor = Color.FromArgb(46, 255, 255, 255),
                        AccentColor = Color.FromRgb(96, 205, 255),
                        TextPrimary = Color.FromRgb(245, 247, 250),
                        TextSecondary = Color.FromRgb(168, 181, 200),
                        Bloom1 = Color.FromArgb(210, 0, 120, 212),
                        Bloom2 = Color.FromArgb(185, 56, 189, 248),
                        Bloom3 = Color.FromArgb(165, 99, 102, 241),
                        BgBase1 = Color.FromRgb(8, 16, 36),
                        BgBase2 = Color.FromRgb(16, 36, 72)
                    };
            }
        }
    }

    public static class UiFactory
    {
        public static FontFamily PersianFont { get { return new FontFamily("Segoe UI, Tahoma"); } }
        public static FontFamily IconFont { get { return new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets, Segoe UI Symbol"); } }

        public static Border CreateGlassButton(string text, string iconGlyph, ThemePalette palette, Action onClick, bool accent = false)
        {
            var border = new Border
            {
                Background = accent ? new SolidColorBrush(Color.FromArgb(55, palette.AccentColor.R, palette.AccentColor.G, palette.AccentColor.B)) : palette.CardBrush,
                BorderBrush = accent ? palette.AccentBrush : palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(12, 8, 12, 8),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            var stack = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            if (!string.IsNullOrEmpty(iconGlyph))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = iconGlyph,
                    FontFamily = IconFont,
                    FontSize = 14,
                    Foreground = accent ? palette.AccentBrush : palette.TextPrimaryBrush,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 0, 6, 0)
                });
            }

            if (!string.IsNullOrEmpty(text))
            {
                stack.Children.Add(new TextBlock
                {
                    Text = text,
                    FontFamily = PersianFont,
                    FontSize = 12.5,
                    FontWeight = FontWeights.Medium,
                    Foreground = palette.TextPrimaryBrush,
                    VerticalAlignment = VerticalAlignment.Center
                });
            }

            border.Child = stack;

            border.MouseEnter += (s, e) =>
            {
                border.Background = accent
                    ? new SolidColorBrush(Color.FromArgb(85, palette.AccentColor.R, palette.AccentColor.G, palette.AccentColor.B))
                    : palette.CardHoverBrush;
            };
            border.MouseLeave += (s, e) =>
            {
                border.Background = accent
                    ? new SolidColorBrush(Color.FromArgb(55, palette.AccentColor.R, palette.AccentColor.G, palette.AccentColor.B))
                    : palette.CardBrush;
            };
            border.MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                if (onClick != null) onClick();
            };

            return border;
        }
    }
}
