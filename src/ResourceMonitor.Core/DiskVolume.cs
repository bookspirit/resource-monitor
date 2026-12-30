namespace ResourceMonitor.Core
{
    /// <summary>
    /// A mounted fixed volume (partition) on the system.
    /// </summary>
    public class DiskVolume
    {
        public string Name { get; set; }

        public string Label { get; set; }

        public string FileSystem { get; set; }

        public ulong TotalSize { get; set; }

        public ulong FreeSpace { get; set; }

        public ulong UsedSize => TotalSize >= FreeSpace ? TotalSize - FreeSpace : 0;
    }
}
