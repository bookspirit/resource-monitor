using System;
using System.Collections.ObjectModel;

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;

using ResourceMonitor.Core;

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

            CpuPanel.Configure("CPU usage", "%");
            MemoryPanel.Configure("Memory used", "GB");
            DiskPanel.Configure("Disk throughput", "KB/s");
            NetPanel.Configure("Network received", "KB/s");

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
                1 => "Memory details",
                2 => "Disk details",
                3 => "Network details",
                4 => "Processes",
                _ => "CPU details"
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
