# ResourceMonitor

[![build](https://github.com/bookspirit/resource-monitor/actions/workflows/build.yml/badge.svg)](https://github.com/bookspirit/resource-monitor/actions/workflows/build.yml)
[![release](https://img.shields.io/github/v/release/bookspirit/resource-monitor?sort=semver)](https://github.com/bookspirit/resource-monitor/releases)
[![license](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![.NET](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com)

Product page: <https://bookspirit.github.io/resource-monitor/>

A lightweight Windows application for viewing live system resource usage — CPU,
memory, disk and network — in a Windows Resource Manager–style dashboard.

| Dashboard | Detail |
| --- | --- |
| ![Dashboard](docs/images/dashboard.png) | ![Detail](docs/images/detail.png) |

*Screenshots use illustrative sample data (no real IP, MAC or host information).*

> **Project status**
> The original **1.0** line is a legacy WPF / .NET Framework 4.8 application and is
> tagged [`v1.0.0`](https://github.com/bookspirit/resource-monitor/releases/tag/v1.0.0).
> The repository runs on the current .NET (`net10.0-windows`) with a **WinUI 3**
> interface. **2.0** is released; **2.1** adds English / 简体中文 / 日本語
> localisation.

## Features

- **CPU** — usage, model, core count and frequency.
- **Memory** — total, used and free physical memory.
- **Disk** — partition capacity, combined usage and partition count.
- **Network** — adapter, MAC / IPv4 addresses and link utilisation.
- **Processes** — live list with PID, working-set memory and executable path.
- **Live charts** — rolling history line charts (LiveCharts2) on the detail page.
- **Localisation** — English, 简体中文 and 日本語, following the Windows UI language.
- **Tabbed view** — a compact top-left tab bar with Overview plus one tab per
  resource (CPU, Memory, Disk, Network) and Processes.
- **Resource details** — CPU hardware/cores, memory modules, multiple disks and
  volumes, and multiple network adapters per tab.
- Automatic background refresh every two seconds.

## Requirements

- Windows 10 1809 or later (x64).
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (pinned by `global.json`).
- No separate Windows App SDK runtime install is required — the app is built
  self-contained.

## Getting started

```powershell
# restore and build
dotnet build ResourceMonitor.sln -c Release

# run the unit tests
dotnet test ResourceMonitor.sln -c Release

# launch the application
dotnet run --project src/ResourceMonitor.App -c Release
```

## Localisation

The UI follows the Windows display language. Supported languages are **English**,
**Simplified Chinese** (`zh-Hans`) and **Japanese** (`ja`).

Force a language with the `RESOURCEMONITOR_LANG` environment variable:

```powershell
$env:RESOURCEMONITOR_LANG = "zh-CN"   # or "ja-JP", "en-US"
dotnet run --project src/ResourceMonitor.App -c Release
```

## Repository layout

```
.
├─ src/
│  ├─ ResourceMonitor.App/        # WinUI 3 desktop application (UI)
│  └─ ResourceMonitor.Core/       # Resource models + Windows metric collection
├─ tests/
│  └─ ResourceMonitor.Core.Tests/ # xUnit unit tests
├─ tools/
│  └─ ResourceMonitor.Diagnostics/# Manual diagnostics console
├─ docs/
│  └─ release-notes/              # Per-release notes
├─ site/                          # GitHub Pages product page
├─ Directory.Build.props          # Shared MSBuild settings
├─ Directory.Packages.props       # Central package management
├─ global.json                    # Pinned .NET SDK
└─ ResourceMonitor.sln
```

## Technology

| Area | Choice |
| --- | --- |
| Runtime | .NET 10 (`net10.0-windows10.0.19041.0`) |
| UI | WinUI 3 (Windows App SDK 2.7) |
| Charts | LiveCharts2 (`LiveChartsCore.SkiaSharpView.WinUI`) |
| Metrics | WMI (`System.Management`) + `PerformanceCounter` + Win32 memory API |
| Localisation | `ResourceMonitor.Core.Localization` (en / zh-Hans / ja) |
| Tests | xUnit |
| Packaging | Central package management, self-contained unpackaged app |

## Roadmap

- [x] **1.0** — legacy WPF baseline (`.NET Framework 4.8`).
- [x] Move to SDK-style projects on current .NET and a standard solution layout.
- [x] Rebuild the UI with **WinUI 3** and upgrade charting to LiveCharts2.
- [x] **2.0** — GitHub automation, docs, packaging and release.
- [x] **2.1** — UI localisation (English, 简体中文, 日本語), compact layout, display-mode switch (2.1.2) and chart-surface theming.
- [x] **2.2** — per-resource details: CPU hardware/cores, memory modules, multiple disks/volumes and multiple network adapters.
- [ ] **2.3** — MSIX installer, expanded tests and user settings (language, theme, refresh interval).

## Contributing

- Process and branch/version rules: [`AGENTS.md`](AGENTS.md) and
  [`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md)
- Build/test guide: [`CONTRIBUTING.md`](CONTRIBUTING.md)
- Release and tag process: [`docs/RELEASING.md`](docs/RELEASING.md)

## License

[MIT](LICENSE) © 2022 bookspirit
