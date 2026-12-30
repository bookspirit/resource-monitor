using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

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
        private string _cpuInfoSignature;
        private string _memoryInfoSignature;
        private string _diskInfoSignature;
        private string _networkInfoSignature;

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
                UpdateCpuInfo();
            }
            else if (_activeTab == MemoryTab)
            {
                MemoryPanel.AddValue(FormatTool.ByteToGByte(info.MemoryInfo.UsedMemory));
                UpdateMemoryInfo();
            }
            else if (_activeTab == DiskTab)
            {
                DiskPanel.AddValue(FormatTool.ByteToKByte(info.DiskInfo.DiskWSpeed));
                UpdateDiskInfo();
            }
            else if (_activeTab == NetworkTab)
            {
                NetPanel.AddValue(FormatTool.ByteToKByte(info.NetInfo.DataInSpeed));
                UpdateNetworkInfo();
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

        private void UpdateCpuInfo()
        {
            var cpu = App.Monitor.Information.CpuInfo;
            var signature = $"{cpu.Type}|{cpu.PhysicalCoreCount}|{cpu.LogicalProcessorCount}|{cpu.Frequency}";
            if (signature == _cpuInfoSignature)
            {
                return;
            }

            _cpuInfoSignature = signature;
            CpuInfoPanel.Children.Clear();
            AddInfoRow(CpuInfoPanel, Localizer.Get("Stat.Model"), cpu.Type);
            AddInfoRow(CpuInfoPanel, Localizer.Get("Info.PhysicalCores"),
                cpu.PhysicalCoreCount > 0 ? cpu.PhysicalCoreCount.ToString() : "-");
            AddInfoRow(CpuInfoPanel, Localizer.Get("Info.LogicalProcessors"),
                cpu.LogicalProcessorCount > 0 ? cpu.LogicalProcessorCount.ToString() : "-");
            AddInfoRow(CpuInfoPanel, Localizer.Get("Stat.Frequency"),
                FormatTool.ToK(cpu.Frequency).ToString("0.##") + " GHz");
        }

        private void UpdateMemoryInfo()
        {
            var memory = App.Monitor.Information.MemoryInfo;
            var modules = memory.MemorySize ?? Array.Empty<ulong>();
            var used = FormatMemory(memory.UsedMemory);
            var free = FormatMemory(memory.TotalMemory >= memory.UsedMemory
                ? memory.TotalMemory - memory.UsedMemory
                : 0);
            var signature = $"{memory.TotalMemory}|{used}|{free}|{string.Join(",", modules)}";
            if (signature == _memoryInfoSignature)
            {
                return;
            }

            _memoryInfoSignature = signature;
            MemoryInfoPanel.Children.Clear();
            AddInfoRow(MemoryInfoPanel, Localizer.Get("Stat.Total"), FormatMemory(memory.TotalMemory));
            AddInfoRow(MemoryInfoPanel, Localizer.Get("Stat.Used"), used);
            AddInfoRow(MemoryInfoPanel, Localizer.Get("Stat.Free"), free);
            AddInfoRow(MemoryInfoPanel, Localizer.Get("Info.Slots"), memory.SlotCount.ToString());
            AddSectionTitle(MemoryInfoPanel, Localizer.Get("Info.Modules"));
            if (modules.Length == 0)
            {
                AddInfoRow(MemoryInfoPanel, Localizer.Get("Info.Modules"), "-");
                return;
            }

            for (var i = 0; i < modules.Length; i++)
            {
                AddInfoRow(MemoryInfoPanel, Localizer.Get("Info.Slot") + " " + (i + 1), FormatMemory(modules[i]));
            }
        }

        private void UpdateDiskInfo()
        {
            var disk = App.Monitor.Information.DiskInfo;
            var devices = disk.Devices ?? new List<DiskDevice>();
            var volumes = disk.Volumes ?? new List<DiskVolume>();
            var signature =
                $"{disk.TotalSize}|{disk.UsedSize}|{disk.PartionCount}|" +
                string.Join(";", devices.Select(d => $"{d.Model}|{d.Size}|{d.InterfaceType}|{d.MediaType}")) + "|" +
                string.Join(";", volumes.Select(v => $"{v.Name}|{v.Label}|{v.FileSystem}|{v.TotalSize}|{v.FreeSpace}"));
            if (signature == _diskInfoSignature)
            {
                return;
            }

            _diskInfoSignature = signature;
            DiskInfoPanel.Children.Clear();
            AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Total"), FormatMemory(disk.TotalSize));
            AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Used"), FormatMemory(disk.UsedSize));
            AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Free"),
                FormatMemory(disk.TotalSize >= disk.UsedSize ? disk.TotalSize - disk.UsedSize : 0));
            AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Partitions"), disk.PartionCount.ToString());

            AddSectionTitle(DiskInfoPanel, Localizer.Get("Info.Disks"));
            if (devices.Count == 0)
            {
                AddInfoRow(DiskInfoPanel, Localizer.Get("Info.Disks"), "-");
            }
            else
            {
                foreach (var device in devices)
                {
                    AddSectionTitle(DiskInfoPanel, device.Model);
                    AddInfoRow(DiskInfoPanel, Localizer.Get("Info.Size"), FormatMemory(device.Size));
                    if (!string.IsNullOrWhiteSpace(device.InterfaceType))
                    {
                        AddInfoRow(DiskInfoPanel, Localizer.Get("Info.Interface"), device.InterfaceType);
                    }

                    if (!string.IsNullOrWhiteSpace(device.MediaType))
                    {
                        AddInfoRow(DiskInfoPanel, Localizer.Get("Info.Media"), device.MediaType);
                    }
                }
            }

            AddSectionTitle(DiskInfoPanel, Localizer.Get("Info.Volumes"));
            if (volumes.Count == 0)
            {
                AddInfoRow(DiskInfoPanel, Localizer.Get("Info.Volumes"), "-");
                return;
            }

            foreach (var volume in volumes)
            {
                var title = string.IsNullOrWhiteSpace(volume.Label)
                    ? volume.Name
                    : $"{volume.Name} ({volume.Label})";
                AddSectionTitle(DiskInfoPanel, title);
                AddInfoRow(DiskInfoPanel, Localizer.Get("Info.FileSystem"),
                    string.IsNullOrWhiteSpace(volume.FileSystem) ? "-" : volume.FileSystem);
                AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Total"), FormatMemory(volume.TotalSize));
                AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Used"), FormatMemory(volume.UsedSize));
                AddInfoRow(DiskInfoPanel, Localizer.Get("Stat.Free"), FormatMemory(volume.FreeSpace));
            }
        }

        private void UpdateNetworkInfo()
        {
            var network = App.Monitor.Information.NetInfo;
            var adapters = network.Adapters ?? new List<NetworkAdapterInfo>();
            var signature = string.Join(";", adapters.Select(a =>
                $"{a.Name}|{a.InterfaceType}|{a.MacAddress}|{a.IPV4Address}|{a.IPV6Address}|{a.Speed}"));
            if (signature == _networkInfoSignature)
            {
                return;
            }

            _networkInfoSignature = signature;
            NetworkInfoPanel.Children.Clear();
            AddInfoRow(NetworkInfoPanel, Localizer.Get("Info.Adapters"), adapters.Count.ToString());
            if (adapters.Count == 0)
            {
                AddInfoRow(NetworkInfoPanel, Localizer.Get("Info.Adapters"), "-");
                return;
            }

            foreach (var adapter in adapters)
            {
                AddSectionTitle(NetworkInfoPanel, adapter.Name);
                if (!string.IsNullOrWhiteSpace(adapter.InterfaceType))
                {
                    AddInfoRow(NetworkInfoPanel, Localizer.Get("Info.Type"), adapter.InterfaceType);
                }

                AddInfoRow(NetworkInfoPanel, Localizer.Get("Stat.Mac"), adapter.MacAddress);
                AddInfoRow(NetworkInfoPanel, Localizer.Get("Stat.Ipv4"), adapter.IPV4Address);
                if (!string.IsNullOrWhiteSpace(adapter.IPV6Address))
                {
                    AddInfoRow(NetworkInfoPanel, Localizer.Get("Info.IPv6"), adapter.IPV6Address);
                }

                AddInfoRow(NetworkInfoPanel, Localizer.Get("Info.LinkSpeed"), FormatLinkSpeed(adapter.Speed));
            }
        }

        private static void AddSectionTitle(StackPanel panel, string title)
        {
            panel.Children.Add(new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(title) ? "-" : title,
                FontSize = 11,
                Margin = new Thickness(0, 6, 0, 1),
                Opacity = 0.85,
                TextTrimming = TextTrimming.CharacterEllipsis,
                MaxLines = 1
            });
        }

        private static void AddInfoRow(StackPanel panel, string label, string value)
        {
            var row = new Grid { ColumnSpacing = 8, Margin = new Thickness(0, 1, 0, 1) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            var labelBlock = new TextBlock
            {
                Text = label,
                FontSize = 11,
                Opacity = 0.6,
                VerticalAlignment = VerticalAlignment.Top
            };

            var valueBlock = new TextBlock
            {
                Text = string.IsNullOrWhiteSpace(value) ? "-" : value,
                FontSize = 12,
                HorizontalAlignment = HorizontalAlignment.Right,
                TextAlignment = TextAlignment.Right,
                TextWrapping = TextWrapping.Wrap,
                MaxLines = 3,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            Grid.SetColumn(valueBlock, 1);

            row.Children.Add(labelBlock);
            row.Children.Add(valueBlock);
            panel.Children.Add(row);
        }

        private static string FormatMemory(ulong bytes)
        {
            return FormatTool.ByteToGByte((double)bytes).ToString("0.##") + " GB";
        }

        private static string FormatLinkSpeed(long bitsPerSecond)
        {
            if (bitsPerSecond <= 0)
            {
                return "-";
            }

            if (bitsPerSecond >= 1_000_000_000)
            {
                return (bitsPerSecond / 1_000_000_000d).ToString("0.##") + " Gbps";
            }

            if (bitsPerSecond >= 1_000_000)
            {
                return (bitsPerSecond / 1_000_000d).ToString("0.##") + " Mbps";
            }

            if (bitsPerSecond >= 1_000)
            {
                return (bitsPerSecond / 1_000d).ToString("0.##") + " Kbps";
            }

            return bitsPerSecond + " bps";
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
