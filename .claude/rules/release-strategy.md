---
paths:
  - ".github/**"
  - "GitVersion.yml"
---

# Release Strategy

ALCops Analyzers uses a three-channel release strategy with GitVersion auto-computing all version numbers. NuGet packages are published to both NuGet.org and GitHub Packages.

## Release channels

| Channel | Source            | Trigger                    | Example                                |
|---------|-------------------|----------------------------|----------------------------------------|
| Alpha   | `main` branch     | Auto on every push         | `0.7.0-alpha.1`, `0.7.0-alpha.2`, ... |
| Beta    | `release/vX.Y.Z`  | Manual (workflow_dispatch) | `0.7.0-beta.1`, `0.7.0-beta.2`, ...   |
| Stable  | Tag `vX.Y.Z`      | Auto on tag push           | `0.7.0`                                |

- **Alpha**: Every push to `main` that passes CI automatically publishes an alpha package to NuGet.org and GitHub Packages. No GitHub Release is created. A weekly cleanup job unlists old alphas from NuGet.org (keeping the last 3 per channel) to prevent clutter.
- **Beta**: Created manually by running the CI/CD workflow via `workflow_dispatch` on a release branch (e.g., `release/v0.7.0`). The person running the workflow selects the release branch in the GitHub Actions UI. The workflow auto-creates a git tag (e.g., `v0.7.0-beta.1`) so that GitVersion's `ManualDeployment` mode increments `.N` sequentially per published beta, not per commit. Packages are published to NuGet.org and GitHub Packages. No GitHub Release is created.
- **Stable**: Triggered automatically when a tag matching `v*` is pushed (e.g., `v0.7.0`). Stable releases get a GitHub Release with an auto-generated changelog and the `.nupkg` attached. Packages are also published to NuGet.org and GitHub Packages. After a stable release, the weekly cleanup job unlists all superseded pre-releases.

## Version computation (GitVersion)

GitVersion with `GitHubFlow/v1` workflow auto-computes versions based on tags, branch names, and commit count.

### Configuration (`GitVersion.yml`)

The workflow runs GitVersion 7.0.x through `gittools/actions` v5, which accepts only `>=7.0.0 <7.1.0`; the `versionSpec` and the action major move together. GitVersion 7 reads the nested layout: `workflow` stays at the root, branch and calculation settings go under `calculation`, formatting settings under `output`. Flat GitVersion 6 keys are rejected.

```yaml
workflow: GitHubFlow/v1

calculation:
  branches:
    main:
      label: alpha
      increment: Minor
      tracks-release-branches: true
    release:
      prevent-increment:
        when-current-commit-tagged: true
output: {}
```

The release branch's `mode: ManualDeployment` and `label: beta` come from the `GitHubFlow/v1` preset; `dotnet-gitversion --show-config` prints the effective values.

### How versions are computed

- **Main branch** (`ContinuousDeployment`, GitHubFlow default): Takes the latest tag, bumps the minor version, appends `-alpha.N` where N is the commit count since the last version-relevant event. Every push gets a unique version. `tracks-release-branches: true` means creating a release branch causes main to auto-bump to the next minor.
- **Release branch** (`ManualDeployment`): Extracts the version from the branch name (e.g., `release/v0.7.0` produces `0.7.0-beta.N`). The `.N` only increments when a new tag exists. The CI/CD workflow auto-creates tags on each beta publish, producing sequential numbering (beta.1, beta.2, ...) with no gaps.
- **Tagged commit**: Uses the tag value directly (e.g., tag `v0.7.0` produces version `0.7.0`).

### Version progression example

```
v0.6.1 (current latest stable)
  |
  v (merges to main, auto-published)
  0.7.0-alpha.1 -> 0.7.0-alpha.2 -> ... -> 0.7.0-alpha.N
  |
  v (create release/v0.7.0 branch)
  main auto-bumps to: 0.8.0-alpha.1, 0.8.0-alpha.2, ...
  release branch (workflow_dispatch publishes + auto-tags):
    commit 1 -> publish -> tag v0.7.0-beta.1
    commit 2, 3 (not published, no tag, no version bump)
    commit 4 -> publish -> tag v0.7.0-beta.2  (sequential, no gaps)
  |
  v (tag v0.7.0 on release branch)
  0.7.0 (stable release, auto-published)
  cleanup unlists: all 0.7.0-alpha.*, all 0.7.0-beta.*
```

### Alpha vs beta numbering

- **Alpha** (`ContinuousDeployment`): Every push to main gets a unique `.N` based on commit count. Since every push auto-publishes, there are no gaps. Gaps could appear if commits only change non-source files (path-filtered), but this is acceptable.
- **Beta** (`ManualDeployment`): The `.N` only increments when the workflow auto-creates a tag. Between tags, GitVersion produces the same version with different build metadata (stripped by NuGet). This guarantees sequential `beta.1`, `beta.2`, ... with no gaps on NuGet.

### Overriding the increment

By default, main increments the Minor version. Override per commit message:
- `+semver: patch` (bump patch instead of minor)
- `+semver: major` (bump major, e.g., for v1.0.0)
- `+semver: minor` (explicit minor, same as default)

## Branch naming conventions

| Branch pattern    | Purpose                                   |
|-------------------|-------------------------------------------|
| `main`            | Development trunk, produces alpha releases |
| `release/vX.Y.Z`  | Release stabilization, produces betas     |
| `fix/<desc>`      | Bug fix branches (PR to main)             |
| `feat/<desc>`     | Feature branches (PR to main)             |
| `docs/<desc>`     | Documentation branches (PR to main)       |

## How to create a release

Step-by-step procedure (branch, beta dispatch, stable tag, local tag cleanup, merge-back, tag hygiene): `.claude/skills/release/references/procedure.md`, driven by the `/release` skill which confirms every outward-facing step separately.

## Cleanup job

A weekly scheduled workflow (`scheduled-cleanup.yml`) runs every Sunday at 06:00 UTC. It can also be triggered manually.

What it does:

1. **Superseded pre-releases**: Unlists from NuGet.org and deletes from GitHub Packages all pre-release versions whose base version is at or below the latest stable (e.g., all `0.7.0-alpha.*` and `0.7.0-beta.*` after `0.7.0` is released)
2. **Old current pre-releases**: For pre-releases above the latest stable, keeps the last 3 per channel (alpha and beta independently) and unlists/deletes the rest. This prevents alphas (which have higher base versions) from pushing out betas.

### NuGet.org vs GitHub Packages cleanup

- **NuGet.org**: Unlists packages. Unlisted packages are hidden from search but remain downloadable by exact version pin. This is safe for users who have pinned a specific version.
- **GitHub Packages**: Permanently deletes old versions. Accepted trade-off for pre-releases.

## NuGet.org authentication (Trusted Publishing)

No long-lived NuGet.org API key is stored. Both workflows call `NuGet/login`, which exchanges the job's GitHub OIDC token (`id-token: write`) for a temporary API key valid for one hour, so the login step sits right before the step that uses it. The only secret is `NUGET_USER`: the nuget.org profile name (not the email) of a member of the `ALCops` organization, which owns the package and the policies.

- A nuget.org Trusted Publishing policy matches one workflow **file**, so `build-and-release.yml` (push scope) and `scheduled-cleanup.yml` (unlist scope) each need their own policy. A missing or inactive policy fails the release job at login, but only skips the NuGet.org part of the cleanup (`continue-on-error`), so GitHub Packages cleanup still runs.
- The release job declares job-level `permissions`, which replace the workflow-level set rather than adding to it; keep `contents`, `packages` and `pull-requests` restated there.
- A policy stays tied to the member who created it: if that account leaves the `ALCops` organization, the policy goes inactive until someone else re-creates it.

## SemVer ordering

The `.N` suffix pattern (`alpha.1`, `alpha.2`, `beta.1`) was chosen over a patch-increment scheme (`v1.0.0-alpha`, `v1.0.1-alpha`, `v1.0.2-alpha`) for SemVer correctness.

With patch-increment pre-releases, `1.0.1-beta > 1.0.0` (stable), meaning a beta would sort higher than the stable release it precedes. The `.N` suffix keeps all pre-releases below their target stable version: `1.0.0-beta.99 < 1.0.0`.

## Prerelease tag push protection

Workflow triggers and jobs are defined in `.github/workflows/`. The non-obvious behaviour: `build-and-release.yml` has two layers of protection against accidental prerelease tag pushes (e.g., from `git push --tags` re-pushing deleted beta tags):

1. **Trigger filter**: `on.push.tags` uses `"!v*-*"` to exclude any tag with a hyphen (all SemVer prerelease tags). The workflow doesn't start at all.
2. **Job condition**: The release job's `if` adds `!contains(github.ref, '-')` to the tag branch, as defense-in-depth.

Beta tags are created inside the workflow using `GITHUB_TOKEN`, which doesn't trigger new runs, so the beta flow is unaffected.

## Test report gate

Every release channel is gated on the unified dorny test report. `build-test.yml` merges the per-AL-version `.trx` artifacts into one `test-results` artifact; for push/scheduled/dispatch runs (`publish-report: true`) a `report` job publishes it to the run's job summary (`use-actions-summary: 'true'`, so these callers need no `checks: write`), and because the release job `needs` the workflow call, a failed test on any AL version blocks alpha, beta, and stable alike — before anything is published. Each test project is built in its own step that fails the job on compile errors; only the `dotnet test --no-build` steps stay `continue-on-error` so all cops × all AL versions always run and report together, and dorny's `fail-on-error` is the failure signal for test failures (it applies in summary mode too). The inline report deliberately avoids the Checks API: a new check run attaches to the commit's first check suite, so a `release/*` dispatch on the same commit as an already-reported `main` push gets 404 when dorny updates it, and the release is skipped. Pull requests get the report as a "Test results" check run via the `workflow_run` Test Report workflow (`test-report.yml`, 'Pull Request' only) — the fork-safe path, since fork PR tokens lack `checks: write`. That workflow uses dorny's `artifact:` input instead of checking out the PR head (`actions/checkout` refuses fork-PR SHAs in a `workflow_run` context). dorny attaches that check to the PR's *current* head SHA, not the tested commit, so a run that finishes after a newer push would post its results on the new head: `pull-request.yml` therefore cancels superseded runs (`concurrency` per PR number), and the report job skips a run whose `head_sha` no longer matches the PR head (needed when the newer push is path-filtered and starts no run). Artifacts are stored per run attempt, so re-running one test leg would otherwise leave two `test-results-<version>` artifacts and two `test-results` artifacts: the merge job would pick up the stale attempt-1 result and dorny would list every trx twice. Both uploads therefore set `overwrite: true`, which deletes the same-named artifact before uploading.

## What external contributors should expect

- PRs are validated by `pull-request.yml` (build + test)
- PRs do not produce any release or package
- Once merged to main, the change appears in the next alpha automatically
- The maintainers decide when to cut a release branch and tag a stable version
- Pre-release versions may be unlisted from NuGet.org after a stable release, but remain downloadable by exact version
