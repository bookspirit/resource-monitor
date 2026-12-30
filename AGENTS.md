# AGENTS.md — development constraints

These rules are binding for automated agents and contributors. The full process,
examples and rationale are in [`docs/DEVELOPMENT_WORKFLOW.md`](docs/DEVELOPMENT_WORKFLOW.md).

## 1. Sync the baseline first

- Main branch: `main`. Remote: `origin`.
- Before starting any change:

```powershell
git fetch origin
git switch main
git merge --ff-only origin/main
git rev-parse main origin/main   # the two IDs must match
```

- Create the working branch from the synced `origin/main`.
- Never start from a stale remote-tracking ref.
- Never force-push `main`, rewrite history, move/delete tags, or discard unrelated
  work without explicit owner approval.

## 2. Classify the change

| Change | Branch | Version |
| --- | --- | --- |
| Bug fix, regression, existing layout/copy/accessibility adjustment, behaviour improvement | `fix/<target-version>-<topic>` | patch bump (e.g. `2.1.0 → 2.1.1`) |
| New capability, configuration, contract, workflow or cross-tool support | `feat/<target-version>-<topic>` | minor bump, patch reset (e.g. `2.1.0 → 2.2.0`) |
| Docs, CI, chore, tests, refactor only (no product behaviour) | `docs/<topic>`, `ci/<topic>`, `chore/<topic>`, `test/<topic>`, `refactor/<topic>` | no bump |

- Mixed work: land the fix on a `fix/*` branch and merge it, sync `main`, then
  start the `feat/*` branch from the updated baseline.
- A major/breaking bump, a version skip, or keeping the current version requires
  explicit owner approval and a note in the commit/PR.
- Keep changes focused. Record unrelated ideas for a later branch instead of
  mixing them in.

## 3. Version and documentation gate

- The version source of truth is `Directory.Build.props` (`<Version>`).
- The first commit that contains a release-eligible change also contains the
  version bump, docs and changelog update. Never bump the version in a
  preparatory, merge or docs-only commit.
- Every user-visible change updates `CHANGELOG.md`.
- Architecture/behaviour changes update `docs/ARCHITECTURE.md`.
- Positioning, features, build steps or roadmap changes update `README.md`.
- `docs/release-notes/v<version>.md` must exist before that version is tagged.

## 4. Verify before committing

- `git diff --check` is clean.
- `dotnet build ResourceMonitor.sln -c Release` succeeds with zero errors and no
  new warnings.
- `dotnet test ResourceMonitor.sln -c Release` passes.
- `pwsh tools/validate-workflow.ps1 -BranchName <branch>` passes (on Windows
  without PowerShell 7: `powershell -ExecutionPolicy Bypass -File tools\validate-workflow.ps1 -BranchName <branch>`).
- UI changes are run and inspected. Screenshots committed to docs must use sample
  data (`192.0.2.10`, `02:00:00:00:00:01`, generic process names) — never real
  IP/MAC/host/user paths.

## 5. Commits, PRs and merges

- Use [Conventional Commits](https://www.conventionalcommits.org/):
  `feat:`, `fix:`, `docs:`, `ci:`, `chore:`, `test:`, `refactor:`.
- Open a PR for product changes; CI (`build.yml`, `validate.yml`) must be green.
- Merge to `main` only after the checks above pass.
- Delete the merged branch afterwards; never delete `main` or tags.

## 6. Tags and releases

- Tags are annotated `vX.Y.Z`, created only on `main`, and point at the commit
  whose `Directory.Build.props` `<Version>` equals the tag version.
- Tags are immutable. Fixes get a new patch version and a new tag.
- 2.x: pushing the tag triggers `.github/workflows/release.yml`, which builds the
  self-contained `win-x64` zip and publishes the GitHub Release using
  `docs/release-notes/vX.Y.Z.md`.
- 1.0 legacy: `.github/workflows/release-1.0.yml` (manual dispatch or
  `legacy-1.0*` tag).
- Do not tag or publish a release unless the owner asks for it.
