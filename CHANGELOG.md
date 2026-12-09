# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Changed

- Modernising the application: retargeting to the current .NET line and moving to a
  standard solution layout (see upcoming 2.x releases).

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
