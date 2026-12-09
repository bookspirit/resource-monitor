using System;
using System.Collections.Generic;
using System.Threading;

using ResourceMonitor.Core;

namespace ResourceMonitor.Services
{
    /// <summary>
    /// Owns the shared <see cref="Information"/> snapshot and refreshes it on a
    /// background timer so that WMI / performance-counter calls never block the UI.
    /// </summary>
    public sealed class MonitorService
    {
        private static readonly TimeSpan RefreshInterval = TimeSpan.FromSeconds(2);

        private readonly object _gate = new();
        private Timer _timer;
        private int _updating;
        private bool _initialized;

        public Information Information { get; } = new();

        public void Start()
        {
            // Populate and refresh entirely on the background timer: WMI and
            // performance-counter queries can take seconds and must not block startup.
            _timer = new Timer(_ => Update(), null, TimeSpan.Zero, RefreshInterval);
        }

        public void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        /// <summary>
        /// Returns a stable copy of the latest process list.
        /// </summary>
        public List<Proces> GetProcesses()
        {
            lock (_gate)
            {
                return new List<Proces>(Information.ProcessInfo);
            }
        }

        private void Update()
        {
            if (Interlocked.Exchange(ref _updating, 1) == 1)
            {
                return;
            }

            try
            {
                lock (_gate)
                {
                    if (!_initialized)
                    {
                        Information.InflatInformation();
                        _initialized = true;
                    }

                    Information.UpdatePerformance();
                }
            }
            catch
            {
                // Keep the previous snapshot if a refresh fails.
            }
            finally
            {
                Volatile.Write(ref _updating, 0);
            }
        }
    }
}
