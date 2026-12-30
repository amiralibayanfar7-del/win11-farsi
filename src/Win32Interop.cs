using System;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using Microsoft.Win32;

namespace Win11Farsi
{
    public static class Win32Interop
    {
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_SYSTEMBACKDROP_TYPE = 38;

        public enum DwmWindowCornerPreference
        {
            Default = 0,
            DoNotRound = 1,
            Round = 2,
            RoundSmall = 3
        }

        public enum DwmSystemBackdropType
        {
            Auto = 0,
            None = 1,
            MainWindow = 2,
            TransientWindow = 3,
            TabbedWindow = 4
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern bool LockWorkStation();

        [DllImport("user32.dll")]
        private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME
        {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
            public ulong ToUInt64() { return ((ulong)dwHighDateTime << 32) | dwLowDateTime; }
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private class MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX()
            {
                dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int SystemParametersInfo(int uAction, int uParam, string lpvParam, int fuWinIni);

        private const int SPI_SETDESKWALLPAPER = 20;
        private const int SPIF_UPDATEINIFILE = 0x01;
        private const int SPIF_SENDCHANGE = 0x02;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SendMessageTimeout(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam, uint fuFlags, uint uTimeout, out IntPtr lpdwResult);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindowEx(IntPtr parentHandle, IntPtr childAfter, string className, string windowTitle);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        private static ulong _prevIdle, _prevKernel, _prevUser;
        private static bool _cpuInitialized;

        public static void ApplyWindows11Style(Window window, bool darkMode = true, DwmSystemBackdropType backdrop = DwmSystemBackdropType.TransientWindow)
        {
            try
            {
                var helper = new WindowInteropHelper(window);
                IntPtr hwnd = helper.Handle;
                if (hwnd == IntPtr.Zero) return;

                int dark = darkMode ? 1 : 0;
                DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));

                int corner = (int)DwmWindowCornerPreference.Round;
                DwmSetWindowAttribute(hwnd, DWMWA_WINDOW_CORNER_PREFERENCE, ref corner, sizeof(int));

                int bd = (int)backdrop;
                DwmSetWindowAttribute(hwnd, DWMWA_SYSTEMBACKDROP_TYPE, ref bd, sizeof(int));
            }
            catch { }
        }

        public static bool AttachToDesktopWorkerW(Window window)
        {
            try
            {
                IntPtr progman = FindWindow("Progman", null);
                if (progman == IntPtr.Zero) return false;

                IntPtr result;
                SendMessageTimeout(progman, 0x052C, new IntPtr(0), IntPtr.Zero, 0x0, 1000, out result);

                IntPtr workerw = IntPtr.Zero;
                EnumWindows((tophandle, topparamhandle) =>
                {
                    IntPtr p = FindWindowEx(tophandle, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (p != IntPtr.Zero)
                    {
                        workerw = FindWindowEx(IntPtr.Zero, tophandle, "WorkerW", null);
                    }
                    return true;
                }, IntPtr.Zero);

                if (workerw == IntPtr.Zero) return false;

                var hwnd = new WindowInteropHelper(window).Handle;
                if (hwnd == IntPtr.Zero) return false;

                SetParent(hwnd, workerw);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static int GetCpuUsagePercent()
        {
            try
            {
                FILETIME idleFt, kernelFt, userFt;
                if (!GetSystemTimes(out idleFt, out kernelFt, out userFt)) return 0;

                ulong idle = idleFt.ToUInt64();
                ulong kernel = kernelFt.ToUInt64();
                ulong user = userFt.ToUInt64();

                if (!_cpuInitialized)
                {
                    _prevIdle = idle;
                    _prevKernel = kernel;
                    _prevUser = user;
                    _cpuInitialized = true;
                    return 0;
                }

                ulong idleDiff = idle - _prevIdle;
                ulong kernelDiff = kernel - _prevKernel;
                ulong userDiff = user - _prevUser;

                _prevIdle = idle;
                _prevKernel = kernel;
                _prevUser = user;

                ulong total = kernelDiff + userDiff;
                if (total == 0) return 0;
                double usage = (double)(total - idleDiff) * 100.0 / total;
                return Math.Max(0, Math.Min(100, (int)Math.Round(usage)));
            }
            catch
            {
                return 0;
            }
        }

        public static void GetMemoryUsage(out int percent, out double usedGb, out double totalGb)
        {
            percent = 0;
            usedGb = 0;
            totalGb = 0;
            try
            {
                var mem = new MEMORYSTATUSEX();
                if (GlobalMemoryStatusEx(mem))
                {
                    percent = (int)mem.dwMemoryLoad;
                    totalGb = mem.ullTotalPhys / (1024.0 * 1024.0 * 1024.0);
                    usedGb = (mem.ullTotalPhys - mem.ullAvailPhys) / (1024.0 * 1024.0 * 1024.0);
                }
            }
            catch { }
        }

        public static void GetBatteryInfo(out bool hasBattery, out int percent, out bool isCharging)
        {
            hasBattery = false;
            percent = 100;
            isCharging = false;
            try
            {
                var status = System.Windows.Forms.SystemInformation.PowerStatus;
                if (status.BatteryChargeStatus != System.Windows.Forms.BatteryChargeStatus.NoSystemBattery)
                {
                    hasBattery = true;
                    percent = (int)Math.Round(status.BatteryLifePercent * 100);
                    isCharging = status.PowerLineStatus == System.Windows.Forms.PowerLineStatus.Online;
                }
            }
            catch { }
        }

        private static long _lastBytesReceived = -1;
        private static long _lastBytesSent = -1;
        private static DateTime _lastNetTime = DateTime.MinValue;

        public static void GetNetworkSpeed(out double downloadMbps, out double uploadMbps, out bool isConnected)
        {
            downloadMbps = 0;
            uploadMbps = 0;
            isConnected = false;
            try
            {
                long rx = 0, tx = 0;
                foreach (var ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up &&
                        ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                        ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                    {
                        isConnected = true;
                        var stats = ni.GetIPv4Statistics();
                        rx += stats.BytesReceived;
                        tx += stats.BytesSent;
                    }
                }

                var now = DateTime.UtcNow;
                if (_lastBytesReceived >= 0 && _lastNetTime != DateTime.MinValue)
                {
                    double sec = (now - _lastNetTime).TotalSeconds;
                    if (sec > 0.1)
                    {
                        downloadMbps = Math.Max(0, (rx - _lastBytesReceived) * 8.0 / (sec * 1000000.0));
                        uploadMbps = Math.Max(0, (tx - _lastBytesSent) * 8.0 / (sec * 1000000.0));
                    }
                }

                _lastBytesReceived = rx;
                _lastBytesSent = tx;
                _lastNetTime = now;
            }
            catch { }
        }

        public static void SetWallpaperFile(string imagePath)
        {
            try
            {
                SystemParametersInfo(SPI_SETDESKWALLPAPER, 0, imagePath, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
            }
            catch { }
        }

        public static void Launch(string target, string args = "")
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = target,
                    Arguments = args,
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch { }
        }

        public static void LockScreen()
        {
            try { LockWorkStation(); } catch { }
        }

        public static void ToggleVolumeMute()
        {
            try
            {
                const byte VK_VOLUME_MUTE = 0xAD;
                keybd_event(VK_VOLUME_MUTE, 0, 0, UIntPtr.Zero);
                keybd_event(VK_VOLUME_MUTE, 0, 2, UIntPtr.Zero);
            }
            catch { }
        }

        public static void VolumeUp()
        {
            try
            {
                const byte VK_VOLUME_UP = 0xAF;
                keybd_event(VK_VOLUME_UP, 0, 0, UIntPtr.Zero);
                keybd_event(VK_VOLUME_UP, 0, 2, UIntPtr.Zero);
            }
            catch { }
        }

        public static void VolumeDown()
        {
            try
            {
                const byte VK_VOLUME_DOWN = 0xAE;
                keybd_event(VK_VOLUME_DOWN, 0, 0, UIntPtr.Zero);
                keybd_event(VK_VOLUME_DOWN, 0, 2, UIntPtr.Zero);
            }
            catch { }
        }

        public static void TriggerScreenshot()
        {
            try
            {
                Launch("ms-screenclip:");
            }
            catch { }
        }

        public static bool IsWindowsDarkMode()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    if (key != null)
                    {
                        var val = key.GetValue("AppsUseLightTheme");
                        if (val is int) return ((int)val) == 0;
                    }
                }
            }
            catch { }
            return true;
        }

        public static void SetWindowsTheme(bool dark)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", true))
                {
                    if (key != null)
                    {
                        int v = dark ? 0 : 1;
                        key.SetValue("AppsUseLightTheme", v, RegistryValueKind.DWord);
                        key.SetValue("SystemUsesLightTheme", v, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }

        public static bool IsStartupEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    return key != null && key.GetValue("Win11Farsi") != null;
                }
            }
            catch { return false; }
        }

        public static void SetStartupEnabled(bool enable)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key == null) return;
                    if (enable)
                    {
                        string exe = Process.GetCurrentProcess().MainModule.FileName;
                        key.SetValue("Win11Farsi", "\"" + exe + "\"");
                    }
                    else
                    {
                        key.DeleteValue("Win11Farsi", false);
                    }
                }
            }
            catch { }
        }
    }
}
