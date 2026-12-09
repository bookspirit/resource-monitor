# ResourceMonitor

A lightweight Windows application for viewing live system resource usage — CPU,
memory, disk and network — in a Windows Resource Manager–style dashboard.

> **Project status**
> The original **1.0** line is a legacy WPF / .NET Framework 4.8 application and is
> tagged [`v1.0.0`](https://github.com/bookspirit/resource-monitor/releases/tag/v1.0.0).
> The repository is now being modernised: projects target the current .NET
> (`net10.0-windows`) and the UI is being rebuilt with **WinUI 3** for the
> upcoming **2.0** release.

## Features

- **CPU** — usage, model, core count and frequency.
- **Memory** — total and used physical memory.
- **Disk** — partition capacity, combined usage, throughput and IOPS.
- **Network** — adapter, MAC / IPv4 / IPv6, send and receive rates.
- **Processes** — live list with memory usage and description.
- **Charts** — historical and doughnut visualisations.
- Automatic refresh every two seconds.

## Requirements

- Windows 10 1809 or later (x64).
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (pinned by `global.json`).

## Getting started

```powershell
# restore and build
dotnet build ResourceMonitor.sln -c Release

# run the unit tests
dotnet test ResourceMonitor.sln -c Release

# launch the application
dotnet run --project src/ResourceMonitor.App -c Release
```

## Repository layout

```
.
├─ src/
│  ├─ ResourceMonitor.App/        # WPF desktop application (UI)
│  └─ ResourceMonitor.Core/       # Resource models + Windows metric collection
├─ tests/
│  └─ ResourceMonitor.Core.Tests/ # xUnit unit tests
├─ tools/
│  └─ ResourceMonitor.Diagnostics/# Manual diagnostics console
├─ docs/
│  └─ release-notes/              # Per-release notes
├─ Directory.Build.props          # Shared MSBuild settings
├─ Directory.Packages.props       # Central package management
├─ global.json                    # Pinned .NET SDK
└─ ResourceMonitor.sln
```

## Technology

| Area | Choice |
| --- | --- |
| Runtime | .NET 10 (`net10.0-windows`) |
| UI | WPF (transitional; WinUI 3 in 2.0) |
| Charts | LiveCharts (transitional; LiveCharts2 in 2.0) |
| Metrics | WMI (`System.Management`) + `PerformanceCounter` |
| Tests | xUnit |
| Packaging | Central package management |

## Roadmap

- [x] **1.0** — legacy WPF baseline (`.NET Framework 4.8`).
- [x] Move to SDK-style projects on current .NET and a standard solution layout.
- [ ] Rebuild the UI with **WinUI 3** and upgrade charting to a current library.
- [ ] **2.0** — GitHub automation, docs, packaging and release.

## License

[MIT](LICENSE) © 2022 bookspirit
