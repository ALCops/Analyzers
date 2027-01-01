# BcAppsScan

Runs ALCops analyzers over the W1 Base Application of [microsoft/BCApps](https://github.com/microsoft/BCApps) at
the latest shipped release and compares two runs. It is the evidence behind every change that alters what a rule
reports: the pull request carries the before and after counts per diagnostic ID and a classified sample of the new
and removed hits. Background and policy: `.claude/rules/bcapps-scan.md`.

## Run

```powershell
# analyzers built from main (for example in a detached worktree) and from the branch
pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers ../Analyzers-base/src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out before.txt
pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
dotnet tools/BcAppsScan/bin/Release/net10.0/BcAppsScan.dll diff --before before.txt --after after.txt --sample 5
```

`Invoke-BcAppsScan.ps1` resolves the release, checks its folder out and downloads its symbols into a cache outside
the repository (`-CacheRoot`), builds the tool and runs it; the cache holds one checkout and one symbol folder per
release. The checkout is a sparse, blobless, depth-one fetch of the one commit, so no clone of BCApps is needed; a
local clone that holds the commit can be passed with `-LocalRepo` instead. Several assemblies are separated by `;`
(or `,`) in `-Analyzers`; `-Ids all` reports every diagnostic the assemblies own, which is the way to re-baseline
after a change to `ALCops.Common`.

A result file starts with the release label and has one sorted line per diagnostic, `path(line,col): ID message`,
so two files diff cleanly. `diff` prints the release, the markdown table for the pull request body and up to
`--sample` new and removed lines per changed ID; two results of different releases are refused unless
`--ignore-pin` says the comparison is across releases on purpose.

Exit codes of `run`: 0 clean (an ID no analyzer owns is a warning and yields no lines, the empty baseline of a new rule), 1 an analyzer assembly did not load, 2 usage error, 3 an analyzer threw (the `AD` lines are in the result file).

## The release

Nothing in the repository names a version. `source.json` names the repository, the W1 folder, the release-branch
pattern and the symbol packages; `Resolve-BcAppsRelease.ps1` turns that into a release: the highest major.minor
that has a System Application package on Microsoft's public symbol feed and a `releases/<major>.<minor>` branch in
BCApps, the newest commit on that branch whose message names a BCArtifact version (the shipped build the tree
matches at that point), and the minor's symbol packages.

The wrapper resolves once per cache and keeps the result in `current.json` until `-Refresh` or until it is older
than `-MaxAgeDays` (seven), so the before and after runs of one change read the same release. Refresh between
changes, never between the two runs of one change. `-Release 29.1` or `-Commit <sha>` scan another release for a
one-off without touching the cache's current one; pass the same value to both runs of that comparison.
