# Templates

Texts the loop posts. `<...>` is filled in; a line in square brackets is a note and is not posted. Every issue body and comment the loop posts ends with `config.signature` (shown as `<signature>`), which marks it as the loop's record rather than a maintainer instruction. No home paths, no user names, no name of the private SDK source repository.

## Run summary (issue, label `loop-run`, title `Loop run <yyyy-mm-dd>`, with ` (2)`, ` (3)` and so on when the day already has one)

```markdown
Started: <yyyy-mm-ddThh:mm:ssZ>
Cap: <hours> h, <reviewRounds> review rounds per item

[`<hours>` is `--hours` of the command that started the run, otherwise `config.caps.runHours`, written with a dot and a leading digit (`0.5`, `12.5`); every tick reads the window from this line.]

## Items

| Issue | Title | Outcome | Pull request | Notes |
|---|---|---|---|---|
| #<n> | <title> | in progress | | started <hh:mm>; kind: <kind> |

[Outcome becomes `merged`, `waiting <pr url>` (a new rule, or a pull request left for the maintainer), `parked -> #<q>`, `proposal posted`, `recommended`, `reported`, `paused (usage limit)` or `skipped (<reason>)`.]

## Triaged

- #<n> <kind> <size> order <order> <comment posted, or none>

## Filed

- #<n> <title> (<spin-off | needs-input | follow-up | question>, from #<origin>)

## For the maintainer

- none

[The section is created as `- none`; the first task line replaces that line, and the section gets one task line per thing that only this issue records, as it happens (SKILL.md step 1 case 3, steps 2, 8.3, 8.4 and 10):
`- [ ] <pull request url>: ready, waiting for the merge (<new rule | merge refused: <reason> | reason>)`
`- [ ] label <name>: missing in the repository, wanted by the triage of #<n>; create it or dismiss it`
`- [ ] main: CI red, the run stopped on it`
A parked, paused, recommended, reported or proposal item and a spin-off are not listed: its own issue, its labels and the board carry it. At the end of the run the issue is closed when no unticked line is left; otherwise it stays open until every line is ticked and the maintainer closes it.]

<signature>
```

At the end, two lines are inserted above the signature:

```markdown
Ended: <yyyy-mm-ddThh:mm:ssZ>
Reason: <no pickable item | run cap | CI on main red | merge refused: <url> | usage limit>; merged <a>, waiting <b>, parked <c>, filed <d>, triaged <e>
```

Then, in this order: the title gets `: <a> merged, <b> waiting, <c> parked, <d> filed, <e> triaged` appended, the unticked lines of *For the maintainer* are counted, the *Run ended* comment is posted with that result, and the issue is closed when the count is 0 (recipe R4).

## Run ended (comment on the run issue)

```markdown
Ended <yyyy-mm-ddThh:mm:ssZ>: <reason>; merged <a>, waiting <b>, parked <c>, filed <d>, triaged <e>. <Nothing waits for the maintainer: this issue is closed. | <k> line(s) wait for the maintainer (the task list in the body): this issue stays open until they are done.>

<signature>
```

## Pull request body

```markdown
## Why

<the report or the follow-up in two or three sentences, with the issue link>

## What

- <one bullet per change: analyzer, fixtures, CodeFix, rule doc>

## BCApps scan

Release <label printed by `BcAppsScan diff`> of microsoft/BCApps, before from `main`, after from this branch.

| Rule | Before | After | New | Removed |
|---|---:|---:|---:|---:|
| <ID> | <n> | <n> | <n> | <n> |

- New: <each sampled line with `file(line,col)` and the verdict: true positive because ..., or false positive because ...>
- Removed: <each sampled line with the verdict: false positive that the fix removes, or ...>
- <"no analyzer change" when the diff touches no analyzer, CodeFix or Common>

## Lessons

- <regression catalog: the cause added> | <testing.md: the CI-leg fact> | <REVIEW.md: the recurring finding> | <rule doc: the SDK fact> | none

## Review

Automated code review (<reviewer model>, `code-review` at effort <effort>).

Round 1: <m> must-fix, <s> should-fix.
- must-fix `<file:line>` <finding> - fixed | open (<evidence>)
- should-fix `<file:line>` <finding> - fixed | open (<reason>)

Open: none | <finding and the evidence it is not a defect>

## Assumptions

- <tier-1 choices, or "none">

## Follow-ups

- #<n> <title> | recorded in the rule doc | none

Fixes #<issue> | Refs #<issue> (stays open until the stable release)

Companion docs PR: ALCops/alcops.dev#<n> | no docs change (what the rule reports is unchanged)

🤖 Generated with [Claude Code](https://claude.com/claude-code)
```

## Docs companion (pull request in alcops.dev)

```markdown
Documents the behaviour change of ALCops/Analyzers#<n> on the <ID> page: <what changed in the Exception section, the targets table or the examples, one line each>.

Merges after the Analyzers pull request.

🤖 Generated with [Claude Code](https://claude.com/claude-code)
```

## Missing reproduction (comment on a bug report without AL)

```markdown
Thanks for the report. To reproduce it, the issue needs a minimal AL object that shows <the diagnostic firing | not firing>: the object, the procedure and the exact line with the ID. The analyzer version and the BC version help too. The issue is on the backlog and is picked up once the example is here.

<signature>
```

## By design (comment when the rule doc records the reported behaviour as intended)

```markdown
The reported behaviour is a recorded design decision of <ID>: <the rule doc line, in words>. Changing it is a policy decision for the maintainer, so the issue is labeled `question`; the alternatives are <a> and <b>, and <what each would change on the Base Application, when known>.

<signature>
```

## Duplicate (comment)

```markdown
This report has the same cause as #<original> (<one line why>). It stays open for the maintainer to confirm; the fix is tracked there.

<signature>
```

## Proposal (comment on a `new-rule` issue; the label `proposal` is added)

```markdown
## Rule proposal: <ID> <RuleName> (<Cop>)

| Parameter | Proposed | Why |
|---|---|---|
| ID | <next free id> | next free sequential id of the cop |
| RuleName | <PascalCase> | |
| Reports | <one sentence> | |
| Deliberately not reported | <one sentence per non-report> | |
| Category | <category> | |
| Default severity | <severity> | |
| Enabled by default | <yes/no> | |
| CodeFix | now | later | never | |
| Configurable (alcops.json) | <key and default, or no> | |
| Minimum BC/SDK version | <version or none> | <SDK member that decides it> |
| Receiver forms and extension objects | <which are covered> | |

## Base Application estimate

<count> candidate sites found by <method: text search for the construct | a probe analyzer over the scan's release>, <n> sampled: <k> would be true positives (<examples>), <m> false positives (<examples>). Limits of the estimate: <...>.

## Overlap

<Microsoft cops (AA/AS/PTE), LinterCop, BCQuality guidance: the rule or article that covers the same ground, or none>

## Open questions

- <...>

To approve: answer the open questions in a comment, adjust any row, and swap the label `proposal` for `approved`.

<signature>
```

## Recommendation (comment on a `question` issue; the label `needs-input` is added)

```markdown
## Recommendation

Current behaviour: <one line, with the rule doc section that records it>.

| Option | What changes | On the Base Application |
|---|---|---|
| <a> | <...> | <counts from the BCApps scan, sampled hits classified> |
| <b> | <...> | <...> |

Recommended: <option> because <reason>. Fixtures and rule doc rows that move: <...>.

<signature>
```

## Investigation report (comment on an `investigate` issue; the label `needs-input` is added)

```markdown
# Investigation Report: <title>

## Summary
<three lines>

## Method
<what was run or read: the BCApps scan run, the probe fixture, the SDK behaviour in words>

## Findings
<numbered>

## Recommendation
<the label the issue should get next: bug, enhancement, question, or close as not planned, with the reason>

## Limitations
<...>

<signature>
```

## Needs input (issue, label `needs-input`, Order and Size from `config.filed`)

```markdown
### Found while working on

#<origin> (<title>), issue loop run of <yyyy-mm-dd>.

### Question

<the question in one paragraph: what the loop had to decide and why it is not its call>

### Options

1. <option> - <consequence, with the scan numbers when they matter>
2. <option> - <consequence>

Recommendation: <number> because <reason>.

### State

- Branch `<branch>`, pull request <url or none> (draft), checks <green | red: job>, review <rounds, open findings>, BCApps scan <table or none>
- Done: <what is implemented>
- Left: <what waits for the answer>

### Acceptance

- [ ] The maintainer answers here (a comment on this issue), removes `needs-input` from #<origin> and closes this issue; the next tick that picks #<origin> reads the answer here and resumes from the branch and the draft pull request.

<signature>
```

## Parked (comment on the originating issue)

```markdown
Parked by the issue loop on <yyyy-mm-dd>: <one line, the question or the cap>. Details and options in #<q>. Branch `<branch>`<, pull request <url> as a draft>. Remove the `needs-input` label once #<q> is answered; the loop then reads the answer on #<q> and resumes from the branch.

<signature>
```

## Spin-off (issue, label `spin-off`, Order and Size from `config.filed`; plus `needs-input` when the origin has untrusted content)

```markdown
### Found while working on

#<origin> (<title>), issue loop run of <yyyy-mm-dd>.

### What

<what needs to be done and why it was not done in #<origin>, with a minimal AL example when a rule is involved>

### Acceptance

- [ ] <...>

<signature>
```

## Spin-off filed (comment on the originating issue)

```markdown
Filed on the way: #<n> <title>.

<signature>
```

## Close-out (comment on the maintainer's own issue after the merge)

```markdown
Done by the issue loop in <pull request url> (merged as <sha>). <One line per deviation from the issue text and its reason, or "No deviation from the issue text."> BCApps scan: <one line per rule: before, after, new, removed>. Filed on the way: <#n, ... or none>.

<signature>
```

## Close-out, outside report (comment on an outside author's issue; the label `part of upcoming release` is added, the issue stays open)

```markdown
Fixed in <pull request url> (merged as <sha>): <what changed for the reported case, two sentences>. The fix is in the next alpha build of `main` and ships with the next stable release; this issue stays open until then. <"Not covered, tracked in #<n>: ..." when part of the report was left out.>

<signature>
```

## Commit and merge trailer

Every commit of the implementer ends with its model's `Co-Authored-By: <model> <noreply@anthropic.com>` line; the squash-merge body ends with the trailer of the model that merges. Pull request bodies end with the `🤖 Generated with [Claude Code](https://claude.com/claude-code)` line.
