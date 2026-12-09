namespace ResourceMonitor.Core
{
    /// <summary>
    /// Process model.
    /// </summary>
    public class Proces
    {
        /// <summary>
        /// Process name (without the executable extension).
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Operating-system process identifier.
        /// </summary>
        public int ProcessId { get; set; }

        /// <summary>
        /// Working-set memory in bytes.
        /// </summary>
        public long Memory { get; set; }

        /// <summary>
        /// Executable path, when it can be resolved.
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// Human-readable description. Falls back to the process name.
        /// </summary>
        public string Description { get; set; }
    }
}
