using System;
using System.Linq;
using System.Threading;
using System.Windows;

namespace Win11Farsi
{
    public static class Program
    {
        private static Mutex _singleInstanceMutex;

        [STAThread]
        public static void Main(string[] args)
        {
            bool smokeTest = args != null && args.Any(a => a.Equals("--smoke-test", StringComparison.OrdinalIgnoreCase));

            bool createdNew;
            _singleInstanceMutex = new Mutex(true, "Win11Farsi_SingleInstance_Mutex", out createdNew);
            if (!createdNew && !smokeTest)
            {
                MessageBox.Show("برنامه «ویندوز ۱۱ فارسی» هم‌اکنون در حال اجرا است.", "ویندوز ۱۱ فارسی", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var app = new Application
            {
                ShutdownMode = ShutdownMode.OnExplicitShutdown
            };

            app.DispatcherUnhandledException += (s, e) =>
            {
                e.Handled = true;
            };

            var mainWindow = new MainBarWindow(smokeTest);
            app.MainWindow = mainWindow;
            mainWindow.Show();
            app.Run();
        }
    }
}
