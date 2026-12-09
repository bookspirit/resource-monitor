using System;
using System.Collections.Generic;
using System.Globalization;

namespace ResourceMonitor.Core.Localization
{
    /// <summary>
    /// Lightweight UI string localiser. Follows the Windows UI language and can be
    /// overridden with the <c>RESOURCEMONITOR_LANG</c> environment variable or
    /// <see cref="UseLanguage"/>.
    /// </summary>
    public static class Localizer
    {
        private static readonly IReadOnlyDictionary<string, string> English =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Dashboard.Title"] = "Resource Monitor",
                ["Dashboard.Subtitle"] = "Live system resource usage, refreshed every two seconds.",
                ["Card.Cpu"] = "CPU",
                ["Card.Memory"] = "Memory",
                ["Card.Disk"] = "Disk",
                ["Card.Network"] = "Network",
                ["Stat.Cores"] = "Cores",
                ["Stat.Model"] = "Model",
                ["Stat.Frequency"] = "Frequency",
                ["Stat.Total"] = "Total",
                ["Stat.Used"] = "Used",
                ["Stat.Free"] = "Free",
                ["Stat.Partitions"] = "Partitions",
                ["Stat.Adapter"] = "Adapter",
                ["Stat.Ipv4"] = "IPv4",
                ["Stat.Mac"] = "MAC",
                ["Warning.HighLoadTitle"] = "High load",
                ["Warning.HighLoadMessage"] = "CPU or memory usage is above 90%.",
                ["Detail.Back"] = "Back",
                ["Detail.Cpu"] = "CPU details",
                ["Detail.Memory"] = "Memory details",
                ["Detail.Disk"] = "Disk details",
                ["Detail.Network"] = "Network details",
                ["Detail.Processes"] = "Processes",
                ["Chart.CpuUsage"] = "CPU usage",
                ["Chart.MemoryUsed"] = "Memory used",
                ["Chart.DiskThroughput"] = "Disk throughput",
                ["Chart.NetworkReceived"] = "Network received",
                ["Process.Name"] = "Process",
                ["Process.Pid"] = "PID",
                ["Process.Memory"] = "Memory",
                ["Process.Path"] = "Path"
            };

        private static readonly IReadOnlyDictionary<string, string> Chinese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Dashboard.Title"] = "资源监视器",
                ["Dashboard.Subtitle"] = "实时系统资源使用情况，每两秒刷新。",
                ["Card.Cpu"] = "CPU",
                ["Card.Memory"] = "内存",
                ["Card.Disk"] = "磁盘",
                ["Card.Network"] = "网络",
                ["Stat.Cores"] = "核心数",
                ["Stat.Model"] = "型号",
                ["Stat.Frequency"] = "频率",
                ["Stat.Total"] = "总计",
                ["Stat.Used"] = "已用",
                ["Stat.Free"] = "可用",
                ["Stat.Partitions"] = "分区数",
                ["Stat.Adapter"] = "网卡",
                ["Stat.Ipv4"] = "IPv4",
                ["Stat.Mac"] = "MAC",
                ["Warning.HighLoadTitle"] = "高负载",
                ["Warning.HighLoadMessage"] = "CPU 或内存使用率超过 90%。",
                ["Detail.Back"] = "返回",
                ["Detail.Cpu"] = "CPU 详情",
                ["Detail.Memory"] = "内存详情",
                ["Detail.Disk"] = "磁盘详情",
                ["Detail.Network"] = "网络详情",
                ["Detail.Processes"] = "进程",
                ["Chart.CpuUsage"] = "CPU 使用率",
                ["Chart.MemoryUsed"] = "已用内存",
                ["Chart.DiskThroughput"] = "磁盘吞吐量",
                ["Chart.NetworkReceived"] = "网络接收速率",
                ["Process.Name"] = "进程",
                ["Process.Pid"] = "PID",
                ["Process.Memory"] = "内存",
                ["Process.Path"] = "路径"
            };

        private static readonly IReadOnlyDictionary<string, string> Japanese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Dashboard.Title"] = "リソース モニター",
                ["Dashboard.Subtitle"] = "システム リソースの使用状況を 2 秒ごとに更新します。",
                ["Card.Cpu"] = "CPU",
                ["Card.Memory"] = "メモリ",
                ["Card.Disk"] = "ディスク",
                ["Card.Network"] = "ネットワーク",
                ["Stat.Cores"] = "コア数",
                ["Stat.Model"] = "モデル",
                ["Stat.Frequency"] = "周波数",
                ["Stat.Total"] = "合計",
                ["Stat.Used"] = "使用中",
                ["Stat.Free"] = "空き",
                ["Stat.Partitions"] = "パーティション",
                ["Stat.Adapter"] = "アダプター",
                ["Stat.Ipv4"] = "IPv4",
                ["Stat.Mac"] = "MAC",
                ["Warning.HighLoadTitle"] = "高負荷",
                ["Warning.HighLoadMessage"] = "CPU またはメモリの使用率が 90% を超えています。",
                ["Detail.Back"] = "戻る",
                ["Detail.Cpu"] = "CPU の詳細",
                ["Detail.Memory"] = "メモリの詳細",
                ["Detail.Disk"] = "ディスクの詳細",
                ["Detail.Network"] = "ネットワークの詳細",
                ["Detail.Processes"] = "プロセス",
                ["Chart.CpuUsage"] = "CPU 使用率",
                ["Chart.MemoryUsed"] = "メモリ使用量",
                ["Chart.DiskThroughput"] = "ディスク スループット",
                ["Chart.NetworkReceived"] = "ネットワーク受信",
                ["Process.Name"] = "プロセス",
                ["Process.Pid"] = "PID",
                ["Process.Memory"] = "メモリ",
                ["Process.Path"] = "パス"
            };

        private static string _override;

        /// <summary>
        /// The effective language code: <c>en</c>, <c>zh</c> or <c>ja</c>.
        /// </summary>
        public static string CurrentLanguage => ResolveLanguage();

        /// <summary>
        /// Forces a language (<c>en</c>, <c>zh-CN</c>, <c>ja-JP</c>, ...).
        /// </summary>
        public static void UseLanguage(string language)
        {
            _override = Normalize(language);
        }

        /// <summary>
        /// Clears any override and returns to the OS UI language.
        /// </summary>
        public static void UseSystemLanguage()
        {
            _override = null;
        }

        /// <summary>
        /// Gets the localised string for <paramref name="key"/>, falling back to
        /// English and finally to the key itself.
        /// </summary>
        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            if (Table(CurrentLanguage).TryGetValue(key, out var value))
            {
                return value;
            }

            if (English.TryGetValue(key, out var fallback))
            {
                return fallback;
            }

            return key;
        }

        private static IReadOnlyDictionary<string, string> Table(string language)
        {
            return language switch
            {
                "zh" => Chinese,
                "ja" => Japanese,
                _ => English
            };
        }

        private static string ResolveLanguage()
        {
            if (!string.IsNullOrEmpty(_override))
            {
                return _override;
            }

            var fromEnvironment = Environment.GetEnvironmentVariable("RESOURCEMONITOR_LANG");
            if (!string.IsNullOrWhiteSpace(fromEnvironment))
            {
                return Normalize(fromEnvironment);
            }

            return Normalize(CultureInfo.CurrentUICulture.Name);
        }

        private static string Normalize(string language)
        {
            if (string.IsNullOrWhiteSpace(language))
            {
                return "en";
            }

            var code = language.Trim().ToLowerInvariant();
            if (code.StartsWith("zh", StringComparison.Ordinal))
            {
                return "zh";
            }

            if (code.StartsWith("ja", StringComparison.Ordinal))
            {
                return "ja";
            }

            return "en";
        }
    }
}
