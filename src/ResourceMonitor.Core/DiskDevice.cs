namespace ResourceMonitor.Core
{
    /// <summary>
    /// A physical disk device reported by WMI (<c>Win32_DiskDrive</c>).
    /// </summary>
    public class DiskDevice
    {
        public string Model { get; set; }

        public string InterfaceType { get; set; }

        public string MediaType { get; set; }

        public ulong Size { get; set; }
    }
}
