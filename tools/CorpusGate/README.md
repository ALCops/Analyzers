# CorpusGate

Runs ALCops analyzers over a pinned snapshot of Microsoft's Base Application and compares two runs. It is the
evidence behind every change that alters what a rule reports: the pull request carries the before and after counts
per diagnostic ID and a classified sample of the new and removed hits. Background and policy:
`.claude/rules/corpus-gate.md`.

## Run

```powershell
# analyzers built from main (for example in a detached worktree) and from the branch
pwsh tools/CorpusGate/Invoke-CorpusGate.ps1 -Analyzers ../Analyzers-base/src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out before.txt
pwsh tools/CorpusGate/Invoke-CorpusGate.ps1 -Analyzers src/ALCops.PlatformCop/bin/Release/net10.0/ALCops.PlatformCop.dll -Ids PC0040,PC0041 -Out after.txt
dotnet tools/CorpusGate/bin/Release/net10.0/CorpusGate.dll diff --before before.txt --after after.txt --sample 5
```

`Invoke-CorpusGate.ps1` extracts the pinned snapshot and downloads the pinned symbols into a cache outside the
repository (`-CacheRoot`; a local clone of the corpus can be passed with `-CorpusRepo` to skip the shallow fetch),
builds the tool and runs it; the cache holds one snapshot and one symbol folder per pin. Several assemblies are separated by `;` (or `,`) in `-Analyzers`; `-Ids all` reports every
diagnostic the assemblies own, which is the way to re-baseline after a change to `ALCops.Common`.

A result file has one sorted line per diagnostic, `path(line,col): ID message`, so two files diff cleanly. `diff`
prints the markdown table for the pull request body and up to `--sample` new and removed lines per changed ID.

Exit codes of `run`: 0 clean (an ID no analyzer owns is a warning and yields no lines, the empty baseline of a new rule), 1 an analyzer assembly did not load, 2 usage error, 3 an analyzer threw (the `AD` lines are in the result file).

## The pin

`corpus.json` names the corpus commit, the application folder and the exact symbol packages. Counts are comparable
only on the same pin, so it moves in a pull request of its own, never inside a rule change.
