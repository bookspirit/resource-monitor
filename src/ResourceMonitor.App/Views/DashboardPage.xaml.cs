using System;
using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

using ResourceMonitor.Core;
using ResourceMonitor.Core.Localization;

namespace ResourceMonitor.Views
{
    /// <summary>
    /// Single view with a compact top-left tab bar: Overview plus one tab per resource.
    /// </summary>
    public sealed partial class DashboardPage : Page
    {
        private const int MaxProcesses = 300;

        private readonly ObservableCollection<Proces> _processes = new();

        private DispatcherTimer _timer;
        private ToggleButton _activeTab;
        private bool _configured;

        public DashboardPage()
        {
            InitializeComponent();
            ProcessList.ItemsSource = _processes;
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (!_configured)
            {
                Configure();
                SelectTab(OverviewTab);
                _configured = true;
            }

            Refresh();
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _timer.Tick += (_, _) => Refresh();
            _timer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _timer?.Stop();
            _timer = null;
        }

        private void Configure()
        {
            OverviewTab.Content = Localizer.Get("Mode.Overview");
            CpuTab.Content = Localizer.Get("Card.Cpu");
            MemoryTab.Content = Localizer.Get("Card.Memory");
            DiskTab.Content = Localizer.Get("Card.Disk");
            NetworkTab.Content = Localizer.Get("Card.Network");
            ProcessesTab.Content = Localizer.Get("Mode.Processes");

            CpuCard.SetTitle(Localizer.Get("Card.Cpu"));
            MemoryCard.SetTitle(Localizer.Get("Card.Memory"));
            DiskCard.SetTitle(Localizer.Get("Card.Disk"));
            NetCard.SetTitle(Localizer.Get("Card.Network"));

            CpuPanel.Configure(Localizer.Get("Card.Cpu"), "%");
            MemoryPanel.Configure(Localizer.Get("Card.Memory"), "GB");
            DiskPanel.Configure(Localizer.Get("Card.Disk"), "KB/s");
            NetPanel.Configure(Localizer.Get("Card.Network"), "KB/s");

            ProcessHeader.Text = Localizer.Get("Process.Name");
            PidHeader.Text = Localizer.Get("Process.Pid");
            MemoryHeader.Text = Localizer.Get("Process.Memory");
            PathHeader.Text = Localizer.Get("Process.Path");
        }

        private void Tab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tab)
            {
                SelectTab(tab);
            }
        }

        private void SelectTab(ToggleButton tab)
        {
            if (OverviewPanel == null || CpuDetailPanel == null)
            {
                return;
            }

            _activeTab = tab;

            OverviewTab.IsChecked = tab == OverviewTab;
            CpuTab.IsChecked = tab == CpuTab;
            MemoryTab.IsChecked = tab == MemoryTab;
            DiskTab.IsChecked = tab == DiskTab;
            NetworkTab.IsChecked = tab == NetworkTab;
            ProcessesTab.IsChecked = tab == ProcessesTab;

            OverviewPanel.Visibility = tab == OverviewTab ? Visibility.Visible : Visibility.Collapsed;
            CpuDetailPanel.Visibility = tab == CpuTab ? Visibility.Visible : Visibility.Collapsed;
            MemoryDetailPanel.Visibility = tab == MemoryTab ? Visibility.Visible : Visibility.Collapsed;
            DiskDetailPanel.Visibility = tab == DiskTab ? Visibility.Visible : Visibility.Collapsed;
            NetworkDetailPanel.Visibility = tab == NetworkTab ? Visibility.Visible : Visibility.Collapsed;
            ProcessesPanel.Visibility = tab == ProcessesTab ? Visibility.Visible : Visibility.Collapsed;

            RefreshActive();
        }

        private void Refresh()
        {
            RefreshCards();
            RefreshActive();
        }

        private void RefreshActive()
        {
            var info = App.Monitor.Information;

            if (_activeTab == CpuTab)
            {
                CpuPanel.AddValue(info.CpuInfo.UseRatio);
            }
            else if (_activeTab == MemoryTab)
            {
                MemoryPanel.AddValue(FormatTool.ByteToGByte(info.MemoryInfo.UsedMemory));
            }
            else if (_activeTab == DiskTab)
            {
                DiskPanel.AddValue(FormatTool.ByteToKByte(info.DiskInfo.DiskWSpeed));
            }
            else if (_activeTab == NetworkTab)
            {
                NetPanel.AddValue(FormatTool.ByteToKByte(info.NetInfo.DataInSpeed));
            }
            else if (_activeTab == ProcessesTab)
            {
                RefreshProcesses();
            }
        }

        private void RefreshCards()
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

        private void RefreshProcesses()
        {
            var processes = App.Monitor.GetProcesses();
            processes.Sort((a, b) => b.Memory.CompareTo(a.Memory));

            _processes.Clear();
            for (var i = 0; i < processes.Count && i < MaxProcesses; i++)
            {
                _processes.Add(processes[i]);
            }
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
    }
}
