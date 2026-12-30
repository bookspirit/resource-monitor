using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;

namespace ResourceMonitor.Core
{
    /// <summary>
    /// Windows system-information provider. All performance counters are created
    /// lazily and every sample is fault tolerant: a failing counter yields a neutral
    /// value instead of breaking the whole refresh cycle.
    /// </summary>
    public static class Util
    {
        private static readonly object CounterGate = new object();

        private static ManagementObjectSearcher _searcher;

        private static PerformanceCounter _processorCounter;
        private static PerformanceCounter _diskTransfersCounter;
        private static PerformanceCounter _diskBytesCounter;
        private static PerformanceCounter _diskReadCounter;
        private static PerformanceCounter _diskWriteCounter;
        private static PerformanceCounter _dataSentCounter;
        private static PerformanceCounter _dataReceiveCounter;
        private static PerformanceCounter _bandwidthCounter;

        private static bool _networkInstanceResolved;
        private static string _networkInstance;

        /// <summary>
        /// WMI generic query helper.
        /// </summary>
        private static object WMIQuery(string property, string classKey)
        {
            try
            {
                _searcher ??= new ManagementObjectSearcher();
                _searcher.Query = new SelectQuery("SELECT " + property + " FROM " + classKey);
                using var results = _searcher.Get();
                using var enumerator = results.GetEnumerator();
                if (enumerator.MoveNext() && enumerator.Current.Properties.Count > 0)
                {
                    return enumerator.Current.Properties[property].Value;
                }
            }
            catch
            {
                // WMI is unavailable or the class is missing; fall back to null.
            }

            return null;
        }

        private static float Sample(ref PerformanceCounter counter, string category, string name, string instance = null)
        {
            try
            {
                if (counter == null)
                {
                    lock (CounterGate)
                    {
                        counter ??= instance == null
                            ? new PerformanceCounter(category, name)
                            : new PerformanceCounter(category, name, instance, true);
                    }
                }

                return counter.NextValue();
            }
            catch
            {
                return 0f;
            }
        }

        /// <summary>
        /// Gets the CPU core count.
        /// </summary>
        public static int GetCpuCoreCount()
        {
            return Environment.ProcessorCount;
        }

        /// <summary>
        /// Gets the physical CPU core count from WMI (sum over all sockets).
        /// </summary>
        public static int GetPhysicalCoreCount()
        {
            var total = 0;
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT NumberOfCores FROM Win32_Processor");
                foreach (ManagementObject item in searcher.Get())
                {
                    if (item["NumberOfCores"] != null)
                    {
                        total += Convert.ToInt32(item["NumberOfCores"]);
                    }
                }
            }
            catch
            {
                // WMI is unavailable; caller can fall back to the logical count.
            }

            return total;
        }

        /// <summary>
        /// Gets the maximum CPU clock speed in MHz.
        /// </summary>
        public static uint GetCPUSpeed()
        {
            var result = WMIQuery("MaxClockSpeed", "Win32_Processor");
            return result == null ? 0 : Convert.ToUInt32(result);
        }

        /// <summary>
        /// Gets the CPU model name.
        /// </summary>
        public static string GetCpuType()
        {
            var result = WMIQuery("Name", "Win32_Processor");
            return result == null ? "Unknown" : result.ToString();
        }

        /// <summary>
        /// Gets the total CPU usage percentage.
        /// </summary>
        public static float GetCpuPerformance()
        {
            return Sample(ref _processorCounter, "Processor", "% Processor Time", "_Total");
        }

        /// <summary>
        /// Gets the total physical memory in bytes.
        /// </summary>
        public static ulong GetMemoryTotal()
        {
            if (TryGetMemoryStatus(out var status))
            {
                return status.ullTotalPhys;
            }

            var result = WMIQuery("TotalPhysicalMemory", "Win32_ComputerSystem");
            return result == null ? 0 : Convert.ToUInt64(result);
        }

        /// <summary>
        /// Gets the used physical memory in bytes.
        /// </summary>
        public static ulong GetMemoryUsed()
        {
            if (TryGetMemoryStatus(out var status) && status.ullTotalPhys >= status.ullAvailPhys)
            {
                return status.ullTotalPhys - status.ullAvailPhys;
            }

            return 0;
        }

        /// <summary>
        /// Gets the capacity of every physical memory module in bytes.
        /// </summary>
        public static ulong[] GetMemoryModules()
        {
            var modules = new List<ulong>();
            try
            {
                using var searcher = new ManagementObjectSearcher("SELECT Capacity FROM Win32_PhysicalMemory");
                foreach (ManagementObject item in searcher.Get())
                {
                    if (item["Capacity"] != null)
                    {
                        modules.Add(Convert.ToUInt64(item["Capacity"]));
                    }
                }
            }
            catch
            {
                // WMI is unavailable or the class is missing.
            }

            return modules.ToArray();
        }

        private static bool TryGetMemoryStatus(out MEMORYSTATUSEX status)
        {
            status = new MEMORYSTATUSEX
            {
                dwLength = (uint)Marshal.SizeOf<MEMORYSTATUSEX>()
            };

            return GlobalMemoryStatusEx(ref status);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MEMORYSTATUSEX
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
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);

        private static DriveInfo[] GetFixedDrives()
        {
            return DriveInfo.GetDrives()
                .Where(drive => drive.DriveType == DriveType.Fixed && drive.IsReady)
                .ToArray();
        }

        /// <summary>
        /// Gets the total size of every fixed partition.
        /// </summary>
        public static ulong[] GetPartionTotal()
        {
            return GetFixedDrives()
                .Select(drive => Convert.ToUInt64(drive.TotalSize))
                .ToArray();
        }

        /// <summary>
        /// Gets the used size of every fixed partition.
        /// </summary>
        public static ulong[] GetPartionUsed()
        {
            return GetFixedDrives()
                .Select(drive => Convert.ToUInt64(drive.TotalSize - drive.AvailableFreeSpace))
                .ToArray();
        }

        /// <summary>
        /// Gets the total disk size in bytes.
        /// </summary>
        public static ulong GetDiskTotal()
        {
            return GetPartionTotal().Aggregate(0UL, (total, size) => total + size);
        }

        /// <summary>
        /// Gets the used disk size in bytes.
        /// </summary>
        public static ulong GetDiskUsed()
        {
            return GetPartionUsed().Aggregate(0UL, (total, size) => total + size);
        }

        /// <summary>
        /// Gets the file-system format of every fixed partition.
        /// </summary>
        public static string[] GetDriveFormat()
        {
            return GetFixedDrives()
                .Select(drive => drive.DriveFormat)
                .Where(format => !string.IsNullOrWhiteSpace(format))
                .ToArray();
        }

        /// <summary>
        /// Gets the file-system format of the first fixed partition.
        /// </summary>
        public static string GetDiskFormat()
        {
            return GetDriveFormat().FirstOrDefault() ?? string.Empty;
        }

        /// <summary>
        /// Gets every mounted fixed volume with capacity and file-system details.
        /// </summary>
        public static List<DiskVolume> GetDiskVolumes()
        {
            var volumes = new List<DiskVolume>();
            foreach (var drive in GetFixedDrives())
            {
                try
                {
                    string label;
                    try
                    {
                        label = drive.VolumeLabel;
                    }
                    catch
                    {
                        label = string.Empty;
                    }

                    string fileSystem;
                    try
                    {
                        fileSystem = drive.DriveFormat;
                    }
                    catch
                    {
                        fileSystem = string.Empty;
                    }

                    volumes.Add(new DiskVolume
                    {
                        Name = drive.Name.TrimEnd('\\'),
                        Label = label ?? string.Empty,
                        FileSystem = fileSystem ?? string.Empty,
                        TotalSize = Convert.ToUInt64(drive.TotalSize),
                        FreeSpace = Convert.ToUInt64(drive.AvailableFreeSpace)
                    });
                }
                catch
                {
                    // Skip volumes that disappear or cannot be queried.
                }
            }

            return volumes;
        }

        /// <summary>
        /// Gets physical disk devices reported by <c>Win32_DiskDrive</c>.
        /// </summary>
        public static List<DiskDevice> GetDiskDevices()
        {
            var devices = new List<DiskDevice>();
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT Model, InterfaceType, MediaType, Size FROM Win32_DiskDrive");

                foreach (ManagementObject item in searcher.Get())
                {
                    var model = Convert.ToString(item["Model"]);
                    var size = item["Size"] == null ? 0UL : Convert.ToUInt64(item["Size"]);
                    if (string.IsNullOrWhiteSpace(model) && size == 0)
                    {
                        continue;
                    }

                    devices.Add(new DiskDevice
                    {
                        Model = string.IsNullOrWhiteSpace(model) ? "Disk" : model.Trim(),
                        InterfaceType = Convert.ToString(item["InterfaceType"]) ?? string.Empty,
                        MediaType = Convert.ToString(item["MediaType"]) ?? string.Empty,
                        Size = size
                    });
                }
            }
            catch
            {
                // WMI is unavailable.
            }

            return devices;
        }

        /// <summary>
        /// Gets the disk write throughput in bytes per second.
        /// </summary>
        public static uint GetDiskWSpeed()
        {
            return ToUInt32(Sample(ref _diskWriteCounter, "PhysicalDisk", "Disk Write Bytes/sec", "_Total"));
        }

        /// <summary>
        /// Gets the disk read throughput in bytes per second.
        /// </summary>
        public static uint GetDiskRSpeed()
        {
            return ToUInt32(Sample(ref _diskReadCounter, "PhysicalDisk", "Disk Read Bytes/sec", "_Total"));
        }

        /// <summary>
        /// Gets the combined disk throughput in bytes per second.
        /// </summary>
        public static uint GetDiskDIOSpeed()
        {
            return ToUInt32(Sample(ref _diskBytesCounter, "PhysicalDisk", "Disk Bytes/sec", "_Total"));
        }

        /// <summary>
        /// Gets the disk transfer rate in operations per second.
        /// </summary>
        public static uint GetDiskIOSpeed()
        {
            return ToUInt32(Sample(ref _diskTransfersCounter, "PhysicalDisk", "Disk Transfers/sec", "_Total"));
        }

        /// <summary>
        /// Gets the description of the active network adapter.
        /// </summary>
        public static string GetNetCardType()
        {
            return GetActiveNetworkInterface()?.Description ?? string.Empty;
        }

        /// <summary>
        /// Gets the MAC address of the active network adapter.
        /// </summary>
        public static string GetMACAddress()
        {
            return GetActiveNetworkInterface()?.GetPhysicalAddress().ToString() ?? string.Empty;
        }

        /// <summary>
        /// Gets the local IPv4 address.
        /// </summary>
        public static string GetIPV4Address()
        {
            try
            {
                return Dns.GetHostEntry(Dns.GetHostName())
                    .AddressList
                    .FirstOrDefault(address => address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    ?.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        /// <summary>
        /// Gets the local IPv6 address.
        /// </summary>
        public static string GetIPV6Address()
        {
            try
            {
                return Dns.GetHostEntry(Dns.GetHostName())
                    .AddressList
                    .FirstOrDefault(address => address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                    ?.ToString() ?? string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static bool IsSupportedAdapter(NetworkInterface adapter)
        {
            return (adapter.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211) &&
                   adapter.OperationalStatus == OperationalStatus.Up;
        }

        private static NetworkInterface GetActiveNetworkInterface()
        {
            try
            {
                return NetworkInterface.GetAllNetworkInterfaces()
                    .Where(IsSupportedAdapter)
                    .FirstOrDefault();
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Gets every active wired/wireless network adapter with its addressing details.
        /// </summary>
        public static List<NetworkAdapterInfo> GetNetworkAdapters()
        {
            var adapters = new List<NetworkAdapterInfo>();
            try
            {
                foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces().Where(IsSupportedAdapter))
                {
                    string ipv4 = string.Empty;
                    string ipv6 = string.Empty;
                    try
                    {
                        var addresses = adapter.GetIPProperties().UnicastAddresses;
                        ipv4 = addresses
                            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                            .Select(a => a.Address.ToString())
                            .FirstOrDefault() ?? string.Empty;
                        ipv6 = addresses
                            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetworkV6 && !a.Address.IsIPv6LinkLocal)
                            .Select(a => a.Address.ToString())
                            .FirstOrDefault()
                            ?? addresses
                            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetworkV6)
                            .Select(a => a.Address.ToString())
                            .FirstOrDefault()
                            ?? string.Empty;
                    }
                    catch
                    {
                        // Address information is optional.
                    }

                    string mac;
                    try
                    {
                        mac = adapter.GetPhysicalAddress().ToString();
                    }
                    catch
                    {
                        mac = string.Empty;
                    }

                    adapters.Add(new NetworkAdapterInfo
                    {
                        Name = adapter.Description,
                        InterfaceType = adapter.NetworkInterfaceType.ToString(),
                        MacAddress = mac,
                        IPV4Address = ipv4,
                        IPV6Address = ipv6,
                        Speed = adapter.Speed
                    });
                }
            }
            catch
            {
                // Network interfaces are unavailable.
            }

            return adapters;
        }

        /// <summary>
        /// Gets the description of the adapter used for performance counters.
        /// </summary>
        public static string GetActiveNetcard()
        {
            return GetActiveNetworkInterface()?.Description;
        }

        /// <summary>
        /// Gets the current network bandwidth in bits per second.
        /// </summary>
        public static float GetNetworkBandWidth()
        {
            var instance = ResolveNetworkInstance();
            return instance == null ? 0f : Sample(ref _bandwidthCounter, "Network Interface", "Current Bandwidth", instance);
        }

        /// <summary>
        /// Gets the current network receive rate in bytes per second.
        /// </summary>
        public static uint GetNetworkIn()
        {
            var instance = ResolveNetworkInstance();
            return instance == null
                ? 0
                : ToUInt32(Sample(ref _dataReceiveCounter, "Network Interface", "Bytes Received/sec", instance));
        }

        /// <summary>
        /// Gets the current network send rate in bytes per second.
        /// </summary>
        public static uint GetNetworkOut()
        {
            var instance = ResolveNetworkInstance();
            return instance == null
                ? 0
                : ToUInt32(Sample(ref _dataSentCounter, "Network Interface", "Bytes Sent/sec", instance));
        }

        /// <summary>
        /// Resolves the performance-counter instance name for the active adapter.
        /// Counter instance names replace characters such as <c>(</c>, <c>)</c> and
        /// <c>#</c> with <c>[</c>, <c>]</c> and <c>_</c>.
        /// </summary>
        private static string ResolveNetworkInstance()
        {
            if (_networkInstanceResolved)
            {
                return _networkInstance;
            }

            lock (CounterGate)
            {
                if (_networkInstanceResolved)
                {
                    return _networkInstance;
                }

                try
                {
                    var names = new PerformanceCounterCategory("Network Interface").GetInstanceNames();
                    var description = GetActiveNetworkInterface()?.Description;
                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        var normalized = NormalizeCounterInstanceName(description);
                        _networkInstance =
                            names.FirstOrDefault(name => string.Equals(name, normalized, StringComparison.OrdinalIgnoreCase)) ??
                            names.FirstOrDefault(name => name.StartsWith(normalized, StringComparison.OrdinalIgnoreCase)) ??
                            names.FirstOrDefault(name =>
                                NormalizeCounterInstanceName(name).StartsWith(normalized, StringComparison.OrdinalIgnoreCase));
                    }

                    _networkInstance ??= names.FirstOrDefault();
                }
                catch
                {
                    _networkInstance = null;
                }

                _networkInstanceResolved = true;
                return _networkInstance;
            }
        }

        private static string NormalizeCounterInstanceName(string name)
        {
            return name
                .Replace('#', '_')
                .Replace('(', '[')
                .Replace(')', ']');
        }

        private static uint ToUInt32(float value)
        {
            return value <= 0 ? 0 : Convert.ToUInt32(value);
        }

        /// <summary>
        /// Gets the current process list.
        /// </summary>
        public static List<Proces> GetProcessList()
        {
            var result = new List<Proces>();

            // Win32_Process is dramatically faster than opening every process and
            // reading MainModule/FileVersionInfo (which can take tens of seconds).
            try
            {
                using var searcher = new ManagementObjectSearcher(
                    "SELECT Name, ProcessId, WorkingSetSize, ExecutablePath FROM Win32_Process");

                foreach (ManagementObject item in searcher.Get())
                {
                    var fileName = Convert.ToString(item["Name"]);
                    var name = System.IO.Path.GetFileNameWithoutExtension(fileName ?? string.Empty);

                    result.Add(new Proces
                    {
                        Name = name,
                        ProcessId = item["ProcessId"] == null ? 0 : Convert.ToInt32(item["ProcessId"]),
                        Memory = item["WorkingSetSize"] == null ? 0 : Convert.ToInt64(item["WorkingSetSize"]),
                        Path = Convert.ToString(item["ExecutablePath"]),
                        Description = name
                    });
                }
            }
            catch
            {
                foreach (var process in Process.GetProcesses())
                {
                    result.Add(new Proces
                    {
                        Name = process.ProcessName,
                        ProcessId = SafeProcessId(process),
                        Memory = process.PagedMemorySize64,
                        Description = process.ProcessName
                    });
                }
            }

            return result;
        }

        private static int SafeProcessId(Process process)
        {
            try
            {
                return process.Id;
            }
            catch
            {
                return 0;
            }
        }
    }
}
