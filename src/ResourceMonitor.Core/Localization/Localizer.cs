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
                ["Mode.Overview"] = "Overview",
                ["Mode.Processes"] = "Processes",
                ["Info.PhysicalCores"] = "Physical cores",
                ["Info.LogicalProcessors"] = "Logical processors",
                ["Info.Slots"] = "Slots",
                ["Info.Slot"] = "Slot",
                ["Info.Modules"] = "Modules",
                ["Info.Size"] = "Size",
                ["Info.Disks"] = "Disks",
                ["Info.Volumes"] = "Volumes",
                ["Info.FileSystem"] = "File system",
                ["Info.Label"] = "Label",
                ["Info.Adapters"] = "Adapters",
                ["Info.Type"] = "Type",
                ["Info.Interface"] = "Interface",
                ["Info.Media"] = "Media",
                ["Info.IPv6"] = "IPv6",
                ["Info.LinkSpeed"] = "Link speed",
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
                ["Process.Name"] = "Process",
                ["Process.Pid"] = "PID",
                ["Process.Memory"] = "Memory",
                ["Process.Path"] = "Path"
            };

        private static readonly IReadOnlyDictionary<string, string> Chinese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Mode.Overview"] = "总览",
                ["Mode.Processes"] = "进程",
                ["Info.PhysicalCores"] = "物理核心",
                ["Info.LogicalProcessors"] = "逻辑处理器",
                ["Info.Slots"] = "插槽",
                ["Info.Slot"] = "插槽",
                ["Info.Modules"] = "内存条",
                ["Info.Size"] = "容量",
                ["Info.Disks"] = "磁盘",
                ["Info.Volumes"] = "分区",
                ["Info.FileSystem"] = "文件系统",
                ["Info.Label"] = "卷标",
                ["Info.Adapters"] = "网卡",
                ["Info.Type"] = "类型",
                ["Info.Interface"] = "接口",
                ["Info.Media"] = "介质",
                ["Info.IPv6"] = "IPv6",
                ["Info.LinkSpeed"] = "连接速度",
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
                ["Process.Name"] = "进程",
                ["Process.Pid"] = "PID",
                ["Process.Memory"] = "内存",
                ["Process.Path"] = "路径"
            };

        private static readonly IReadOnlyDictionary<string, string> Japanese =
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["Mode.Overview"] = "概要",
                ["Mode.Processes"] = "プロセス",
                ["Info.PhysicalCores"] = "物理コア",
                ["Info.LogicalProcessors"] = "論理プロセッサ",
                ["Info.Slots"] = "スロット",
                ["Info.Slot"] = "スロット",
                ["Info.Modules"] = "モジュール",
                ["Info.Size"] = "容量",
                ["Info.Disks"] = "ディスク",
                ["Info.Volumes"] = "ボリューム",
                ["Info.FileSystem"] = "ファイル システム",
                ["Info.Label"] = "ラベル",
                ["Info.Adapters"] = "アダプター",
                ["Info.Type"] = "種類",
                ["Info.Interface"] = "インターフェイス",
                ["Info.Media"] = "メディア",
                ["Info.IPv6"] = "IPv6",
                ["Info.LinkSpeed"] = "リンク速度",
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
