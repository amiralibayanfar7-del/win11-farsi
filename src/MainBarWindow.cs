using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Win11Farsi
{
    public class MainBarWindow : Window
    {
        private AppConfig _config;
        private ThemePalette _palette;
        private Border _barBorder;
        private TextBlock _pillClockText;
        private TextBlock _pillDateText;
        private TextBlock _pillWeatherText;
        private TextBlock _cpuText;
        private TextBlock _ramText;
        private TextBlock _netText;
        private TextBlock _batText;
        private Border _batChip;

        private StartPanelWindow _startPanel;
        private HomePanelWindow _homePanel;
        private QuickSettingsWindow _quickSettings;
        private WallpaperWindow _wallpaperWindow;
        private WeatherInfo _weatherInfo = new WeatherInfo();

        private DispatcherTimer _uiTimer;
        private DispatcherTimer _weatherTimer;
        private System.Windows.Forms.NotifyIcon _trayIcon;

        public MainBarWindow(bool smokeTest = false)
        {
            _config = ConfigStore.Load();
            _palette = ThemePalette.Get(_config.Theme);

            Title = "ویندوز ۱۱ فارسی";
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;
            FlowDirection = FlowDirection.RightToLeft;
            Height = 54;
            Width = Math.Min(1080, SystemParameters.WorkArea.Width - 32);

            BuildBarUi();
            PositionBar();

            SourceInitialized += (s, e) =>
            {
                Win32Interop.ApplyWindows11Style(this, _palette.IsDark, Win32Interop.DwmSystemBackdropType.TransientWindow);
            };

            Loaded += async (s, e) =>
            {
                InitPopups();
                SyncLiveWallpaper();
                if (!smokeTest)
                {
                    InitTrayIcon();
                    await RefreshWeatherAsync();
                }
                else
                {
                    await Task.Delay(300);
                    ShutdownApp();
                }
            };

            _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _uiTimer.Tick += (s, e) => UpdateLiveStats();
            _uiTimer.Start();

            _weatherTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(20) };
            _weatherTimer.Tick += async (s, e) => await RefreshWeatherAsync();
            _weatherTimer.Start();

            UpdateLiveStats();
        }

        private void PositionBar()
        {
            var wa = SystemParameters.WorkArea;
            Left = wa.Left + (wa.Width - Width) / 2.0;
            if (_config.BarPosition == "Top")
                Top = wa.Top + 8;
            else
                Top = wa.Bottom - Height - 10;
        }

        private void BuildBarUi()
        {
            _barBorder = new Border
            {
                Background = _palette.GlassBrush,
                BorderBrush = _palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(16),
                Padding = new Thickness(10, 6, 10, 6)
            };

            var rootGrid = new Grid();
            rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            rootGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var startIsland = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            var startBtn = UiFactory.CreateGlassButton("شروع", "\uE700", _palette, () =>
            {
                TogglePopup(_startPanel, Left + Width - 120);
            }, accent: true);
            startBtn.Margin = new Thickness(0, 0, 6, 0);

            var explorerBtn = CreateIconOnlyChip("\uE8B7", "فایل اکسپلورر", () => Win32Interop.Launch("explorer.exe"));
            var termBtn = CreateIconOnlyChip("\uE756", "ترمینال", () => Win32Interop.Launch("cmd.exe"));
            var settingsBtn = CreateIconOnlyChip("\uE713", "تنظیمات ویندوز", () => Win32Interop.Launch("ms-settings:"));

            startIsland.Children.Add(startBtn);
            startIsland.Children.Add(explorerBtn);
            startIsland.Children.Add(termBtn);
            startIsland.Children.Add(settingsBtn);
            Grid.SetColumn(startIsland, 0);
            rootGrid.Children.Add(startIsland);

            var pillBorder = new Border
            {
                Background = _palette.CardBrush,
                BorderBrush = _palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(14, 4, 14, 4),
                Cursor = Cursors.Hand,
                VerticalAlignment = VerticalAlignment.Center
            };
            pillBorder.MouseEnter += (s, e) => pillBorder.Background = _palette.CardHoverBrush;
            pillBorder.MouseLeave += (s, e) => pillBorder.Background = _palette.CardBrush;
            pillBorder.MouseLeftButtonUp += (s, e) =>
            {
                e.Handled = true;
                TogglePopup(_homePanel, Left + Width / 2.0);
            };

            var pillStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            _pillClockText = new TextBlock
            {
                FontFamily = UiFactory.PersianFont,
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = _palette.TextPrimaryBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            _pillDateText = new TextBlock
            {
                FontFamily = UiFactory.PersianFont,
                FontSize = 12,
                Foreground = _palette.TextSecondaryBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            _pillWeatherText = new TextBlock
            {
                Text = "☀ --°",
                FontFamily = UiFactory.PersianFont,
                FontSize = 12,
                FontWeight = FontWeights.SemiBold,
                Foreground = _palette.AccentBrush,
                VerticalAlignment = VerticalAlignment.Center
            };

            pillStack.Children.Add(_pillClockText);
            pillStack.Children.Add(_pillDateText);
            pillStack.Children.Add(_pillWeatherText);
            pillBorder.Child = pillStack;
            Grid.SetColumn(pillBorder, 1);
            rootGrid.Children.Add(pillBorder);

            var sysIsland = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            var cpuChip = CreateStatChip("پردازنده", out _cpuText, () => Win32Interop.Launch("taskmgr.exe"));
            var ramChip = CreateStatChip("حافظه", out _ramText, () => Win32Interop.Launch("taskmgr.exe"));
            var netChip = CreateStatChip("شبکه", out _netText, () => Win32Interop.Launch("ms-settings:network-status"));
            _batChip = CreateStatChip("باتری", out _batText, () => Win32Interop.Launch("ms-settings:batterysaver"));

            var qsBtn = UiFactory.CreateGlassButton("تنظیمات سریع", "\uE713", _palette, () =>
            {
                TogglePopup(_quickSettings, Left + 160);
            });

            sysIsland.Children.Add(cpuChip);
            sysIsland.Children.Add(ramChip);
            sysIsland.Children.Add(netChip);
            sysIsland.Children.Add(_batChip);
            sysIsland.Children.Add(qsBtn);
            Grid.SetColumn(sysIsland, 2);
            rootGrid.Children.Add(sysIsland);

            _barBorder.Child = rootGrid;
            Content = _barBorder;
        }

        private Border CreateIconOnlyChip(string glyph, string tooltip, Action onClick)
        {
            var b = UiFactory.CreateGlassButton("", glyph, _palette, onClick);
            b.ToolTip = tooltip;
            b.Padding = new Thickness(10, 8, 10, 8);
            b.Margin = new Thickness(0, 0, 5, 0);
            return b;
        }

        private Border CreateStatChip(string tooltip, out TextBlock valueBlock, Action onClick)
        {
            var vb = new TextBlock
            {
                Text = "...",
                FontFamily = UiFactory.PersianFont,
                FontSize = 11.5,
                Foreground = _palette.TextPrimaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            };
            valueBlock = vb;

            var b = new Border
            {
                Background = _palette.CardBrush,
                BorderBrush = _palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(9, 6, 9, 6),
                Margin = new Thickness(0, 0, 5, 0),
                Cursor = Cursors.Hand,
                ToolTip = tooltip,
                Child = vb
            };
            b.MouseEnter += (s, e) => b.Background = _palette.CardHoverBrush;
            b.MouseLeave += (s, e) => b.Background = _palette.CardBrush;
            b.MouseLeftButtonUp += (s, e) => { e.Handled = true; if (onClick != null) onClick(); };
            return b;
        }

        private void InitPopups()
        {
            _startPanel = new StartPanelWindow(_palette);
            _quickSettings = new QuickSettingsWindow(_palette);
            _homePanel = new HomePanelWindow(_palette, _config, _weatherInfo, OnConfigUpdated, ShutdownApp);
        }

        private void TogglePopup(GlassPopupWindow popup, double centerX)
        {
            if (popup == null) return;
            bool wasVisible = popup.IsVisible;
            if (_startPanel != null && _startPanel != popup) _startPanel.Hide();
            if (_homePanel != null && _homePanel != popup) _homePanel.Hide();
            if (_quickSettings != null && _quickSettings != popup) _quickSettings.Hide();

            if (wasVisible)
            {
                popup.Hide();
            }
            else
            {
                var rect = new Rect(Left, Top, Width, Height);
                popup.ShowNearBar(rect, _config.BarPosition == "Bottom", centerX);
            }
        }

        private async void OnConfigUpdated(AppConfig newCfg)
        {
            _config = newCfg;
            _palette = ThemePalette.Get(_config.Theme);

            BuildBarUi();
            PositionBar();
            Win32Interop.ApplyWindows11Style(this, _palette.IsDark, Win32Interop.DwmSystemBackdropType.TransientWindow);

            if (_startPanel != null) _startPanel.ApplyTheme(_palette);
            if (_quickSettings != null) _quickSettings.ApplyTheme(_palette);
            if (_homePanel != null) _homePanel.ApplyTheme(_palette);

            SyncLiveWallpaper();
            UpdateLiveStats();
            await RefreshWeatherAsync();
        }

        private void SyncLiveWallpaper()
        {
            if (_config.EnableLiveWallpaper)
            {
                if (_wallpaperWindow == null)
                {
                    _wallpaperWindow = new WallpaperWindow(_palette);
                    _wallpaperWindow.Show();
                }
                else
                {
                    _wallpaperWindow.UpdateTheme(_palette);
                    if (!_wallpaperWindow.IsVisible) _wallpaperWindow.Show();
                }
            }
            else
            {
                if (_wallpaperWindow != null)
                {
                    _wallpaperWindow.Close();
                    _wallpaperWindow = null;
                }
            }
        }

        private void UpdateLiveStats()
        {
            DateTime now = DateTime.Now;
            if (_pillClockText != null)
                _pillClockText.Text = PersianDateHelper.GetPersianTime(now, _config.ShowSeconds);
            if (_pillDateText != null)
                _pillDateText.Text = PersianDateHelper.GetFullPersianDate(now);

            int cpu = Win32Interop.GetCpuUsagePercent();
            if (_cpuText != null)
                _cpuText.Text = "پردازنده " + PersianDateHelper.ToPersianDigits(cpu) + "٪";

            int memPct;
            double usedGb, totalGb;
            Win32Interop.GetMemoryUsage(out memPct, out usedGb, out totalGb);
            if (_ramText != null)
                _ramText.Text = "رم " + PersianDateHelper.ToPersianDigits(memPct) + "٪";

            double dl, ul;
            bool netUp;
            Win32Interop.GetNetworkSpeed(out dl, out ul, out netUp);
            if (_netText != null)
                _netText.Text = netUp ? ("↓ " + PersianDateHelper.ToPersianDigits(dl.ToString("0.0")) + " Mb") : "قطع";

            bool hasBat, charging;
            int batPct;
            Win32Interop.GetBatteryInfo(out hasBat, out batPct, out charging);
            if (_batChip != null && _batText != null)
            {
                _batChip.Visibility = hasBat ? Visibility.Visible : Visibility.Collapsed;
                if (hasBat)
                    _batText.Text = (charging ? "⚡ " : "🔋 ") + PersianDateHelper.ToPersianDigits(batPct) + "٪";
            }
        }

        private async Task RefreshWeatherAsync()
        {
            _weatherInfo = await WeatherService.FetchAsync(_config.CityLat, _config.CityLon);
            if (_pillWeatherText != null)
            {
                _pillWeatherText.Text = _weatherInfo.IconGlyph + " " + _weatherInfo.TempText;
            }
            if (_homePanel != null) _homePanel.UpdateWeather(_weatherInfo);
        }

        private void InitTrayIcon()
        {
            try
            {
                _trayIcon = new System.Windows.Forms.NotifyIcon
                {
                    Icon = System.Drawing.SystemIcons.Application,
                    Visible = true,
                    Text = "ویندوز ۱۱ فارسی (Win11Farsi)"
                };

                var menu = new System.Windows.Forms.ContextMenuStrip();
                menu.Items.Add("نمایش / مخفی کردن نوار", null, (s, e) =>
                {
                    if (IsVisible) Hide();
                    else { Show(); Activate(); }
                });
                menu.Items.Add("اعمال پس‌زمینه ویندوز ۱۱", null, (s, e) =>
                {
                    WallpaperWindow.GenerateAndApplyStaticWallpaper(_palette);
                });
                menu.Items.Add("خروج", null, (s, e) => ShutdownApp());

                _trayIcon.ContextMenuStrip = menu;
                _trayIcon.DoubleClick += (s, e) =>
                {
                    Show();
                    Activate();
                };
            }
            catch { }
        }

        private void ShutdownApp()
        {
            try
            {
                if (_trayIcon != null)
                {
                    _trayIcon.Visible = false;
                    _trayIcon.Dispose();
                }
                if (_wallpaperWindow != null) _wallpaperWindow.Close();
                if (_startPanel != null) _startPanel.Close();
                if (_homePanel != null) _homePanel.Close();
                if (_quickSettings != null) _quickSettings.Close();
            }
            catch { }
            Application.Current.Shutdown();
        }
    }
}
