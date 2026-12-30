using System.Collections.Generic;

namespace ResourceMonitor.Core
{
    /// <summary>
    /// Network model.
    /// </summary>
    public class NetWork
    {
        /// <summary>
        /// Active adapter description (primary adapter).
        /// </summary>
        public string NetCardType { get; set; }

        /// <summary>
        /// MAC address of the primary adapter.
        /// </summary>
        public string MacAddress { get; set; }

        /// <summary>
        /// Primary IPv4 address.
        /// </summary>
        public string IPV4Address { get; set; }

        /// <summary>
        /// Primary IPv6 address.
        /// </summary>
        public string IPV6Address { get; set; }

        /// <summary>
        /// Receive rate in bytes per second.
        /// </summary>
        public ulong DataInSpeed { get; set; }

        /// <summary>
        /// Send rate in bytes per second.
        /// </summary>
        public ulong DataOutSpeed { get; set; }

        /// <summary>
        /// All active network adapters.
        /// </summary>
        public List<NetworkAdapterInfo> Adapters { get; set; } = new List<NetworkAdapterInfo>();
    }
}
