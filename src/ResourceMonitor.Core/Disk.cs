using System.Collections.Generic;

namespace ResourceMonitor.Core
{
    /// <summary>
    /// Disk model.
    /// </summary>
    public class Disk
    {
        /// <summary>
        /// Total disk storage in bytes.
        /// </summary>
        public ulong TotalSize { get; set; }

        /// <summary>
        /// Used disk storage in bytes.
        /// </summary>
        public ulong UsedSize { get; set; }

        /// <summary>
        /// Total size of every fixed partition.
        /// </summary>
        public ulong[] PartionTotal { get; set; }

        /// <summary>
        /// Used size of every fixed partition.
        /// </summary>
        public ulong[] PartionUsed { get; set; }

        /// <summary>
        /// File system of every fixed partition.
        /// </summary>
        public string[] PartionType { get; set; }

        /// <summary>
        /// File system of the first fixed partition.
        /// </summary>
        public string DiskType { get; set; }

        /// <summary>
        /// Disk transfer rate (IOPS).
        /// </summary>
        public uint DiskRSpeed { get; set; }

        /// <summary>
        /// Disk throughput in bytes per second.
        /// </summary>
        public uint DiskWSpeed { get; set; }

        /// <summary>
        /// Disk transfer rate (IOPS).
        /// </summary>
        public uint DiskIOPS { get; set; }

        /// <summary>
        /// Mounted fixed volumes/partitions.
        /// </summary>
        public List<DiskVolume> Volumes { get; set; } = new List<DiskVolume>();

        /// <summary>
        /// Physical disk devices.
        /// </summary>
        public List<DiskDevice> Devices { get; set; } = new List<DiskDevice>();

        /// <summary>
        /// Partition count.
        /// </summary>
        public int PartionCount
        {
            get
            {
                if (PartionTotal == null)
                    return 0;
                return PartionTotal.Length;
            }
        }
    }
}
