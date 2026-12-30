# Pull request

## Summary

<!-- Describe what this PR changes and why. -->

## Related issues

<!-- e.g. Closes #123 -->

## Workflow classification

- [ ] `fix/<target-version>-<topic>` — patch bump (bug fix / layout / copy / a11y)
- [ ] `feat/<target-version>-<topic>` — minor bump (new capability)
- [ ] `docs|ci|chore|test|refactor/<topic>` — no version change

## Checklist

- [ ] Branch is based on a freshly synced `main`
- [ ] `Directory.Build.props` `<Version>` matches the target version in the branch name (fix/feat only)
- [ ] `CHANGELOG.md` updated for user-visible changes
- [ ] Required docs updated (`README.md`, `docs/ARCHITECTURE.md`, release notes)
- [ ] `git diff --check` is clean
- [ ] The solution builds with `dotnet build ResourceMonitor.sln -c Release`
- [ ] Tests pass with `dotnet test ResourceMonitor.sln -c Release`
- [ ] `pwsh tools/validate-workflow.ps1 -BranchName <branch>` passes
- [ ] Screenshots use sample data only (no real IP/MAC/host/user paths)
- [ ] The change is focused and does not include unrelated refactoring

## Screenshots (UI changes)

<!-- Before / after screenshots are appreciated for UI changes. -->
