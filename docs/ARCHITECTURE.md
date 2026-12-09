# Architecture

ResourceMonitor is a WinUI 3 desktop application that displays live Windows
resource usage. It is split into a reusable information layer and a thin UI layer.

## Projects

| Project | Target | Responsibility |
| --- | --- | --- |
| `src/ResourceMonitor.Core` | `net10.0-windows` | Models (`Cpu`, `Memory`, `Disk`, `NetWork`, `Proces`), the `Information` aggregate, and Windows metric collection in `Util`. |
| `src/ResourceMonitor.App` | `net10.0-windows10.0.19041.0` | WinUI 3 shell, pages, controls, and the background `MonitorService`. |
| `tests/ResourceMonitor.Core.Tests` | `net10.0-windows` | xUnit tests for pure logic such as `FormatTool`. |
| `tools/ResourceMonitor.Diagnostics` | `net10.0-windows` | Manual console for probing system metrics. |

## Data flow

```
Windows APIs (WMI / PerformanceCounter / Win32)
        │
        ▼
   Util (Core)  ──►  Information (Core, snapshot)
        │                     │
        │                     ▼
        │            MonitorService (App)
        │            • System.Threading.Timer, every 2 s
        │            • serialises refreshes with a lock
        │            • never touches the UI thread
        ▼                     │
   DashboardPage / DetailPage (WinUI)
   • DispatcherTimer every 2 s
   • read the latest snapshot and update controls
```

### Initialisation

`Information.InflatInformation()` reads static information (CPU model, core count,
memory size, partitions, adapter addresses). It runs once, on the background
timer, so slow WMI calls never delay window creation.

`Information.UpdatePerformance()` refreshes volatile values (CPU usage, used
memory, disk throughput, network rates, process list).

### Threading

- A single `System.Threading.Timer` performs all collection work. An
  `Interlocked` guard prevents overlapping refreshes.
- A `lock` protects the `Information` snapshot while it is being updated.
- UI pages use `Microsoft.UI.Xaml.DispatcherTimer` and only read values; they do
  not perform collection.

## Metric collection (`Util`)

- Performance counters are created lazily and sampled through a fault-tolerant
  helper, so a missing counter yields `0` instead of breaking the refresh.
- Network counter instance names are normalised (`(`, `)`, `#` → `[`, `]`, `_`)
  to match the `Network Interface` category naming.
- Physical memory uses `GlobalMemoryStatusEx`; WMI is a fallback.
- The process list uses a single `Win32_Process` WQL query (PID, working set,
  executable path). Reading per-process `MainModule`/`FileVersionInfo` was removed
  because it can take tens of seconds.

## UI

- `MainWindow` hosts a `Frame` and applies an optional Mica backdrop.
- `DashboardPage` shows four `ResourceCard` controls (native determinate
  `ProgressRing` + key metrics) and navigates to the detail page on tap.
- `DetailPage` is a `TabView` with CPU, Memory, Disk and Network history charts
  (`ChartPanel`, powered by LiveCharts2) and a process `ListView`.
- `MonitorService` is created in `App.OnLaunched` and stopped when the window
  closes.
- UI strings come from `ResourceMonitor.Core.Localization.Localizer`, which follows
  the Windows UI language and supports English, Simplified Chinese and Japanese.

## Error handling

- Collection failures are swallowed per metric so the application keeps showing
  the last good snapshot.
- Unhandled UI exceptions are written to `startup-error.log` next to the
  executable by `App.Log`.
- Startup steps that are not essential (Mica, window icon) are best-effort.

## Extending

To add a metric:

1. Add the value to the relevant model in `ResourceMonitor.Core`.
2. Populate it in `Information.InflatInformation` (static) or
   `UpdatePerformance` (volatile).
3. Surface it in a card (`DashboardPage`) and/or a detail chart
   (`DetailPage` + `ChartPanel`).
4. Add unit tests for any pure calculation.
