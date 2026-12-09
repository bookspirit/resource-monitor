using System;
using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;

using ResourceMonitor.Core;
using ResourceMonitor.Core.Localization;

namespace ResourceMonitor.Views
{
    /// <summary>
    /// Dashboard with the four live resource cards.
    /// </summary>
    public sealed partial class DashboardPage : Page
    {
        private DispatcherTimer _timer;
        private bool _configured;

        public DashboardPage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_configured)
            {
                ConfigureCards();
                _configured = true;
            }

            Refresh();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();
        }

        private void ConfigureCards()
        {
            DashboardTitle.Text = Localizer.Get("Dashboard.Title");
            DashboardSubtitle.Text = Localizer.Get("Dashboard.Subtitle");

            CpuCard.SetTitle(Localizer.Get("Card.Cpu"));
            MemoryCard.SetTitle(Localizer.Get("Card.Memory"));
            DiskCard.SetTitle(Localizer.Get("Card.Disk"));
            NetCard.SetTitle(Localizer.Get("Card.Network"));
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
            _timer = null;
        }

        private void Refresh()
        {
            var info = App.Monitor.Information;

            var cpu = info.CpuInfo;
            CpuCard.SetUsedPercent(FormatTool.Round2(cpu.UseRatio));
            CpuCard.SetStats(
                (Localizer.Get("Stat.Cores"), cpu.CoreCount.ToString()),
                (Localizer.Get("Stat.Model"), cpu.Type),
                (Localizer.Get("Stat.Frequency"), FormatTool.ToK(cpu.Frequency).ToString("0.##") + " GHz"));

            var memory = info.MemoryInfo;
            var memoryPercent = memory.TotalMemory == 0
                ? 0d
                : memory.UsedMemory * 100d / memory.TotalMemory;
            MemoryCard.SetUsedPercent(FormatTool.Round2(memoryPercent));
            MemoryCard.SetStats(
                (Localizer.Get("Stat.Total"), FormatTool.ByteToGByte(memory.TotalMemory).ToString("0.##") + " GB"),
                (Localizer.Get("Stat.Used"), FormatTool.ByteToGByte(memory.UsedMemory).ToString("0.##") + " GB"),
                (Localizer.Get("Stat.Free"), FormatTool.ByteToGByte(memory.TotalMemory - memory.UsedMemory).ToString("0.##") + " GB"));

            var disk = info.DiskInfo;
            var diskPercent = disk.TotalSize == 0 ? 0d : disk.UsedSize * 100d / disk.TotalSize;
            DiskCard.SetUsedPercent(FormatTool.Round2(diskPercent));
            DiskCard.SetStats(
                (Localizer.Get("Stat.Total"), FormatTool.ByteToGByte(disk.TotalSize).ToString("0.##") + " GB"),
                (Localizer.Get("Stat.Used"), FormatTool.ByteToGByte(disk.UsedSize).ToString("0.##") + " GB"),
                (Localizer.Get("Stat.Partitions"), disk.PartionCount.ToString()));

            var net = info.NetInfo;
            var bandwidth = Util.GetNetworkBandWidth();
            var throughputBits = (net.DataInSpeed + net.DataOutSpeed) * 8d;
            var netPercent = bandwidth > 0
                ? Math.Min(100d, throughputBits / bandwidth * 100d)
                : 0d;
            NetCard.SetUsedPercent(FormatTool.Round2(netPercent));
            NetCard.SetStats(
                (Localizer.Get("Stat.Adapter"), net.NetCardType),
                (Localizer.Get("Stat.Ipv4"), net.IPV4Address),
                (Localizer.Get("Stat.Mac"), net.MacAddress));

            UpdateWarning(cpu.UseRatio, memoryPercent);
        }

        private void UpdateWarning(double cpuPercent, double memoryPercent)
        {
            if (cpuPercent >= 90d || memoryPercent >= 90d)
            {
                WarningBar.Title = Localizer.Get("Warning.HighLoadTitle");
                WarningBar.Message = Localizer.Get("Warning.HighLoadMessage");
                WarningBar.IsOpen = true;
            }
            else
            {
                WarningBar.IsOpen = false;
            }
        }

        private void Card_Tapped(object sender, TappedRoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is string resource)
            {
                Frame.Navigate(typeof(DetailPage), resource);
            }
        }
    }
}
