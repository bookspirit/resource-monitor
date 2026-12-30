# Contributing to ResourceMonitor

Thanks for your interest in improving ResourceMonitor! This document explains how
to build the project, run the tests and submit changes.

## Prerequisites

- Windows 10 1809 or later (x64).
- [.NET 10 SDK](https://dotnet.microsoft.com/download) — the exact SDK is pinned in
  [`global.json`](global.json).
- Visual Studio 2022 (optional, for WinUI XAML designer support).

## Build, test and run

```powershell
dotnet restore ResourceMonitor.sln
dotnet build ResourceMonitor.sln -c Release
dotnet test ResourceMonitor.sln -c Release
dotnet run --project src/ResourceMonitor.App -c Release
```

The WinUI project targets `net10.0-windows10.0.19041.0` and publishes as
`win-x64`. It is configured as an unpackaged, self-contained Windows App SDK app,
so no separate runtime installation is required.

## Project layout

| Path | Purpose |
| --- | --- |
| `src/ResourceMonitor.App` | WinUI 3 application (views, controls, services) |
| `src/ResourceMonitor.Core` | Models and Windows metric collection |
| `tests/ResourceMonitor.Core.Tests` | xUnit unit tests |
| `tools/ResourceMonitor.Diagnostics` | Manual diagnostics console |
| `docs` | Architecture and release notes |

## Development workflow

ResourceMonitor follows a branch/version/release discipline. The binding rules are
in [`AGENTS.md`](AGENTS.md) and the full guide is
[`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md).

In short:

```powershell
git fetch origin
git switch main
git merge --ff-only origin/main
git switch -c <branch> origin/main
```

| Change | Branch | Version |
| --- | --- | --- |
| Bug fix, existing layout/copy/accessibility adjustment | `fix/<target-version>-<topic>` | patch bump |
| New capability / config / contract | `feat/<target-version>-<topic>` | minor bump |
| Docs, CI, chore, tests, refactor | `docs|ci|chore|test|refactor/<topic>` | no bump |

- The version lives in `Directory.Build.props`; bump it in the same commit as the
  change, together with `CHANGELOG.md` and required docs.
- Verify with `git diff --check`, `dotnet build -c Release`,
  `dotnet test -c Release` and `tools/validate-workflow.ps1 -BranchName <branch>`
  (`pwsh tools/validate-workflow.ps1 ...`, or with Windows PowerShell:
  `powershell -ExecutionPolicy Bypass -File tools\validate-workflow.ps1 ...`).
- Tags are annotated `vX.Y.Z` on `main`, matching the version file; see
  [`docs/RELEASING.md`](docs/RELEASING.md).

## Coding guidelines

- Keep changes focused; avoid unrelated refactoring in the same pull request.
- Follow the existing style and the rules in [`.editorconfig`](.editorconfig).
- Put resource collection logic in `ResourceMonitor.Core`; keep UI code in the app.
- Never block the UI thread with WMI or performance-counter calls — use
  `MonitorService` for background refresh.
- Add unit tests for pure logic (formatting, calculations, parsing).

## Commit messages

Use clear, imperative commit messages, optionally following
[Conventional Commits](https://www.conventionalcommits.org/):

```
feat(ui): add per-process sorting
fix(core): resolve network counter instance names
docs: update build instructions
```

## Pull requests

1. Fork the repository and create a branch following the naming rules above.
2. Make your change, bump the version (fix/feat) and verify the checklist in
   [`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md).
3. Update `README.md` / `CHANGELOG.md` / `docs/ARCHITECTURE.md` as required.
4. Open a pull request and describe the change, linking related issues. CI runs
   `build.yml` and `validate.yml`; both must pass.

Please make sure new dependencies are added to `Directory.Packages.props` (central
package management) rather than pinned inside a single project.

## Reporting bugs and security issues

- For bugs and feature requests, use the GitHub issue templates.
- For security vulnerabilities, **do not open a public issue** — follow
  [`SECURITY.md`](SECURITY.md).
