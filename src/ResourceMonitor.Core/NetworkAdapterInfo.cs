namespace ResourceMonitor.Core
{
    /// <summary>
    /// An active network adapter with its addressing information.
    /// </summary>
    public class NetworkAdapterInfo
    {
        public string Name { get; set; }

        public string InterfaceType { get; set; }

        public string MacAddress { get; set; }

        public string IPV4Address { get; set; }

        public string IPV6Address { get; set; }

        /// <summary>
        /// Link speed in bits per second.
        /// </summary>
        public long Speed { get; set; }
    }
}
