using System;
using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;

using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;

using ResourceMonitor.Core;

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
            CpuCard.SetTitle("CPU");
            MemoryCard.SetTitle("Memory");
            DiskCard.SetTitle("Disk");
            NetCard.SetTitle("Network");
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
                ("Cores", cpu.CoreCount.ToString()),
                ("Model", cpu.Type),
                ("Frequency", FormatTool.ToK(cpu.Frequency).ToString("0.##") + " GHz"));

            var memory = info.MemoryInfo;
            var memoryPercent = memory.TotalMemory == 0
                ? 0d
                : memory.UsedMemory * 100d / memory.TotalMemory;
            MemoryCard.SetUsedPercent(FormatTool.Round2(memoryPercent));
            MemoryCard.SetStats(
                ("Total", FormatTool.ByteToGByte(memory.TotalMemory).ToString("0.##") + " GB"),
                ("Used", FormatTool.ByteToGByte(memory.UsedMemory).ToString("0.##") + " GB"),
                ("Free", FormatTool.ByteToGByte(memory.TotalMemory - memory.UsedMemory).ToString("0.##") + " GB"));

            var disk = info.DiskInfo;
            var diskPercent = disk.TotalSize == 0 ? 0d : disk.UsedSize * 100d / disk.TotalSize;
            DiskCard.SetUsedPercent(FormatTool.Round2(diskPercent));
            DiskCard.SetStats(
                ("Total", FormatTool.ByteToGByte(disk.TotalSize).ToString("0.##") + " GB"),
                ("Used", FormatTool.ByteToGByte(disk.UsedSize).ToString("0.##") + " GB"),
                ("Partitions", disk.PartionCount.ToString()));

            var net = info.NetInfo;
            var bandwidth = Util.GetNetworkBandWidth();
            var throughputBits = (net.DataInSpeed + net.DataOutSpeed) * 8d;
            var netPercent = bandwidth > 0
                ? Math.Min(100d, throughputBits / bandwidth * 100d)
                : 0d;
            NetCard.SetUsedPercent(FormatTool.Round2(netPercent));
            NetCard.SetStats(
                ("Adapter", net.NetCardType),
                ("IPv4", net.IPV4Address),
                ("MAC", net.MacAddress));

            UpdateWarning(cpu.UseRatio, memoryPercent);
        }

        private void UpdateWarning(double cpuPercent, double memoryPercent)
        {
            if (cpuPercent >= 90d || memoryPercent >= 90d)
            {
                WarningBar.Title = "High load";
                WarningBar.Message = "CPU or memory usage is above 90%.";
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
