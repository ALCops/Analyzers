---
paths:
  - "tools/BcAppsScan/**"
---

# BCApps scan

## Purpose

Fixtures prove that a rule does what its design says on a handful of shapes; the BCApps scan shows what the same
rule does on real code. Every pull request that alters what a rule reports runs the rule over the W1 Base
Application of microsoft/BCApps, at the latest shipped release, with the analyzer built from `main` and with the analyzer built from the branch,
and its body carries the counts per diagnostic ID plus a sample of the new and the removed hits, each classified as
a true or a false positive. An unexplained change in those numbers is a defect or a scope change, never noise: a
new hit that is a false positive, a removed hit that was a true positive, or a shift the issue did not predict
stops the change until it is understood.

## Why microsoft/BCApps

BCApps is Microsoft's own repository of the application, under the MIT license, and holds the complete W1 Base
Application with its manifest under `src/Layers/W1/BaseApp` from release 29 on; the country versions are layers
stacked on it and need a compose step, the W1 folder stands on its own. The same branch holds the W1 test apps, the
System Application, Business Foundation and the first-party apps, so a later corpus for another cop comes from the
same release. The community mirror of the shipped artifacts carries no license and is rebased when a late hotfix
arrives, so that a pinned commit can disappear; measured on the Base Application it gave the same analyzer results
as BCApps, with every difference coming from the hotfix commits between the two trees.

## Why an in-process harness

`alc` runs analyzers over the Base Application but reports their diagnostics only once the compilation has no
binding errors, and the Base Application binds against hundreds of types from service-tier assemblies that the
public symbol packages do not carry. Without those assemblies the command-line compiler analyses and then reports
nothing; with them it needs the platform artifact of the release next to the symbols. The tool therefore builds the
compilation itself through the SDK workspace API, the way RoslynTestKit does for fixtures, runs the analyzers on it
and ignores the binding errors. The error count in the run summary is large by nature and is not a signal; a change
of that count between two runs on the same release is, because it means the symbols or the source differ.

The `app.json` of the checked-out folder supplies the manifest options and the dependencies, which the workspace
resolves from the symbol folder. The application and platform references are implicit in a manifest and are added
explicitly, otherwise nothing from the System Application binds. The manifest path is handed to the workspace as
the project's file path, which attaches a file system rooted at the folder; without it, rules that read the
manifest, translations or permission files see an empty folder.

## Why the latest shipped release, resolved once per cache

Nothing in the repository names a version. `source.json` names the repository, the W1 folder, the release-branch
pattern and the symbol packages; `Resolve-BcAppsRelease.ps1` turns that into a release: the highest major.minor
that has a System Application package on the public symbol feed and a `releases/<major>.<minor>` branch in BCApps,
the newest commit on that branch whose message names a BCArtifact version (the shipped build the tree matches at
that point), and the minor's symbol packages. The feed decides what "shipped" means, because the packages appear
when a minor ships, while a release branch exists weeks before its first build. The numbers therefore follow
Microsoft's releases on their own; a pin kept in the repository would have to be moved by hand every month and
would age in between.

Counts are comparable only on one source with one set of symbols, which needs no pin: the wrapper resolves once
per cache and keeps the result in `current.json` until `-Refresh` or until it is a week old, so the before and
after runs of one change read the same release as long as nobody refreshes between them; every result file starts
with the release label, and `diff` refuses two labels unless `--ignore-pin` says the comparison is across releases
on purpose. Numbers in older pull requests belong to older releases and are not comparable with newer ones, which
is fine: they are evidence within a change, never a series. `-Release` and `-Commit` scan another release for a
one-off, such as a rule that only matters on an older minor, without touching the cache's current release.

The checkout and the symbols live in a cache outside the repository. Business Central source is never committed
and never copied into fixtures.

## Reading a run

- One line per diagnostic, sorted, with forward slashes: two result files diff cleanly on any operating system, and
  the `diff` command turns them into the table and the samples the pull request body needs.
- Every requested ID is forced on through the compilation options, so rules that are hidden or disabled by default
  produce counts like any other rule.
- `AD0001` means an analyzer threw on the source. The run still writes its lines and exits non-zero. Treat it as a
  defect of the change, never as noise: the same exception would surface in the editor and in CI builds of users.
- Analyzers that reference `Microsoft.Dynamics.Nav.Analyzers.Common` resolve it from the Dev Tools folder at run
  time; the tool probes that folder and the analyzer's own folder by simple name, so the cop assemblies load without
  copying the SDK next to them.
- The `before` run uses assemblies built from `main` (a detached worktree is the cheapest source); never mix
  assemblies of two builds in one process. A change to `ALCops.Common` is gated with `all` IDs for every cop that
  calls the changed helper, because such a change moves rules that the branch did not touch on purpose.
