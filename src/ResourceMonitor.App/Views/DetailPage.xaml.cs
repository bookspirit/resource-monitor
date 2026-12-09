using System;
using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

using ResourceMonitor.Core;
using ResourceMonitor.Core.Localization;

namespace ResourceMonitor.Views
{
    /// <summary>
    /// Detailed view with per-resource history charts and the process list.
    /// </summary>
    public sealed partial class DetailPage : Page
    {
        private const int MaxProcesses = 300;

        private readonly ObservableCollection<Proces> _processes = new();

        private DispatcherTimer _timer;

        public DetailPage()
        {
            InitializeComponent();

            ProcessList.ItemsSource = _processes;

            BackText.Text = Localizer.Get("Detail.Back");
            CpuTab.Header = Localizer.Get("Card.Cpu");
            MemoryTab.Header = Localizer.Get("Card.Memory");
            DiskTab.Header = Localizer.Get("Card.Disk");
            NetworkTab.Header = Localizer.Get("Card.Network");
            ProcessesTab.Header = Localizer.Get("Detail.Processes");
            ProcessHeader.Text = Localizer.Get("Process.Name");
            PidHeader.Text = Localizer.Get("Process.Pid");
            MemoryHeader.Text = Localizer.Get("Process.Memory");
            PathHeader.Text = Localizer.Get("Process.Path");

            CpuPanel.Configure(Localizer.Get("Chart.CpuUsage"), "%");
            MemoryPanel.Configure(Localizer.Get("Chart.MemoryUsed"), "GB");
            DiskPanel.Configure(Localizer.Get("Chart.DiskThroughput"), "KB/s");
            NetPanel.Configure(Localizer.Get("Chart.NetworkReceived"), "KB/s");

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            var resource = e.Parameter as string ?? "cpu";
            SelectResource(resource);
        }

        private void SelectResource(string resource)
        {
            var index = resource switch
            {
                "memory" => 1,
                "disk" => 2,
                "network" => 3,
                "processes" => 4,
                _ => 0
            };

            Tabs.SelectedIndex = index;
        }

        private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HeaderText == null)
            {
                return;
            }

            HeaderText.Text = Tabs.SelectedIndex switch
            {
                1 => Localizer.Get("Detail.Memory"),
                2 => Localizer.Get("Detail.Disk"),
                3 => Localizer.Get("Detail.Network"),
                4 => Localizer.Get("Detail.Processes"),
                _ => Localizer.Get("Detail.Cpu")
            };
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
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

        private void Refresh()
        {
            var info = App.Monitor.Information;

            CpuPanel.AddValue(info.CpuInfo.UseRatio);
            MemoryPanel.AddValue(FormatTool.ByteToGByte(info.MemoryInfo.UsedMemory));
            DiskPanel.AddValue(FormatTool.ByteToKByte(info.DiskInfo.DiskWSpeed));
            NetPanel.AddValue(FormatTool.ByteToKByte(info.NetInfo.DataInSpeed));

            var processes = App.Monitor.GetProcesses();
            processes.Sort((a, b) => b.Memory.CompareTo(a.Memory));

            _processes.Clear();
            for (var i = 0; i < processes.Count && i < MaxProcesses; i++)
            {
                _processes.Add(processes[i]);
            }
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (Frame.CanGoBack)
            {
                Frame.GoBack();
            }
            else
            {
                Frame.Navigate(typeof(DashboardPage));
            }
        }
    }
}
