---
paths:
  - "tools/CorpusGate/**"
---

# Corpus gate

## Purpose

Fixtures prove that a rule does what its design says on a handful of shapes; the corpus gate shows what the same
rule does on real code. Every pull request that alters what a rule reports runs the rule over the pinned snapshot of
Microsoft's Base Application with the analyzer built from `main` and with the analyzer built from the branch, and its
body carries the counts per diagnostic ID plus a sample of the new and the removed hits, each classified as a true or
a false positive. An unexplained change in those numbers is a defect or a scope change, never noise: a new hit that is
a false positive, a removed hit that was a true positive, or a shift the issue did not predict stops the change until
it is understood.

## Why an in-process harness

`alc` cannot compile the Base Application outside Microsoft's own build: its `dotnet` package declares hundreds of
types from service-tier assemblies that the public symbol packages do not carry, the binding errors stop the
compiler before analysis, and no analyzer diagnostic is produced. The tool therefore builds the compilation itself
through the SDK workspace API, the way RoslynTestKit does for fixtures, runs the analyzers on it and ignores the
compiler errors. The error count in the run summary is large by nature and is not a signal; a change of that count
between two runs on the same snapshot is, because it means the symbols or the snapshot differ.

The `app.json` of the snapshot folder supplies the manifest options and the dependencies, which the workspace
resolves from the symbol folder. The application and platform references are implicit in a manifest and are added
explicitly, otherwise nothing from the System Application binds.

## Why a pinned snapshot and pinned symbols

The corpus repository's default branch tracks vNext, for which no public symbols exist, and every servicing branch
moves with each cumulative update. Counts are comparable only on one snapshot with one set of symbols, so
`corpus.json` pins the corpus commit, the application folder and the exact symbol package versions from Microsoft's
public symbol feed. Bumping the pin moves every rule's numbers at once: bump in a pull request of its own, never
inside a rule change, and pick a commit of the same minor release as the symbol packages: the feed publishes one
symbol package per minor, so the Base Application source and the System Application symbols then belong together.

The snapshot and the symbols are extracted into a cache outside the repository. Business Central source is never
committed and never copied into fixtures.

## Reading a run

- One line per diagnostic, sorted, with forward slashes: two result files diff cleanly on any operating system, and
  the `diff` command turns them into the table and the samples the pull request body needs.
- Every requested ID is forced on through the compilation options, so rules that are hidden or disabled by default
  produce counts like any other rule.
- `AD0001` means an analyzer threw on the corpus. The run still writes its lines and exits non-zero. Treat it as a
  defect of the change, never as noise: the same exception would surface in the editor and in CI builds of users.
- Analyzers that reference `Microsoft.Dynamics.Nav.Analyzers.Common` resolve it from the Dev Tools folder at run
  time; the tool probes that folder and the analyzer's own folder by simple name, so the cop assemblies load without
  copying the SDK next to them.
- The `before` run uses assemblies built from `main` (a detached worktree is the cheapest source); never mix
  assemblies of two builds in one process. A change to `ALCops.Common` is gated with `all` IDs for every cop that
  calls the changed helper, because such a change moves rules that the branch did not touch on purpose.
