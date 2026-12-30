# Development workflow

This document defines the standard development process for ResourceMonitor. The
short, binding version is [`AGENTS.md`](../AGENTS.md).

## Principles

1. **Main is the baseline.** Every task starts from a freshly synced `main`.
2. **One change, one branch, one version decision.** Classify the work first, then
   choose the branch name and target version.
3. **Version and docs travel with the code.** The commit that introduces a
   release-eligible change also carries the version bump, changelog and required
   docs.
4. **No broken baseline.** Build and tests must pass before merging to `main`.
5. **Releases are deliberate.** Tags are immutable, annotated and only created
   when the owner asks for a release.

## 1. Sync the baseline

```powershell
git fetch origin
git switch main
git merge --ff-only origin/main
git rev-parse main origin/main   # must be identical
```

Do not start from a stale remote-tracking ref. If `main` has local-only commits
or has diverged, stop and diagnose instead of resetting or force-switching. If
uncommitted work exists, preserve it (stash or a separate worktree).

## 2. Classify the change

| Change type | Branch pattern | Version rule |
| --- | --- | --- |
| Bug fix, regression, existing layout/copy/accessibility adjustment, behaviour improvement | `fix/<target-version>-<topic>` | patch bump (`X.Y.Z → X.Y.(Z+1)`) |
| New capability, configuration, contract, workflow, cross-tool support | `feat/<target-version>-<topic>` | minor bump (`X.Y.Z → X.(Y+1).0`) |
| Documentation, CI, chore, tests, refactor only | `docs/<topic>`, `ci/<topic>`, `chore/<topic>`, `test/<topic>`, `refactor/<topic>` | no version change |

Rules:

- `<target-version>` is the version in `Directory.Build.props` after the change,
  computed from the synced baseline (not from an old tag).
- Mixed work is split: land the fix first, sync `main`, then create the feature
  branch from the updated baseline.
- A major/breaking bump, a version skip, or keeping the current version requires
  explicit owner approval and a note in the commit/PR.
- Dependabot branches (`dependabot/*`) are exempt from the branch naming and
  version rules.

Examples:

- `fix/2.1.1-compact-ui` — patch bump to `2.1.1` in the same commit.
- `feat/2.2.0-language-settings` — minor bump to `2.2.0`, patch reset to `0`.
- `docs/dev-workflow` — no version change.

## 3. Version, changelog and design gate

- **Version source of truth:** `Directory.Build.props` `<Version>`.
- **When to bump:** in the first commit that contains a release-eligible change,
  together with the code, `CHANGELOG.md` and required docs. Do not bump in a
  preparatory, merge or docs-only commit.
- **Changelog:** every user-visible change is recorded in `CHANGELOG.md` under
  `[Unreleased]` or under the target version section. Keep the format
  [Keep a Changelog](https://keepachangelog.com/en/1.1.0/).
- **Release notes:** `docs/release-notes/v<version>.md` is required before the
  version is tagged.
- **Architecture/behaviour:** update `docs/ARCHITECTURE.md` when collection,
  threading, UI structure or extension points change.
- **README:** update when positioning, features, requirements, build steps or the
  roadmap change.
- **Design gate:** any change to product behaviour, UI flow or architecture must
  be described in the commit message/PR (problem, approach, scope, out-of-scope)
  and reflected in the docs above before merge.

## 4. Implement and verify

Checklist for every change:

```powershell
git diff --check
dotnet build ResourceMonitor.sln -c Release
dotnet test ResourceMonitor.sln -c Release
$branch = git branch --show-current
pwsh tools/validate-workflow.ps1 -BranchName $branch
```

On Windows without PowerShell 7 (`pwsh`), run the validator with
`powershell -ExecutionPolicy Bypass -File tools\validate-workflow.ps1 -BranchName $branch`.

- `dotnet build` must succeed with zero errors and no new warnings.
- `dotnet test` must pass (currently 17 tests; add tests for new pure logic).
- Run the application for UI changes and inspect the affected pages. Take
  screenshots only with sample data — see [Privacy rules](#8-privacy-and-screenshots).
- Do not report a step as done if it failed or was not run.

## 5. Commits and pull requests

- Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/):
  - `feat: ...` for new capabilities
  - `fix: ...` for corrections/layout improvements
  - `docs: ...`, `ci: ...`, `chore: ...`, `test: ...`, `refactor: ...`
- Keep each commit focused; do not mix unrelated fixes, features or refactors.
- Product changes should go through a pull request:
  - PR title matches the branch intent.
  - CI runs `build.yml` (build + test) and `validate.yml` (branch, version,
    changelog, tag rules, whitespace).
  - Fill in `.github/PULL_REQUEST_TEMPLATE.md`.
- The repository owner may merge locally after the same checks pass; contributors
  merge via PR.

### Recommended GitHub protections

For the GitHub repository, enable these protections on `main`:

- Require a pull request before merging (at least one review for external
  contributors).
- Require status checks: **Build and test** and **Validate workflow rules**.
- Require branches to be up to date before merging.
- Disallow force pushes and deletions.
- Keep squash or merge commits readable; delete head branches after merge.

## 6. Merging and cleanup

- Merge to `main` only after the verification checklist is green.
- After merging, delete the merged branch (locally and, with owner approval, on
  the remote):

```powershell
git branch --merged main
git branch -d <merged-branch>
```

- Never delete `main` or tags. Do not delete unmerged branches without explicit
  confirmation.

## 7. Tags and releases

- Tags are **annotated** (`git tag -a`) and formatted `vX.Y.Z`.
- Tags are created **only on `main`**, pointing at the commit whose
  `Directory.Build.props` `<Version>` equals the tag version.
- Tags are immutable. Never move or reuse a tag; ship a fix as a new patch
  version.
- Tag only when the owner asks for a release.
- Before tagging, make sure `CHANGELOG.md` contains a `## [X.Y.Z]` section and
  `docs/release-notes/vX.Y.Z.md` exists.

Release automation and the 1.0 legacy build are documented in
[`docs/RELEASING.md`](RELEASING.md).

## 8. Privacy and screenshots

- Documentation screenshots must not contain real environment data.
- Use sample values such as:
  - IPv4 `192.0.2.10` (RFC 5737 documentation range)
  - MAC `02:00:00:00:00:01`
  - generic adapter/CPU names (`Example Ethernet Adapter`, `Example CPU`)
  - generic process names/paths (`C:\Program Files\Example\...`)
- Never commit a screenshot containing real IP/MAC addresses, host names,
  usernames or local paths.

## 9. Exceptions

The repository owner may approve an exception (for example a version skip, a
history rewrite or a hotfix directly on `main`). Record the approval in the PR or
commit message and keep the rest of the process intact.
