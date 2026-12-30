using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace Win11Farsi
{
    public class AppShortcut
    {
        public string Title { get; set; }
        public string Keywords { get; set; }
        public string Icon { get; set; }
        public string Target { get; set; }
        public string Args { get; set; }
    }

    public abstract class GlassPopupWindow : Window
    {
        protected Border RootBorder;
        protected ThemePalette Palette;

        protected GlassPopupWindow(ThemePalette palette, double width, double height)
        {
            Palette = palette;
            Width = width;
            Height = height;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ShowInTaskbar = false;
            Topmost = true;
            ResizeMode = ResizeMode.NoResize;
            FlowDirection = FlowDirection.RightToLeft;

            RootBorder = new Border
            {
                Background = Palette.GlassBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(14),
                Padding = new Thickness(16)
            };

            Content = RootBorder;

            SourceInitialized += (s, e) =>
            {
                Win32Interop.ApplyWindows11Style(this, Palette.IsDark, Win32Interop.DwmSystemBackdropType.TransientWindow);
            };

            Deactivated += (s, e) =>
            {
                Hide();
            };

            KeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape) Hide();
            };
        }

        public virtual void ApplyTheme(ThemePalette palette)
        {
            Palette = palette;
            RootBorder.Background = Palette.GlassBrush;
            RootBorder.BorderBrush = Palette.BorderBrush;
            if (IsLoaded)
            {
                Win32Interop.ApplyWindows11Style(this, Palette.IsDark, Win32Interop.DwmSystemBackdropType.TransientWindow);
            }
        }

        public void ShowNearBar(Rect barRect, bool barAtBottom, double centerX)
        {
            double left = centerX - (Width / 2.0);
            double minLeft = SystemParameters.WorkArea.Left + 12;
            double maxLeft = SystemParameters.WorkArea.Right - Width - 12;
            Left = Math.Max(minLeft, Math.Min(maxLeft, left));

            if (barAtBottom)
                Top = barRect.Top - Height - 10;
            else
                Top = barRect.Bottom + 10;

            Show();
            Activate();
        }
    }

    public class StartPanelWindow : GlassPopupWindow
    {
        private readonly List<AppShortcut> _apps;
        private TextBox _searchBox;
        private WrapPanel _appsGrid;

        public StartPanelWindow(ThemePalette palette) : base(palette, 540, 500)
        {
            _apps = new List<AppShortcut>
            {
                new AppShortcut { Title = "فایل اکسپلورر", Keywords = "explorer files پوشه فایل", Icon = "\uE8B7", Target = "explorer.exe" },
                new AppShortcut { Title = "تنظیمات ویندوز", Keywords = "settings کنترل تنظیمات", Icon = "\uE713", Target = "ms-settings:" },
                new AppShortcut { Title = "ترمینال", Keywords = "terminal cmd powershell خط فرمان", Icon = "\uE756", Target = "cmd.exe" },
                new AppShortcut { Title = "مرورگر اج", Keywords = "edge browser اینترنت مرورگر", Icon = "\uE774", Target = "msedge.exe" },
                new AppShortcut { Title = "ماشین‌حساب", Keywords = "calc calculator ماشین حساب", Icon = "\uE8EF", Target = "calc.exe" },
                new AppShortcut { Title = "نوت‌پد", Keywords = "notepad یادداشت متن", Icon = "\uE70B", Target = "notepad.exe" },
                new AppShortcut { Title = "مدیریت وظایف", Keywords = "taskmgr task manager تسک منیجر", Icon = "\uE9D9", Target = "taskmgr.exe" },
                new AppShortcut { Title = "کنترل پنل", Keywords = "control panel کنترل پنل", Icon = "\uE90F", Target = "control.exe" },
                new AppShortcut { Title = "اسکرین‌شات", Keywords = "snip screenshot عکس صفحه", Icon = "\uE722", Target = "ms-screenclip:" },
                new AppShortcut { Title = "اطلاعات سیستم", Keywords = "msinfo32 system اطلاعات سخت افزار", Icon = "\uE946", Target = "msinfo32.exe" },
                new AppShortcut { Title = "تنظیمات شبکه", Keywords = "wifi network اینترنت شبکه", Icon = "\uE701", Target = "ms-settings:network-status" },
                new AppShortcut { Title = "به‌روزرسانی ویندوز", Keywords = "update آپدیت ویندوز", Icon = "\uE895", Target = "ms-settings:windowsupdate" }
            };

            BuildUi();
        }

        public override void ApplyTheme(ThemePalette palette)
        {
            base.ApplyTheme(palette);
            BuildUi();
        }

        private void BuildUi()
        {
            var main = new Grid();
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var searchBorder = new Border
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(20),
                Padding = new Thickness(14, 8, 14, 8),
                Margin = new Thickness(0, 0, 0, 14)
            };
            var searchGrid = new Grid();
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            searchGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var searchIcon = new TextBlock
            {
                Text = "\uE721",
                FontFamily = UiFactory.IconFont,
                FontSize = 14,
                Foreground = Palette.TextSecondaryBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            Grid.SetColumn(searchIcon, 0);

            _searchBox = new TextBox
            {
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = Palette.TextPrimaryBrush,
                CaretBrush = Palette.AccentBrush,
                FontFamily = UiFactory.PersianFont,
                FontSize = 13.5,
                VerticalAlignment = VerticalAlignment.Center
            };
            _searchBox.TextChanged += (s, e) => RefreshApps(_searchBox.Text);
            _searchBox.KeyDown += (s, e) =>
            {
                if (e.Key == Key.Enter)
                {
                    var match = GetFilteredApps(_searchBox.Text).FirstOrDefault();
                    if (match != null)
                    {
                        Win32Interop.Launch(match.Target, match.Args ?? "");
                        Hide();
                    }
                }
            };
            Grid.SetColumn(_searchBox, 1);

            searchGrid.Children.Add(searchIcon);
            searchGrid.Children.Add(_searchBox);
            searchBorder.Child = searchGrid;
            Grid.SetRow(searchBorder, 0);
            main.Children.Add(searchBorder);

            var title = new TextBlock
            {
                Text = "برنامه‌ها و ابزارهای ویندوز ۱۱",
                FontFamily = UiFactory.PersianFont,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextSecondaryBrush,
                Margin = new Thickness(4, 0, 4, 10)
            };
            Grid.SetRow(title, 1);
            main.Children.Add(title);

            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            _appsGrid = new WrapPanel { Orientation = Orientation.Horizontal };
            scroll.Content = _appsGrid;
            Grid.SetRow(scroll, 2);
            main.Children.Add(scroll);

            RefreshApps("");

            var foldersPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 12, 0, 12)
            };
            AddFolderChip(foldersPanel, "دانلودها", Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads");
            AddFolderChip(foldersPanel, "اسناد", Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
            AddFolderChip(foldersPanel, "تصاویر", Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
            AddFolderChip(foldersPanel, "دسکتاپ", Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
            Grid.SetRow(foldersPanel, 3);
            main.Children.Add(foldersPanel);

            var footerBorder = new Border
            {
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(0, 1, 0, 0),
                Padding = new Thickness(0, 10, 0, 0)
            };
            var footer = new Grid();
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var userLabel = new TextBlock
            {
                Text = "کاربر: " + Environment.UserName,
                FontFamily = UiFactory.PersianFont,
                FontSize = 12.5,
                Foreground = Palette.TextSecondaryBrush,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(userLabel, 0);

            var powerRow = new StackPanel { Orientation = Orientation.Horizontal };
            var lockBtn = UiFactory.CreateGlassButton("قفل", "\uE72E", Palette, () => { Hide(); Win32Interop.LockScreen(); });
            lockBtn.Margin = new Thickness(0, 0, 6, 0);
            var sleepBtn = UiFactory.CreateGlassButton("خواب", "\uE708", Palette, () => { Hide(); Win32Interop.Launch("rundll32.exe", "powrprof.dll,SetSuspendState 0,1,0"); });
            sleepBtn.Margin = new Thickness(0, 0, 6, 0);
            var restartBtn = UiFactory.CreateGlassButton("راه‌اندازی مجدد", "\uE777", Palette, () =>
            {
                if (MessageBox.Show("آیا مطمئن هستید که می‌خواهید سیستم را راه‌اندازی مجدد کنید؟", "راه‌اندازی مجدد", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    Win32Interop.Launch("shutdown.exe", "/r /t 0");
            });
            restartBtn.Margin = new Thickness(0, 0, 6, 0);
            var shutdownBtn = UiFactory.CreateGlassButton("خاموش", "\uE7E8", Palette, () =>
            {
                if (MessageBox.Show("آیا مطمئن هستید که می‌خواهید سیستم را خاموش کنید؟", "خاموش کردن", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                    Win32Interop.Launch("shutdown.exe", "/s /t 0");
            }, accent: true);

            powerRow.Children.Add(lockBtn);
            powerRow.Children.Add(sleepBtn);
            powerRow.Children.Add(restartBtn);
            powerRow.Children.Add(shutdownBtn);
            Grid.SetColumn(powerRow, 1);

            footer.Children.Add(userLabel);
            footer.Children.Add(powerRow);
            footerBorder.Child = footer;
            Grid.SetRow(footerBorder, 4);
            main.Children.Add(footerBorder);

            RootBorder.Child = main;
        }

        private void AddFolderChip(Panel parent, string name, string path)
        {
            var btn = UiFactory.CreateGlassButton(name, "\uE8B7", Palette, () =>
            {
                Win32Interop.Launch("explorer.exe", "\"" + path + "\"");
                Hide();
            });
            btn.Margin = new Thickness(0, 0, 8, 0);
            parent.Children.Add(btn);
        }

        private IEnumerable<AppShortcut> GetFilteredApps(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return _apps;
            string q = query.Trim().ToLowerInvariant();
            return _apps.Where(a => a.Title.ToLowerInvariant().Contains(q) || a.Keywords.ToLowerInvariant().Contains(q));
        }

        private void RefreshApps(string query)
        {
            if (_appsGrid == null) return;
            _appsGrid.Children.Clear();

            foreach (var app in GetFilteredApps(query))
            {
                var tile = new Border
                {
                    Width = 116,
                    Height = 84,
                    Margin = new Thickness(4),
                    Background = Palette.CardBrush,
                    BorderBrush = Palette.BorderBrush,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(10),
                    Cursor = Cursors.Hand,
                    Padding = new Thickness(8)
                };

                var sp = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                sp.Children.Add(new TextBlock
                {
                    Text = app.Icon,
                    FontFamily = UiFactory.IconFont,
                    FontSize = 24,
                    Foreground = Palette.AccentBrush,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 0, 0, 6)
                });
                sp.Children.Add(new TextBlock
                {
                    Text = app.Title,
                    FontFamily = UiFactory.PersianFont,
                    FontSize = 11.5,
                    Foreground = Palette.TextPrimaryBrush,
                    TextAlignment = TextAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis
                });

                tile.Child = sp;
                tile.MouseEnter += (s, e) => tile.Background = Palette.CardHoverBrush;
                tile.MouseLeave += (s, e) => tile.Background = Palette.CardBrush;
                tile.MouseLeftButtonUp += (s, e) =>
                {
                    e.Handled = true;
                    Win32Interop.Launch(app.Target, app.Args ?? "");
                    Hide();
                };

                _appsGrid.Children.Add(tile);
            }
        }
    }

    public class QuickSettingsWindow : GlassPopupWindow
    {
        public QuickSettingsWindow(ThemePalette palette) : base(palette, 340, 320)
        {
            BuildUi();
        }

        public override void ApplyTheme(ThemePalette palette)
        {
            base.ApplyTheme(palette);
            BuildUi();
        }

        private void BuildUi()
        {
            var stack = new StackPanel();
            stack.Children.Add(new TextBlock
            {
                Text = "تنظیمات سریع ویندوز ۱۱",
                FontFamily = UiFactory.PersianFont,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextPrimaryBrush,
                Margin = new Thickness(0, 0, 0, 12)
            });

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            for (int r = 0; r < 3; r++)
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            AddTile(grid, 0, 0, "وای‌فای", "\uE701", () => Win32Interop.Launch("ms-settings:network-wifi"));
            AddTile(grid, 0, 1, "بلوتوث", "\uE702", () => Win32Interop.Launch("ms-settings:bluetooth"));
            AddTile(grid, 1, 0, "تم تاریک / روشن", "\uE793", () =>
            {
                bool isDark = Win32Interop.IsWindowsDarkMode();
                Win32Interop.SetWindowsTheme(!isDark);
            });
            AddTile(grid, 1, 1, "نور شب (Night Light)", "\uE708", () => Win32Interop.Launch("ms-settings:nightlight"));
            AddTile(grid, 2, 0, "اسکرین‌شات", "\uE722", () => { Hide(); Win32Interop.TriggerScreenshot(); });
            AddTile(grid, 2, 1, "تنظیمات نمایشگر", "\uE7F4", () => Win32Interop.Launch("ms-settings:display"));

            stack.Children.Add(grid);

            var soundCard = new Border
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 12, 0, 0)
            };
            var soundRow = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            var lbl = new TextBlock
            {
                Text = "کنترل صدا:",
                FontFamily = UiFactory.PersianFont,
                FontSize = 12.5,
                Foreground = Palette.TextSecondaryBrush,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            };
            var volDown = UiFactory.CreateGlassButton("کاهش", "\uE993", Palette, () => Win32Interop.VolumeDown());
            volDown.Margin = new Thickness(0, 0, 6, 0);
            var volMute = UiFactory.CreateGlassButton("بی‌صدا", "\uE74F", Palette, () => Win32Interop.ToggleVolumeMute());
            volMute.Margin = new Thickness(0, 0, 6, 0);
            var volUp = UiFactory.CreateGlassButton("افزایش", "\uE995", Palette, () => Win32Interop.VolumeUp());

            soundRow.Children.Add(lbl);
            soundRow.Children.Add(volDown);
            soundRow.Children.Add(volMute);
            soundRow.Children.Add(volUp);
            soundCard.Child = soundRow;
            stack.Children.Add(soundCard);

            RootBorder.Child = stack;
        }

        private void AddTile(Grid grid, int row, int col, string title, string icon, Action action)
        {
            var btn = UiFactory.CreateGlassButton(title, icon, Palette, action);
            btn.Margin = new Thickness(4);
            btn.Height = 48;
            Grid.SetRow(btn, row);
            Grid.SetColumn(btn, col);
            grid.Children.Add(btn);
        }
    }

    public class HomePanelWindow : GlassPopupWindow
    {
        private readonly AppConfig _config;
        private readonly Action<AppConfig> _onConfigChanged;
        private readonly Action _onExitRequested;
        private int _activeTab = 0;
        private int _calYear, _calMonth;
        private WeatherInfo _weather;
        private DispatcherTimer _timerTicker;
        private int _timerSecondsLeft = 25 * 60;
        private bool _timerRunning = false;
        private ContentControl _tabContent;
        private TextBlock _timerDisplay;

        public HomePanelWindow(ThemePalette palette, AppConfig config, WeatherInfo initialWeather, Action<AppConfig> onConfigChanged, Action onExitRequested)
            : base(palette, 480, 520)
        {
            _config = config;
            _weather = initialWeather ?? new WeatherInfo();
            _onConfigChanged = onConfigChanged;
            _onExitRequested = onExitRequested;

            int d;
            PersianDateHelper.GetYearMonthDay(DateTime.Now, out _calYear, out _calMonth, out d);

            _timerTicker = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timerTicker.Tick += (s, e) =>
            {
                if (_timerRunning && _timerSecondsLeft > 0)
                {
                    _timerSecondsLeft--;
                    if (_timerDisplay != null) _timerDisplay.Text = FormatTimer(_timerSecondsLeft);
                    if (_timerSecondsLeft == 0)
                    {
                        _timerRunning = false;
                        System.Media.SystemSounds.Exclamation.Play();
                    }
                }
            };
            _timerTicker.Start();

            BuildUi();
        }

        public void UpdateWeather(WeatherInfo info)
        {
            _weather = info;
            if (_activeTab == 2) RenderActiveTab();
        }

        public override void ApplyTheme(ThemePalette palette)
        {
            base.ApplyTheme(palette);
            BuildUi();
        }

        private void BuildUi()
        {
            var main = new Grid();
            main.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            main.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            var tabsRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 0, 0, 12) };
            AddTabButton(tabsRow, 0, "تقویم و کارها", "\uE787");
            AddTabButton(tabsRow, 1, "تایمر", "\uE916");
            AddTabButton(tabsRow, 2, "آب‌وهوا", "\uE753");
            AddTabButton(tabsRow, 3, "پس‌زمینه و تنظیمات", "\uE713");
            Grid.SetRow(tabsRow, 0);
            main.Children.Add(tabsRow);

            _tabContent = new ContentControl();
            Grid.SetRow(_tabContent, 1);
            main.Children.Add(_tabContent);

            RootBorder.Child = main;
            RenderActiveTab();
        }

        private void AddTabButton(Panel parent, int idx, string title, string icon)
        {
            var btn = UiFactory.CreateGlassButton(title, icon, Palette, () =>
            {
                _activeTab = idx;
                BuildUi();
            }, accent: _activeTab == idx);
            btn.Margin = new Thickness(0, 0, 6, 0);
            parent.Children.Add(btn);
        }

        private void RenderActiveTab()
        {
            if (_tabContent == null) return;
            switch (_activeTab)
            {
                case 0: _tabContent.Content = BuildCalendarAndTodoTab(); break;
                case 1: _tabContent.Content = BuildTimerTab(); break;
                case 2: _tabContent.Content = BuildWeatherTab(); break;
                case 3: _tabContent.Content = BuildSettingsTab(); break;
            }
        }

        private UIElement BuildCalendarAndTodoTab()
        {
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stack = new StackPanel();

            var calCard = new Border
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 12)
            };

            var calStack = new StackPanel();
            var header = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var prevBtn = UiFactory.CreateGlassButton("", "\uE76B", Palette, () =>
            {
                _calMonth--;
                if (_calMonth < 1) { _calMonth = 12; _calYear--; }
                RenderActiveTab();
            });
            Grid.SetColumn(prevBtn, 0);

            var monthTitle = new TextBlock
            {
                Text = PersianDateHelper.GetMonthName(_calMonth) + " " + PersianDateHelper.ToPersianDigits(_calYear),
                FontFamily = UiFactory.PersianFont,
                FontSize = 14,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextPrimaryBrush,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(monthTitle, 1);

            var nextBtn = UiFactory.CreateGlassButton("", "\uE76C", Palette, () =>
            {
                _calMonth++;
                if (_calMonth > 12) { _calMonth = 1; _calYear++; }
                RenderActiveTab();
            });
            Grid.SetColumn(nextBtn, 2);

            header.Children.Add(prevBtn);
            header.Children.Add(monthTitle);
            header.Children.Add(nextBtn);
            calStack.Children.Add(header);

            var daysGrid = new Grid();
            for (int c = 0; c < 7; c++) daysGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            string[] shortDays = { "ش", "ی", "د", "س", "چ", "پ", "ج" };
            daysGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int c = 0; c < 7; c++)
            {
                var dh = new TextBlock
                {
                    Text = shortDays[c],
                    FontFamily = UiFactory.PersianFont,
                    FontSize = 11.5,
                    Foreground = Palette.TextSecondaryBrush,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 2, 0, 6)
                };
                Grid.SetRow(dh, 0);
                Grid.SetColumn(dh, c);
                daysGrid.Children.Add(dh);
            }

            int todayY, todayM, todayD;
            PersianDateHelper.GetYearMonthDay(DateTime.Now, out todayY, out todayM, out todayD);
            int daysInMonth = PersianDateHelper.GetDaysInMonth(_calYear, _calMonth);
            int offset = PersianDateHelper.GetFirstDayOfWeekOffset(_calYear, _calMonth);
            int totalCells = offset + daysInMonth;
            int rows = (int)Math.Ceiling(totalCells / 7.0);

            for (int r = 1; r <= rows; r++)
                daysGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            for (int day = 1; day <= daysInMonth; day++)
            {
                int idx = offset + day - 1;
                int r = (idx / 7) + 1;
                int c = idx % 7;
                bool isToday = (_calYear == todayY && _calMonth == todayM && day == todayD);

                var cell = new Border
                {
                    Background = isToday ? Palette.AccentBrush : Brushes.Transparent,
                    CornerRadius = new CornerRadius(8),
                    Margin = new Thickness(2),
                    Padding = new Thickness(0, 4, 0, 4)
                };
                cell.Child = new TextBlock
                {
                    Text = PersianDateHelper.ToPersianDigits(day),
                    FontFamily = UiFactory.PersianFont,
                    FontSize = 12,
                    FontWeight = isToday ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = isToday ? (Palette.IsDark ? Brushes.Black : Brushes.White) : Palette.TextPrimaryBrush,
                    HorizontalAlignment = HorizontalAlignment.Center
                };
                Grid.SetRow(cell, r);
                Grid.SetColumn(cell, c);
                daysGrid.Children.Add(cell);
            }

            calStack.Children.Add(daysGrid);
            calCard.Child = calStack;
            stack.Children.Add(calCard);

            var todoTitle = new TextBlock
            {
                Text = "کارهای روزانه",
                FontFamily = UiFactory.PersianFont,
                FontSize = 13.5,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextPrimaryBrush,
                Margin = new Thickness(2, 0, 2, 8)
            };
            stack.Children.Add(todoTitle);

            var addGrid = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            addGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            addGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var inputBox = new TextBox
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                Foreground = Palette.TextPrimaryBrush,
                CaretBrush = Palette.AccentBrush,
                FontFamily = UiFactory.PersianFont,
                FontSize = 12.5,
                Padding = new Thickness(10, 6, 10, 6)
            };
            Grid.SetColumn(inputBox, 0);

            var addBtn = UiFactory.CreateGlassButton("افزودن", "\uE710", Palette, () =>
            {
                if (!string.IsNullOrWhiteSpace(inputBox.Text))
                {
                    _config.Todos.Add(new TodoItem { Id = Guid.NewGuid().ToString("N"), Text = inputBox.Text.Trim(), Done = false });
                    ConfigStore.Save(_config);
                    RenderActiveTab();
                }
            }, accent: true);
            addBtn.Margin = new Thickness(6, 0, 0, 0);
            Grid.SetColumn(addBtn, 1);

            addGrid.Children.Add(inputBox);
            addGrid.Children.Add(addBtn);
            stack.Children.Add(addGrid);

            foreach (var item in _config.Todos.ToList())
            {
                var row = new Border
                {
                    Background = Palette.CardBrush,
                    BorderBrush = Palette.BorderBrush,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 6, 10, 6),
                    Margin = new Thickness(0, 0, 0, 6)
                };
                var rg = new Grid();
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                rg.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                var cb = new CheckBox
                {
                    Content = item.Text,
                    IsChecked = item.Done,
                    Foreground = item.Done ? Palette.TextSecondaryBrush : Palette.TextPrimaryBrush,
                    FontFamily = UiFactory.PersianFont,
                    FontSize = 12.5,
                    VerticalAlignment = VerticalAlignment.Center
                };
                cb.Checked += (s, e) => { item.Done = true; ConfigStore.Save(_config); RenderActiveTab(); };
                cb.Unchecked += (s, e) => { item.Done = false; ConfigStore.Save(_config); RenderActiveTab(); };
                Grid.SetColumn(cb, 0);

                var delBtn = UiFactory.CreateGlassButton("", "\uE74D", Palette, () =>
                {
                    _config.Todos.Remove(item);
                    ConfigStore.Save(_config);
                    RenderActiveTab();
                });
                delBtn.Padding = new Thickness(6, 4, 6, 4);
                Grid.SetColumn(delBtn, 1);

                rg.Children.Add(cb);
                rg.Children.Add(delBtn);
                row.Child = rg;
                stack.Children.Add(row);
            }

            scroll.Content = stack;
            return scroll;
        }

        private UIElement BuildTimerTab()
        {
            var stack = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };

            _timerDisplay = new TextBlock
            {
                Text = FormatTimer(_timerSecondsLeft),
                FontFamily = UiFactory.PersianFont,
                FontSize = 52,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.TextPrimaryBrush,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 20)
            };
            stack.Children.Add(_timerDisplay);

            var controls = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 16) };
            var startPause = UiFactory.CreateGlassButton(_timerRunning ? "توقف" : "شروع", _timerRunning ? "\uE769" : "\uE768", Palette, () =>
            {
                _timerRunning = !_timerRunning;
                RenderActiveTab();
            }, accent: true);
            startPause.Margin = new Thickness(0, 0, 8, 0);

            var reset = UiFactory.CreateGlassButton("بازنشانی", "\uE72C", Palette, () =>
            {
                _timerRunning = false;
                _timerSecondsLeft = 25 * 60;
                RenderActiveTab();
            });
            controls.Children.Add(startPause);
            controls.Children.Add(reset);
            stack.Children.Add(controls);

            var presets = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center };
            AddPreset(presets, "۵ دقیقه", 5);
            AddPreset(presets, "۱۵ دقیقه", 15);
            AddPreset(presets, "۲۵ دقیقه (تمرکز)", 25);
            stack.Children.Add(presets);

            return stack;
        }

        private void AddPreset(Panel p, string label, int mins)
        {
            var b = UiFactory.CreateGlassButton(label, "", Palette, () =>
            {
                _timerRunning = false;
                _timerSecondsLeft = mins * 60;
                RenderActiveTab();
            });
            b.Margin = new Thickness(0, 0, 6, 0);
            p.Children.Add(b);
        }

        private static string FormatTimer(int totalSec)
        {
            int m = totalSec / 60;
            int s = totalSec % 60;
            return PersianDateHelper.ToPersianDigits(m.ToString("D2") + ":" + s.ToString("D2"));
        }

        private UIElement BuildWeatherTab()
        {
            var stack = new StackPanel();
            var card = new Border
            {
                Background = Palette.CardBrush,
                BorderBrush = Palette.BorderBrush,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(16),
                Margin = new Thickness(0, 0, 0, 14)
            };

            var infoStack = new StackPanel();
            infoStack.Children.Add(new TextBlock
            {
                Text = _config.CityName,
                FontFamily = UiFactory.PersianFont,
                FontSize = 18,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextPrimaryBrush
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = (_weather != null ? _weather.IconGlyph : "☀") + "  " + (_weather != null ? _weather.TempText : "--°"),
                FontFamily = UiFactory.PersianFont,
                FontSize = 42,
                FontWeight = FontWeights.Bold,
                Foreground = Palette.AccentBrush,
                Margin = new Thickness(0, 6, 0, 4)
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = _weather != null ? _weather.Condition : "",
                FontFamily = UiFactory.PersianFont,
                FontSize = 14,
                Foreground = Palette.TextPrimaryBrush
            });
            infoStack.Children.Add(new TextBlock
            {
                Text = (_weather != null ? _weather.HumidityText : "") + "   |   " + (_weather != null ? _weather.WindText : ""),
                FontFamily = UiFactory.PersianFont,
                FontSize = 12,
                Foreground = Palette.TextSecondaryBrush,
                Margin = new Thickness(0, 6, 0, 0)
            });

            card.Child = infoStack;
            stack.Children.Add(card);

            stack.Children.Add(new TextBlock
            {
                Text = "انتخاب شهر:",
                FontFamily = UiFactory.PersianFont,
                FontSize = 13,
                Foreground = Palette.TextSecondaryBrush,
                Margin = new Thickness(0, 0, 0, 8)
            });

            var wrap = new WrapPanel();
            foreach (var city in WeatherService.Cities)
            {
                var btn = UiFactory.CreateGlassButton(city.Key, "", Palette, () =>
                {
                    _config.CityName = city.Key;
                    _config.CityLat = city.Value.Item1;
                    _config.CityLon = city.Value.Item2;
                    ConfigStore.Save(_config);
                    if (_onConfigChanged != null) _onConfigChanged(_config);
                }, accent: _config.CityName == city.Key);
                btn.Margin = new Thickness(0, 0, 6, 6);
                wrap.Children.Add(btn);
            }
            stack.Children.Add(wrap);

            return stack;
        }

        private UIElement BuildSettingsTab()
        {
            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            var stack = new StackPanel();

            stack.Children.Add(new TextBlock
            {
                Text = "تم و ظاهر ویندوز ۱۱:",
                FontFamily = UiFactory.PersianFont,
                FontSize = 13,
                FontWeight = FontWeights.SemiBold,
                Foreground = Palette.TextPrimaryBrush,
                Margin = new Thickness(0, 0, 0, 8)
            });

            var themeWrap = new WrapPanel { Margin = new Thickness(0, 0, 0, 14) };
            string[] themeKeys = { "BloomBlue", "AuroraPurple", "EmeraldNight", "WarmSunset", "LightGlass" };
            foreach (var k in themeKeys)
            {
                var tp = ThemePalette.Get(k);
                var btn = UiFactory.CreateGlassButton(tp.DisplayName, "", Palette, () =>
                {
                    _config.Theme = k;
                    ConfigStore.Save(_config);
                    if (_onConfigChanged != null) _onConfigChanged(_config);
                }, accent: _config.Theme == k);
                btn.Margin = new Thickness(0, 0, 6, 6);
                themeWrap.Children.Add(btn);
            }
            stack.Children.Add(themeWrap);

            var wpBtn = UiFactory.CreateGlassButton("اعمال پس‌زمینه ویندوز ۱۱ روی دسکتاپ", "\uEB9F", Palette, () =>
            {
                WallpaperWindow.GenerateAndApplyStaticWallpaper(Palette);
                MessageBox.Show("پس‌زمینه باکیفیت ویندوز ۱۱ با تم فعلی روی دسکتاپ شما تنظیم شد!", "انجام شد", MessageBoxButton.OK, MessageBoxImage.Information);
            }, accent: true);
            wpBtn.Margin = new Thickness(0, 0, 0, 8);
            stack.Children.Add(wpBtn);

            var liveWpBtn = UiFactory.CreateGlassButton(
                _config.EnableLiveWallpaper ? "پس‌زمینه زنده انیمیشنی: روشن" : "پس‌زمینه زنده انیمیشنی: خاموش",
                "\uE7F4",
                Palette,
                () =>
                {
                    _config.EnableLiveWallpaper = !_config.EnableLiveWallpaper;
                    ConfigStore.Save(_config);
                    if (_onConfigChanged != null) _onConfigChanged(_config);
                },
                accent: _config.EnableLiveWallpaper);
            liveWpBtn.Margin = new Thickness(0, 0, 0, 8);
            stack.Children.Add(liveWpBtn);

            var posBtn = UiFactory.CreateGlassButton(
                _config.BarPosition == "Bottom" ? "محل نوار: پایین صفحه (تغییر به بالا)" : "محل نوار: بالای صفحه (تغییر به پایین)",
                "\uE8E4",
                Palette,
                () =>
                {
                    _config.BarPosition = _config.BarPosition == "Bottom" ? "Top" : "Bottom";
                    ConfigStore.Save(_config);
                    if (_onConfigChanged != null) _onConfigChanged(_config);
                });
            posBtn.Margin = new Thickness(0, 0, 0, 8);
            stack.Children.Add(posBtn);

            bool startup = Win32Interop.IsStartupEnabled();
            var startupBtn = UiFactory.CreateGlassButton(
                startup ? "اجرا همراه با روشن شدن ویندوز: فعال" : "اجرا همراه با روشن شدن ویندوز: غیرفعال",
                "\uE7B5",
                Palette,
                () =>
                {
                    Win32Interop.SetStartupEnabled(!startup);
                    RenderActiveTab();
                },
                accent: startup);
            startupBtn.Margin = new Thickness(0, 0, 0, 14);
            stack.Children.Add(startupBtn);

            var exitBtn = UiFactory.CreateGlassButton("خروج از برنامه", "\uE7E8", Palette, () =>
            {
                if (_onExitRequested != null) _onExitRequested();
            });
            stack.Children.Add(exitBtn);

            scroll.Content = stack;
            return scroll;
        }
    }
}
