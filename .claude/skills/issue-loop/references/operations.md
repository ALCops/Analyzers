# Operations: facts every tick must know

Repository-specific facts about CI, worktrees, tests and tooling that the loop learned the hard way. The recipes in `gh-recipes.md` give the commands; this file gives the reasons and the traps. A new trap goes here in the same pull request that hit it (Lessons section).

## CI and checks

- The pull-request workflow runs only when the diff touches `src/**`, project files, workflows or actions; a documentation-only pull request gets no checks and counts as green with "no checks reported".
- Test steps are `continue-on-error`: a test job is green even when tests fail. The real signal is the check named `Test results`, produced by the test-report workflow after the pull-request workflow completes. It does not exist yet when `gh pr checks` says every check passed; wait for it by name.
- A Test leg whose build step fails with dozens of CS0234 errors right after `Unable to download artifact(s) ... ECONNRESET` is the artifact service flaking, not the code: `gh run rerun <run-id> --failed` once the run has finished (it refuses while the run is in progress).
- A rerun of one leg keeps the `Test results` check red: the report merges the artifacts of every attempt. Only a new push produces a clean report.
- A `github.com/<owner>/<repo>/runs/<id>` link in an issue is a check-run job id, not a workflow run id: resolve it with `gh api repos/<owner>/<repo>/actions/jobs/<id> --jq '{run_id, workflow_name}'`.
- Every push to `main` queues a full build matrix. Several merges within minutes leave the next pull request runs with "no checks reported" for an hour; cancel the superseded queued `main` runs, or space the merges.
- A pull request opened as a draft and marked ready later starts no CI run; open it ready, or close and reopen it.

## Fixtures and SDK versions

- Local test runs use the newest SDK only; CI runs every SDK of the matrix, and the floor is 12.0. A fixture that puts a tableextension, pageextension or other extension object in the same module as its target fails with AL0334 on 12.x: gate it with `SkipTestIfVersionIsTooLow(..., "13.0", ...)`. A fixture with `this` needs 14.0. A fixture with an analysis view needs 17.10.
- A fixture procedure named `Run` in a codeunit collides with the built-in (AL0440); pick another name.
- The test harness has no system tables: an `Integer` data item or record in a fixture fails AL0185; use a processing-only report with an empty trigger instead.
- Microsoft's 14.0 to 15.x compilers throw in the syntax differ on a change that starts at a line break; RoslynTestKit skips the replay there, and a CodeFix that inserts a statement after a line break must be checked on a 16.0 leg too.
- `NoDiagnostic` fixtures need `[|...|]` markers as well, otherwise the test passes for the wrong reason; every `[TestCase("X")]` needs an `X.al`.

## Worktrees and builds

- Every worktree needs the Dev Tools junction (recipe R12), removed before the worktree. `git worktree remove` follows the junction and empties the main checkout's Dev Tools folder; the setup script under `.vscode/` restores it.
- The same branch cannot be checked out in two worktrees; the main checkout stays on `main`.
- Analyzers evaluate one compilation at a time: `#if NETSTANDARD2_1` code surfaces only in the three-framework Release build (`-p:ContinuousIntegrationBuild=true --no-incremental`), so that build is part of every implementer's checks.
- `dotnet format` reports a code-analysis site only when the diagnostic's severity is set in `.editorconfig` under `[*.cs]`; the format gate is `dotnet format ALCops.sln --verify-no-changes`.
- `Validate-Rules.ps1` needs a git repository as its working directory; from the Bash tool run it as `pwsh -NoProfile -WorkingDirectory <worktree> -File .claude/scripts/Validate-Rules.ps1`.

## gh, git and the shell

- `gh pr edit` fails on this organization's repositories; PATCH the body through the REST API (recipe R7). `gh pr merge` through the Bash tool hangs on a prompt; merge through PowerShell (recipe R8).
- Under Git Bash an argument such as `/code-review high` is path-converted; prefix the call with `MSYS_NO_PATHCONV=1`.
- The `code-review` skill reviews the branch of the shell's working directory and diffs against the local `main`: run it from the worktree after fast-forwarding the local `main`, or it reports already-merged commits as unrelated.
- A headless `claude -p` run that hits the usage limit writes only the limit message and exits 0: read the tail of its output before treating a review or an implementation as done.
- Stage `.claude/` files by explicit path; never `git add -A` in a worktree that holds scratch files.

## Agents

- An implementer or reviewer that hits the usage limit reports the limit message instead of its headings: treat it as a pause, not as a result.
- Headless agents invent URLs and rule ids: every rule id in a pull request body is checked against `src/*/DiagnosticIds.cs`, every external link on a docs page is verified before the push.
- A reviewer sees only the commits present when it starts: launch it after the last commit of the round.
