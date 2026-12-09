using System;
using System.IO;

using Microsoft.UI.Xaml;

using ResourceMonitor.Services;
using ResourceMonitor.Views;

namespace ResourceMonitor
{
    /// <summary>
    /// Application entry point. Owns the shared monitoring service and the main window.
    /// </summary>
    public partial class App : Application
    {
        public static MonitorService Monitor { get; private set; }

        public static MainWindow MainWindow { get; private set; }

        public App()
        {
            InitializeComponent();
            UnhandledException += (_, e) => Log(e.Exception);
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            try
            {
                Monitor = new MonitorService();
                Monitor.Start();

                MainWindow = new MainWindow();
                MainWindow.Closed += (_, _) => Monitor.Stop();
                MainWindow.Activate();

                try
                {
                    MainWindow.AppWindow.Resize(new Windows.Graphics.SizeInt32(1280, 860));
                }
                catch
                {
                    // Resizing is best-effort; some window managers ignore it.
                }
            }
            catch (Exception ex)
            {
                Log(ex);
                throw;
            }
        }

        internal static void Log(Exception exception)
        {
            try
            {
                var path = Path.Combine(AppContext.BaseDirectory, "startup-error.log");
                File.AppendAllText(path, DateTimeOffset.Now + Environment.NewLine + exception + Environment.NewLine);
            }
            catch
            {
                // Diagnostics must never mask the original failure.
            }
        }
    }
}
