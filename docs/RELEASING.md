# Releasing

ResourceMonitor has two release lines with different build toolchains, so they
use different automation.

## Version and tag rules

- The version source of truth is `Directory.Build.props` (`<Version>`).
- The version bump belongs to the first commit that contains the release-eligible
  change, together with `CHANGELOG.md` and the required docs — never in a
  preparatory, merge or docs-only commit.
- Tags are annotated `vX.Y.Z`, created **only on `main`**, and point at the commit
  whose `<Version>` equals the tag. Never move or reuse a tag; ship fixes as a new
  patch version.
- A tag is only valid when `CHANGELOG.md` contains a `## [X.Y.Z]` section and
  `docs/release-notes/vX.Y.Z.md` exists. The release workflow runs
  `tools/validate-workflow.ps1 -TagName <tag>` before publishing.
- Do not tag or publish unless the repository owner asks for it. See
  [`DEVELOPMENT_WORKFLOW.md`](DEVELOPMENT_WORKFLOW.md) for the full process.

## 2.x (WinUI 3, current)

Releases are created from annotated tags on the matching version commit:

```powershell
git tag -a v2.0.1 -m "ResourceMonitor 2.0.1"
git push origin v2.0.1
```

Pushing a `v*.*.*` tag triggers [`.github/workflows/release.yml`](../.github/workflows/release.yml),
which:

1. publishes `src/ResourceMonitor.App` as a self-contained `win-x64` build,
2. zips it as `ResourceMonitor-<tag>-win-x64.zip`,
3. creates (or updates) the GitHub Release using
   `docs/release-notes/<tag>.md` as the body and attaches the zip.

Make sure a matching `docs/release-notes/<tag>.md` file exists before tagging.

## 1.0 (legacy .NET Framework 4.8)

The `v1.0.0` tag predates CI, so its commit has no workflow. It is also not
buildable as-is: the projects reference a non-existent `Tool\Tool.csproj`.

To publish binaries for the existing `v1.0.0` release, run the dedicated
workflow manually:

1. Open **Actions → release 1.0 (legacy) → Run workflow**.
2. The job checks out `v1.0.0`, patches the `Tool` → `Utility` project reference,
   restores `packages.config` with NuGet, builds with MSBuild (Release, x64) and
   attaches `ResourceMonitor-1.0.0-win-x64.zip` to the `v1.0.0` release.

The workflow is [`.github/workflows/release-1.0.yml`](../.github/workflows/release-1.0.yml).
It requires the .NET Framework 4.8 targeting pack, which is available on the
`windows-latest` runner.

### Building the 1.0 binaries locally

Prerequisites: Visual Studio 2022 (or Build Tools) with the **.NET Framework 4.8
targeting pack**, and `nuget.exe` on `PATH`.

```powershell
# Build from the tag without touching the current working tree
git worktree add ..\resource-monitor-v1 v1.0.0
Push-Location ..\resource-monitor-v1

# Minimal fixes required to compile the 1.0 tree
$p = "Monitor\ResourceMonitor.csproj"
(Get-Content $p -Raw) `
  -replace '\.\.\\Tool\\Tool\.csproj', '..\Utility\ResourceUtility.csproj' `
  -replace '(?s)\s*<Reference Include="System\.Windows\.Interactivity[^>]*>.*?</Reference>', '' |
  Set-Content $p -Encoding utf8

nuget restore Monitor\ResourceMonitor.csproj -PackagesDirectory packages
msbuild Monitor\ResourceMonitor.csproj /p:Configuration=Release /p:Platform="Any CPU"

Compress-Archive -Path Monitor\bin\Release\* `
  -DestinationPath ResourceMonitor-1.0.0-win-x64.zip

Pop-Location
git worktree remove ..\resource-monitor-v1 --force
```

You can then attach the zip manually to the `v1.0.0` release on GitHub.

## Release notes

Release notes live in [`docs/release-notes`](release-notes) and are also
summarised in [`CHANGELOG.md`](../CHANGELOG.md).
