using System;
using System.IO;

using Microsoft.UI.Composition.SystemBackdrops;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Controls;

using ResourceMonitor.Views;

namespace ResourceMonitor
{
    /// <summary>
    /// Shell window that hosts the navigation frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            try
            {
                InitializeComponent();

                Title = "ResourceMonitor";
                RootFrame.Navigate(typeof(DashboardPage));

                TryApplyMicaBackdrop();
                TrySetIcon();
            }
            catch (Exception ex)
            {
                App.Log(ex);
                throw;
            }
        }

        private void TryApplyMicaBackdrop()
        {
            try
            {
                if (MicaController.IsSupported())
                {
                    SystemBackdrop = new MicaBackdrop();
                }
            }
            catch
            {
                // Backdrops are optional; the default theme background is used as a fallback.
            }
        }

        private void TrySetIcon()
        {
            try
            {
                var icon = Path.Combine(AppContext.BaseDirectory, "Assets", "sm_icon.ico");
                if (File.Exists(icon))
                {
                    AppWindow.SetIcon(icon);
                }
            }
            catch
            {
                // A missing window icon must never prevent the app from starting.
            }
        }
    }
}
