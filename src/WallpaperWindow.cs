using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Win11Farsi
{
    public class WallpaperWindow : Window
    {
        private readonly Grid _root = new Grid();
        private ThemePalette _palette;

        public WallpaperWindow(ThemePalette palette)
        {
            _palette = palette;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = false;
            ShowInTaskbar = false;
            ResizeMode = ResizeMode.NoResize;
            Left = SystemParameters.VirtualScreenLeft;
            Top = SystemParameters.VirtualScreenTop;
            Width = SystemParameters.VirtualScreenWidth;
            Height = SystemParameters.VirtualScreenHeight;

            Content = _root;
            BuildScene();

            Loaded += (s, e) =>
            {
                Win32Interop.AttachToDesktopWorkerW(this);
            };
        }

        public void UpdateTheme(ThemePalette palette)
        {
            _palette = palette;
            BuildScene();
        }

        private void BuildScene()
        {
            _root.Children.Clear();
            var bg = new LinearGradientBrush(_palette.BgBase1, _palette.BgBase2, new Point(0, 0), new Point(1, 1));
            _root.Background = bg;

            var canvas = new Canvas
            {
                Width = Width > 0 ? Width : 1920,
                Height = Height > 0 ? Height : 1080,
                ClipToBounds = true
            };

            double w = canvas.Width;
            double h = canvas.Height;

            var orb1 = CreateBloomOrb(w * 0.55, w * 0.55, _palette.Bloom1, _palette.Bloom2);
            Canvas.SetLeft(orb1, w * 0.22);
            Canvas.SetTop(orb1, h * 0.12);
            canvas.Children.Add(orb1);

            var orb2 = CreateBloomOrb(w * 0.42, w * 0.42, _palette.Bloom2, _palette.Bloom3);
            Canvas.SetLeft(orb2, w * 0.45);
            Canvas.SetTop(orb2, h * 0.28);
            canvas.Children.Add(orb2);

            var orb3 = CreateBloomOrb(w * 0.34, w * 0.34, _palette.Bloom3, _palette.Bloom1);
            Canvas.SetLeft(orb3, w * 0.15);
            Canvas.SetTop(orb3, h * 0.35);
            canvas.Children.Add(orb3);

            AnimateOrb(orb1, 0, 35, 0, -25, 16);
            AnimateOrb(orb2, 0, -40, 0, 30, 20);
            AnimateOrb(orb3, 0, 28, 0, 24, 14);

            _root.Children.Add(canvas);
        }

        private static Ellipse CreateBloomOrb(double width, double height, Color c1, Color c2)
        {
            var brush = new RadialGradientBrush
            {
                GradientOrigin = new Point(0.35, 0.35),
                Center = new Point(0.5, 0.5),
                RadiusX = 0.5,
                RadiusY = 0.5
            };
            brush.GradientStops.Add(new GradientStop(c1, 0.0));
            brush.GradientStops.Add(new GradientStop(c2, 0.55));
            brush.GradientStops.Add(new GradientStop(Color.FromArgb(0, c2.R, c2.G, c2.B), 1.0));

            return new Ellipse
            {
                Width = width,
                Height = height,
                Fill = brush,
                RenderTransform = new TranslateTransform()
            };
        }

        private static void AnimateOrb(UIElement el, double fromX, double toX, double fromY, double toY, double seconds)
        {
            var tt = el.RenderTransform as TranslateTransform;
            if (tt == null) return;

            var ax = new DoubleAnimation(fromX, toX, TimeSpan.FromSeconds(seconds))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };
            var ay = new DoubleAnimation(fromY, toY, TimeSpan.FromSeconds(seconds * 1.25))
            {
                AutoReverse = true,
                RepeatBehavior = RepeatBehavior.Forever,
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut }
            };

            tt.BeginAnimation(TranslateTransform.XProperty, ax);
            tt.BeginAnimation(TranslateTransform.YProperty, ay);
        }

        public static string GenerateAndApplyStaticWallpaper(ThemePalette palette)
        {
            int w = (int)Math.Max(1920, SystemParameters.PrimaryScreenWidth);
            int h = (int)Math.Max(1080, SystemParameters.PrimaryScreenHeight);

            var grid = new Grid { Width = w, Height = h };
            grid.Background = new LinearGradientBrush(palette.BgBase1, palette.BgBase2, new Point(0, 0), new Point(1, 1));

            var canvas = new Canvas { Width = w, Height = h };
            var o1 = CreateBloomOrb(w * 0.55, w * 0.55, palette.Bloom1, palette.Bloom2);
            Canvas.SetLeft(o1, w * 0.22);
            Canvas.SetTop(o1, h * 0.10);
            canvas.Children.Add(o1);

            var o2 = CreateBloomOrb(w * 0.42, w * 0.42, palette.Bloom2, palette.Bloom3);
            Canvas.SetLeft(o2, w * 0.44);
            Canvas.SetTop(o2, h * 0.26);
            canvas.Children.Add(o2);

            var o3 = CreateBloomOrb(w * 0.34, w * 0.34, palette.Bloom3, palette.Bloom1);
            Canvas.SetLeft(o3, w * 0.16);
            Canvas.SetTop(o3, h * 0.34);
            canvas.Children.Add(o3);

            grid.Children.Add(canvas);
            grid.Measure(new Size(w, h));
            grid.Arrange(new Rect(0, 0, w, h));
            grid.UpdateLayout();

            var rtb = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(grid);

            string folder = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Win11Farsi");
            Directory.CreateDirectory(folder);
            string outPath = System.IO.Path.Combine(folder, string.Format("wallpaper_{0}.png", palette.Key));

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));
            using (var fs = new FileStream(outPath, FileMode.Create, FileAccess.Write))
            {
                encoder.Save(fs);
            }

            Win32Interop.SetWallpaperFile(outPath);
            return outPath;
        }
    }
}
