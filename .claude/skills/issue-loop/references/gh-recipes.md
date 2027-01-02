# gh and git recipes for the issue loop

Every id and name comes from `config.json` (`$P` = `project.id`, `$ST` = `project.fields.status.id`, `$SZ` = `project.fields.size.id`, `$OR` = `project.fields.order.id`, `$R` = `issues.repository`). The `gh` token needs the scopes `repo`, `workflow`, `project` and `read:org`. Run `gh` through the Bash tool except where a recipe says PowerShell. `jq` is not installed in the Bash tool's shell: filter with `--jq`. `grep -c` exits 1 on zero matches and breaks an `&&` chain.

## R0. The current run issue

```sh
gh issue list -R $R --label loop-run --state open --limit 5 --json number,title,body,createdAt \
  --jq '[.[] | select(.body | test("(^|\n)Ended:") | not)] | sort_by(.createdAt) | reverse | .[0] // empty | {number, title, started: (.body | capture("Started: (?<t>[^\r\n]+)").t), hours: (.body | (capture("(^|\n)Cap: *(?<h>[0-9]+([.][0-9]+)?) *h") | .h | tonumber) // null)}'
```

No output means no current run. `hours` is the time window of the run (null: no hours in the `Cap:` line, use `caps.runHours`); a body edited on the web carries `\r`, which the captures exclude. An open run issue that does have an `Ended:` line and no *Run ended* comment was interrupted in its end step (SKILL.md step 1 completes its tail with R4); one whose comment says "Nothing waits for the maintainer" had its close fail (close it, nothing else); one whose comment says lines wait is the maintainer's and is left alone:

```sh
gh issue list -R $R --label loop-run --state open --limit 5 --json number,title,body --jq '.[] | select(.body | test("(^|\n)Ended:")) | {number, title}'
gh api --paginate repos/$R/issues/<n>/comments --jq '.[] | select((.body | startswith("Ended ")) and (.author_association == "OWNER" or .author_association == "MEMBER" or .user.login == "<a login of config.trustedAuthors.logins>")) | .body | split("\n")[0]'   # trusted authors only (config.trustedAuthors: the associations or the listed logins); no output: the tail is missing; else the comment's first line
```

Paused and waiting items of earlier runs (SKILL.md step 1): every item row of the newest hundred run issues, open or closed, newest first (a new-rule pull request can wait for many runs); a `paused (usage limit)` or `waiting` row is taken up unless the same `#n` has a row in a newer run issue (the current one included), which settles it.

```sh
gh issue list -R $R --label loop-run --state all --limit 100 --json number,body --jq '.[] | {number, items: [.body | split("\n")[] | select(test("^\\| #[0-9]+ \\|"))]}'
```

Create one: `gh api repos/$R/issues -f title="Loop run <yyyy-mm-dd>" -F body=@<file> -f 'labels[]=loop-run'` (the body from the *Run summary* template; no board placement). The day already has a run, open or closed (`gh issue list -R $R --label loop-run --state all --search "Loop run <yyyy-mm-dd> in:title" --json number`): the title gets ` (2)`, ` (3)` and so on.

## R1. Board items and issues

```sh
gh project item-list <project.number> --owner <organization> --format json --limit 500
```

Each item has `id`, `status`, `order` (absent when unset), `size`, `labels`, `title`, `content.number`, `content.repository`, `content.type`, `content.url`. The issue's own state, labels, author association and sub-issue counts: `gh api repos/$R/issues/<n> --jq '{state, labels: [.labels[].name], created_at, author_association, user: .user.login, parent_issue_url, sub_issues_summary}'`. All open issues in one call: `gh issue list -R $R --state open --limit 500 --json number,title,labels,author,createdAt`. Comments with their trust: `gh api repos/$R/issues/<n>/comments --paginate --jq '.[] | {user: .user.login, author_association, body}'` (never cut the list short: a late comment may carry the clarifications). Sub-issues: `gh api repos/$R/issues/<n>/sub_issues`. The repository's labels: `gh label list -R $R --limit 100 --json name`.

## R2. CI on the default branch

```sh
gh run list -R <owner/repo> --workflow <ciWorkflow> --branch <defaultBranch> --limit 3 --json databaseId,status,conclusion,headSha,createdAt
```

A run that is `queued` or `in_progress` is waited for: `gh run watch <databaseId> -R <owner/repo> --exit-status` in the background (up to 30 minutes). The gate is the newest `completed` run: green means `success`.

## R3. Board status, size and order of an item

The item id: from R1 (`id` of the item whose `content.number` matches), or `gh project item-add <number> --owner <org> --url <issue url> --format json --jq .id` for an issue that is not on the board yet.

```sh
gh project item-edit --project-id $P --id <item> --field-id $ST --single-select-option-id <status option> --format json --jq .id
gh project item-edit --project-id $P --id <item> --field-id $SZ --single-select-option-id <size option> --format json --jq .id
gh project item-edit --project-id $P --id <item> --field-id $OR --number <order> --format json --jq .id
```

## R4. The run issue body

Read, change, write back the whole body (the Items table gets a row per item; the row's outcome column is rewritten when the item ends):

```sh
gh api repos/$R/issues/<run> --jq .body > <file>
gh api -X PATCH repos/$R/issues/<run> -F body=@<file>
```

At the end of the run (SKILL.md step 10), after the body with its `Ended:` line, in this order: the title, the count of unticked task lines, the *Run ended* comment that states the count, and the close only when the count is 0. Two calls, because the comment text needs the count. The count is taken from the body you just wrote; a read that fails is not 0: stop and leave the issue open, the next tick completes the tail (step 1).

```sh
t=$(gh api repos/$R/issues/<run> --jq .title) || exit 1
case "$t" in *" merged,"*) ;; *) gh api -X PATCH repos/$R/issues/<run> -f title="$t: <a> merged, <b> waiting, <c> parked, <d> filed, <e> triaged" --jq .title || exit 1 ;; esac   # the counts once
gh api repos/$R/issues/<run> --jq .body > <file> || exit 1
k=$(grep -c '^- \[ \]' <file> || true); echo "k=$k"   # grep exits 1 when the count is 0, which is the close case
```

Write the *Run ended* comment with that count, then:

```sh
gh issue comment <run> -R $R --body-file <comment> && if [ <k> = 0 ]; then gh issue close <run> -R $R --reason completed; fi
```

## R5. File an issue (spin-off, question or follow-up) and place it

```sh
gh api repos/$R/issues -f title="<title>" -F body=@<file> -f 'labels[]=<label>' --jq '[.number,.id,.html_url]|@tsv'
item=$(gh project item-add <project.number> --owner <org> --url <url> --format json --jq .id)
# then R3: status Todo, size filed.size, order filed.order
```

A follow-up found on the way is titled `{RuleID}: <what>` with the problem, a minimal AL example, why it was left out and a link to the pull request; labels `bug`, `enhancement` or `investigate` only. A policy question gets `question` and a body with the current behaviour, where the rule doc records it, what moves on "change" and the recommendation. Link every filed issue from the originating issue with the *Spin-off filed* comment.

## R6. The pull request and its checks

```sh
gh pr list -R <owner/repo> --state all --limit 100 --json number,headRefName,state,isDraft,isCrossRepository,url,body --jq '[.[] | select((.headRefName | startswith("<branch prefix>")) and (.isCrossRepository | not))]'
git -C <worktree> push -u origin <branch>
gh pr create -R <owner/repo> --head <branch> --base <defaultBranch> --draft --title "<type(ID): summary>" --body-file <file>
gh pr ready <n> -R <owner/repo>            # and: gh pr ready --undo <n>
gh pr view <n> -R <owner/repo> --json statusCheckRollup --jq '[.statusCheckRollup[] | {name, status, conclusion}]'
```

The title is a conventional-commit line scoped by rule id. A pull request opened as a draft and marked ready later starts no CI: open it ready, or close and reopen it after `gh pr ready`. Green means the check named `requiredCheck` has `conclusion` `SUCCESS`; it is created by the test-report workflow only after the pull-request workflow completes, so poll until it exists (`gh pr checks <n> --watch --interval 60` in the background ends before it appears). Test jobs pass even when tests fail: read failures through the check run (`gh api repos/$R/check-runs/<id> --jq .output.summary` and `/annotations`).

## R7. The pull request body

`gh pr edit` fails on this organization's repositories. Use:

```sh
gh api -X PATCH repos/<owner/repo>/pulls/<n> -F body=@<file>
```

## R8. Squash-merge

`gh pr merge` through the Bash tool hangs on an interactive prompt. Use the PowerShell tool, or `pwsh -NoProfile -Command` from Bash, with the body in a single-quoted here-string:

```powershell
$env:GH_PROMPT_DISABLED = '1'
$body = @'
<pull request body>

Co-Authored-By: <the merging model's trailer>
'@
gh pr merge <n> -R <owner/repo> --squash --subject '<title> (#<n>)' --body $body
```

The `(#<n>)` is not appended when a subject is given. Merge only when `mergeStateStatus` is `CLEAN` and the required check is green.

## R9. Comments and labels

```sh
gh issue comment <n> -R $R --body-file <file>
gh issue edit <n> -R $R --add-label <label>      # --remove-label
gh issue close <run> -R $R --reason completed     # the run issue only, at the end of a run (R4); the loop closes no other issue
gh api repos/$R/issues/<n> --jq .author_association   # OWNER, MEMBER, CONTRIBUTOR, NONE: trust per config.trustedAuthors
```

## R10. Superseded runs on the default branch

Every push to `main` queues a full build matrix; several merges in a row starve the pull request runs.

```sh
gh run list -R $R --workflow <ciWorkflow> --branch main --status queued --json databaseId,headSha,createdAt
gh run cancel <id> -R $R     # every queued run except the newest
```

## R11. The docs companion in alcops.dev

```sh
git -C ../alcops.dev worktree add ../alcops.dev-<slug> -b docs/<id>-<slug> origin/main
# edit content/docs/analyzers/<copslug>/<ID>.md, then:
cd ../alcops.dev-<slug> && npm install && hugo --minify
git -C ../alcops.dev-<slug> push -u origin docs/<id>-<slug>
gh pr create -R ALCops/alcops.dev --head docs/<id>-<slug> --base main --title "docs(<ID>): <summary>" --body-file <file>
```

The folder casing of the cop in `content/docs/analyzers/` is the cop name (`LinterCop`, `PlatformCop`). Before pushing a follow-up commit to a docs branch, check that its pull request is still open (`gh api repos/ALCops/alcops.dev/pulls/<n> --jq .state`): a commit on a merged branch is orphaned. Every external link on the page is verified with `curl -sI` before the push.

## R12. Worktree with the Dev Tools junction (Windows)

Worktrees lack the git-ignored Dev Tools folder that the projects resolve as `../../Microsoft.Dynamics.BusinessCentral.Development.Tools` from `src/<Cop>/`. Without it nothing builds and `dotnet format --verify-no-changes` exits 0 while verifying nothing.

```powershell
New-Item -ItemType Junction -Path '<worktree>/Microsoft.Dynamics.BusinessCentral.Development.Tools' -Target '<main checkout>/Microsoft.Dynamics.BusinessCentral.Development.Tools'
```

Remove the junction before the worktree, never the other way round: `git worktree remove` follows the junction and empties the main checkout's Dev Tools folder.

```sh
cmd //c rmdir "<worktree>\Microsoft.Dynamics.BusinessCentral.Development.Tools"
git worktree remove <worktree> && git branch -D <branch>
```

On Linux the folder can be a symbolic link; `git worktree remove` does not follow it.

## R13. The base worktree (before-analyzers of the BCApps scan)

```sh
git worktree add <baseWorktree> --detach origin/main      # once; later: git -C <baseWorktree> checkout --detach origin/main
# junction as in R12, then:
for cop in ApplicationCop DocumentationCop FormattingCop LinterCop PlatformCop TestAutomationCop; do
  dotnet build <baseWorktree>/src/ALCops.$cop/ALCops.$cop.csproj -c Release --nologo -v quiet
done
```

The analyzer folders are `<baseWorktree>/src/ALCops.<Cop>/bin/Release/net10.0/`. Refresh after every merge to `main`.

## R14. The BCApps scan

```sh
pwsh -NoProfile -File tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers <baseWorktree>/src/ALCops.<Cop>/bin/Release/net10.0/ALCops.<Cop>.dll -Ids <ids> -Out <scratch>/gate-<id>-before.txt
pwsh -NoProfile -File tools/BcAppsScan/Invoke-BcAppsScan.ps1 -Analyzers <worktree>/src/ALCops.<Cop>/bin/Release/net10.0/ALCops.<Cop>.dll -Ids <ids> -Out <scratch>/gate-<id>-after.txt
dotnet tools/BcAppsScan/bin/Release/net10.0/BcAppsScan.dll diff --before <scratch>/gate-<id>-before.txt --after <scratch>/gate-<id>-after.txt --sample <sample>
```

The scan resolves the latest shipped release of microsoft/BCApps into its cache outside the repository and keeps it until refreshed: pass `-Refresh` to the first scan of a run, never between the before and the after run of one item; `diff` refuses two results of different releases. The loop never passes `-LocalRepo`, which would fetch into the clone of the repo map. A change under `src/ALCops.Common` runs with `-Ids all` for every cop. Exit code 3 of a run is an analyzer exception: a park. Every sampled line is opened in the snapshot folder before it is classified.
