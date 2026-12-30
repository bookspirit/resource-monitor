# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [2.2.1] - 2026-12-30

### Changed

- Detail tabs now use a **vertical layout**: the history chart spans the full
  width on top, with the resource-specific information panel below (scrollable,
  max 220 px) instead of a narrow left/right split.
- Version bumped to **2.2.1**.

## [2.2.0] - 2026-12-30

### Added

- Per-resource information panels on each detail tab:
  - **CPU** — model, physical cores, logical processors and frequency.
  - **Memory** — total/used/free, slot count and per-module capacities.
  - **Disk** — aggregate usage plus every physical disk (model, size, interface,
    media) and every fixed volume (name/label, file system, total/used/free).
  - **Network** — every active adapter (type, MAC, IPv4/IPv6, link speed).
- Core models `DiskVolume`, `DiskDevice`, `NetworkAdapterInfo`; physical/logical
  CPU counts; memory module capacities; `Disk.Volumes`, `Disk.Devices` and
  `NetWork.Adapters`.
- Version bumped to **2.2.0**.

## [2.1.2] - 2026-12-30

### Changed

- Replaced the overview-page → detail-page navigation with a single page and a
  **compact, left-aligned top tab bar**: `Overview` first, then one tab per
  resource (CPU, Memory, Disk, Network) plus `Processes`.
- Each resource tab shows that resource's full history chart; removed the back
  button, detail header, tab strip and separate chart grid.
- Removed the large dashboard title/subtitle and other static explanatory text;
  only tab titles, labels and data remain.
- Tab bar and page margins are tight; overview cards and charts now stretch to
  fill the window to avoid blank areas. Default window size is 1120 × 760.
- Version bumped to **2.1.2**.

## [2.1.1] - 2026-12-30

### Changed

- **Compact UI layout**: reduced page margins and card spacing, tighter cards with
  smaller typography and progress rings on the dashboard, compact tabs and
  process rows on the detail page, and a shorter chart panel.
- Version bumped to **2.1.1**.

## [2.1.0] - 2026-12-30

### Added

- UI localisation for **English**, **Simplified Chinese** and **Japanese**,
  following the Windows UI language. Override with `RESOURCEMONITOR_LANG`.
- Unit tests for the localiser (culture selection and fallbacks).

### Changed

- Detail charts are presented on a rounded dark panel so the LiveCharts surface
  blends with the application theme.
- Version bumped to **2.1.0**.

## [2.0.0] - 2026-12-09

The modernisation release: a complete rebuild on current .NET with a WinUI 3
interface.

### Added

- **WinUI 3 dashboard** with CPU, memory, disk and network cards and native
  determinate progress rings.
- **Detail page** with per-resource rolling history charts and a live process list
  (name, PID, working-set memory, executable path).
- `MonitorService` background refresh with a two-second timer.
- `tests/ResourceMonitor.Core.Tests` xUnit test project (12 tests).
- GitHub Actions **build/test** and **release** workflows.
- Repository documentation: `CONTRIBUTING.md`, `SECURITY.md`,
  `CODE_OF_CONDUCT.md`, issue/PR templates, `docs/ARCHITECTURE.md`.

### Changed

- All projects converted to **SDK-style** projects targeting `net10.0-windows`.
- Application rebuilt with **WinUI 3** (Windows App SDK 2.7), unpackaged and
  self-contained for `win-x64`.
- Charting upgraded from `LiveCharts 0.9.7` to **LiveCharts2**
  (`LiveChartsCore.SkiaSharpView.WinUI 2.2`).
- Repository reorganised into the standard `src/`, `tests/`, `tools/`, `docs/`
  layout.
- Renamed the `Utility` library to **`ResourceMonitor.Core`**.
- Adopted central package management, `Directory.Build.props`, `global.json`
  (pinned SDK) and `.editorconfig`.
- Dependencies moved from `packages.config` to `PackageReference`.
- Moved the exploratory `Test` console to `tools/ResourceMonitor.Diagnostics`.

### Fixed

- Repaired the broken `Tool`/`Utility` project reference that prevented the 1.0
  solution from building.
- Metric collection no longer blocks the UI thread during startup or refresh.
- Performance counters are created lazily and are fault tolerant.
- Network performance-counter instance names are normalised, fixing
  `Instance '...' does not exist in the specified Category`.
- Physical memory is read via `GlobalMemoryStatusEx` for reliability.
- Disk partition enumeration is consistent and guards against missing drives.
- Process list collection replaced an extremely slow `MainModule` lookup with a
  fast `Win32_Process` query.

### Removed

- Legacy WPF views, controls, converters and `WatcherThread`.
- Unused `MahApps.Metro`, `ControlzEx` and `Microsoft.Xaml.Behaviors.Wpf`
  dependencies.
- `Properties/Resources`, `Properties/Settings` and framework `App.config`
  boilerplate.

## [1.0.0] - 2026-12-09

The first tagged release. This is the **legacy WPF baseline**: the original
application as it existed before the modernisation work.

### Added

- Real-time system resource monitoring for **CPU**, **memory**, **disk** and **network**.
- Simple overview page with per-resource cards.
- Detail page with LiveCharts line/doughnut visualisations and a live process list.
- WMI / `PerformanceCounter` based metrics collection.
- Idle-thread watcher that refreshes performance data every two seconds.

### Technical

- .NET Framework 4.8, WPF, `packages.config` based dependency management.
- MahApps.Metro 2.4.9, ControlzEx 5.0.1, LiveCharts 0.9.7,
  Microsoft.Xaml.Behaviors.Wpf 1.1.39.

### Known limitations

- Legacy (non-SDK) project format with the `Tool`/`Utility` project-reference
  mismatch; the solution does not build without manual fixes.
- Requires the .NET Framework 4.8 targeting pack and NuGet packages restored
  separately.
- No automated tests, CI or packaging.

[Unreleased]: https://github.com/bookspirit/resource-monitor/compare/v2.2.1...HEAD
[2.2.1]: https://github.com/bookspirit/resource-monitor/compare/v2.2.0...v2.2.1
[2.2.0]: https://github.com/bookspirit/resource-monitor/compare/v2.1.2...v2.2.0
[2.1.2]: https://github.com/bookspirit/resource-monitor/compare/v2.1.1...v2.1.2
[2.1.1]: https://github.com/bookspirit/resource-monitor/compare/v2.1.0...v2.1.1
[2.1.0]: https://github.com/bookspirit/resource-monitor/compare/v2.0.0...v2.1.0
[2.0.0]: https://github.com/bookspirit/resource-monitor/compare/v1.0.0...v2.0.0
[1.0.0]: https://github.com/bookspirit/resource-monitor/releases/tag/v1.0.0
