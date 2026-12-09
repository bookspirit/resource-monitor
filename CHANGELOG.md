# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Converted the solution to SDK-style projects targeting **.NET 10**
  (`net10.0-windows`), replacing the legacy .NET Framework 4.8 projects.
- Reorganised the repository into a standard `src/` · `tests/` · `tools/` · `docs/`
  layout.
- Introduced `global.json` (pinned SDK), `Directory.Build.props`,
  `Directory.Packages.props` (central package management) and `.editorconfig`.
- Migrated dependencies from `packages.config` to `PackageReference`.
- Renamed the `Utility` library to **`ResourceMonitor.Core`**
  (namespace `ResourceMonitor.Core`) and the `Test` console to
  `tools/ResourceMonitor.Diagnostics`.
- Removed unused MahApps.Metro / ControlzEx / XAML Behaviors references.

### Fixed

- Repaired the broken `Tool`/`Utility` project reference so the solution builds.
- Removed the `Properties` resource/settings boilerplate and framework-specific
  `App.config` binding redirects (no longer needed).

### Added

- `tests/ResourceMonitor.Core.Tests` xUnit test project.

### Changed (WinUI milestone)

- Rebuilt the desktop UI with **WinUI 3** (Windows App SDK 2.7), replacing WPF.
  The app is an unpackaged, self-contained `win-x64` build.
- Replaced the legacy `LiveCharts 0.9.x` dependency with **LiveCharts2**
  (`LiveChartsCore.SkiaSharpView.WinUI` 2.2) rolling-history line charts.
- Dashboard resource cards now use native determinate `ProgressRing` indicators.
- Process list now comes from a fast `Win32_Process` query and shows PID,
  working-set memory and executable path.
- Moved all WMI / performance-counter work onto a background timer so startup and
  the UI never block.

### Fixed (performance & robustness)

- `Util` counters are created lazily and each sample is fault tolerant.
- Network performance-counter instances are resolved by normalising
  `(` `)` `#` to `[` `]` `_`, fixing the "instance does not exist" error.
- Physical memory is read through `GlobalMemoryStatusEx`, which is faster and more
  reliable than the `Memory\Available Bytes` counter.
- Disk partition enumeration is consistent and guards against missing drives.

### Removed

- Legacy WPF views, controls, converters and the background `WatcherThread`.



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

[Unreleased]: https://github.com/bookspirit/resource-monitor/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/bookspirit/resource-monitor/releases/tag/v1.0.0
