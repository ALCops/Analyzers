# BcAppsScan

Runs ALCops analyzers over the W1 Base Application of [microsoft/BCApps](https://github.com/microsoft/BCApps) at a
pinned commit and compares two runs. It is the evidence behind every change that alters what a rule reports: the pull
request carries the before and after counts per diagnostic ID and a classified sample of the new and removed hits.
Background and policy: `.claude/rules/bcapps-scan.md`.

## Run

```powershell
# analyzers built from main (for example in a detached worktree) and from the branch
pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers ../Analyzers-base/src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out before.txt
pwsh tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
dotnet tools/BcAppsScan/bin/Release/net10.0/BcAppsScan.dll diff --before before.txt --after after.txt --sample 5
```

`Invoke-BcAppsScan.ps1` checks the pinned folder out and downloads the pinned symbols into a cache outside the
repository (`-CacheRoot`), builds the tool and runs it; the cache holds one checkout and one symbol folder per pin.
The checkout is a sparse, blobless, depth-one fetch of the one commit, so no clone of BCApps is needed; a local
clone that holds the commit can be passed with `-LocalRepo` instead. Several assemblies are separated by `;` (or
`,`) in `-Analyzers`; `-Ids all` reports every diagnostic the assemblies own, which is the way to re-baseline after a
change to `ALCops.Common`.

A result file has one sorted line per diagnostic, `path(line,col): ID message`, so two files diff cleanly. `diff`
prints the markdown table for the pull request body and up to `--sample` new and removed lines per changed ID.

Exit codes of `run`: 0 clean (an ID no analyzer owns is a warning and yields no lines, the empty baseline of a new rule), 1 an analyzer assembly did not load, 2 usage error, 3 an analyzer threw (the `AD` lines are in the result file).

## The pin

`pin.json` names the BCApps commit, the folder of the W1 Base Application in it and the exact symbol packages.
Counts are comparable only on the same pin, so it moves in a pull request of its own, never inside a rule change.
Pick the commit that updates the BCArtifact version on the `releases/<minor>` branch of the minor the symbol packages
belong to: its message names the shipped build the branch matches at that point, and the manifest on the branch asks
for the dependency versions of that minor, which the symbol packages satisfy.
