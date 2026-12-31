---
paths:
  - "src/ALCops.PlatformCop/**/UseSetAutoCalcFieldsForLoops*"
  - "src/ALCops.PlatformCop.Test/Rules/UseSetAutoCalcFieldsForLoops/**"
---

# PC0035: UseSetAutoCalcFieldsForLoops

## Purpose

Detects `CalcFields` calls inside loop bodies and recommends using `SetAutoCalcFields` before the loop instead. Each `CalcFields` inside a loop generates a separate SQL query per FlowField per iteration, while `SetAutoCalcFields` bundles FlowField calculation into the main SELECT query.

Registers `RegisterCodeBlockAction` on method/trigger bodies; main type `CalcFieldsInLoopWalker`.

**References:**
- [Discussion #74](https://github.com/StefanMaron/BusinessCentral.LinterCop/discussions/74)
- [MS Docs: Record.SetAutoCalcFields](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-setautocalcfields-method)
- [CalcFields vs SetAutoCalcFields](https://www.kauffmann.nl/2014/04/04/calcfields-vs-setautocalcfields/)

## Design decisions

| Decision | Rationale |
|---|---|
| Loops recognized: `FindSet`/`Find` + `repeat-until`, `while-do`, and report `OnAfterGetRecord` (the DataItem is the implicit loop variable) | These are the patterns that iterate over records |
| Only `CalcFields` on the variable driving the loop is flagged | Avoids false positives on other records touched inside the loop |
| `CalcFields` inside `if`/`case` within the loop is skipped; a nested loop resets the conditional depth so its own body counts as unconditional | A conditional `CalcFields` may not run every iteration; accepted false negative for zero false positives, while a nested loop is unconditional relative to itself |
| Severity Warning | Stronger than Info because the perf impact in loops is significant |
| An existing `SetAutoCalcFields` call does not suppress | Always flag `CalcFields` in a loop even if `SetAutoCalcFields` exists |
| No version gate | `SetAutoCalcFields` available since runtime 1.0 |

## Deliberate non-reports

- Temporary records (`temporary` keyword or `TableType = Temporary`): `SetAutoCalcFields` rewrites the SQL SELECT, which in-memory records never issue ([#364](https://github.com/ALCops/Analyzers/issues/364)).
- `CalcFields` inside conditional branches within the loop, even when every branch calls it.
- `CalcFields` on a record passed to another method (cross-method tracking is out of scope).
- `RecordRef` and `foreach`: `RecordRef` has no `CalcFields`, and AL `foreach` works on List/Array only.
- Elements of a record array (`Items[1].CalcFields(F)`): the receiver operation has no symbol to match with the loop variable. The CodeFix therefore never has to tell array elements apart.
- `Rec`, `this` and bare self forms inside a table: the object's own record is always the loop variable there; no separate fixtures.

## Known issues

- The search for an existing `SetAutoCalcFields` call does not see a reset through `ClearAll()` or in a procedure that receives the record as `var`. The fields are then appended to a call whose list may have been cleared, and running the fix again does not help because the `CalcFields` is gone: the developer has to add the field by hand. Accepted because it is rare, and stopping at every procedure call would make the append rule useless.
- `Rec.Copy(Other)` is not treated as a reset, although it carries over the list of the other record.
- An inserted call lands above the blank lines and comments that lead its target, because they are the target's leading trivia.

## SDK facts

- `InsertNodesBefore` throws `InvalidOperationException` in the SDK `SyntaxReplacer` when the target node is not in a statement list (`BlockSyntax` or `RepeatStatementSyntax` body).
- `SetAutoCalcFields` accumulates: fields are added to those set earlier, and only a call without arguments clears the list. Documented in the [NAV 2018 reference](https://learn.microsoft.com/en-us/previous-versions/dynamicsnav-2018-developer/setautocalcfields-function--record-); the current AL reference page no longer says it.
- `SyntaxNodeRemover` prepends the trivia it keeps to the next token's leading trivia, in front of that token's own indentation. `KeepLeadingTrivia | KeepTrailingTrivia | AddElasticMarker` therefore leaves an extra whitespace-only line, which the formatter does not remove.
- The formatter re-indents comments inside a formatted span. In a `begin..end` wrap, a comment that ends up directly before `until` gets the indentation of `until`, because it is that token's leading trivia. A comment outside a formatted span keeps its position.
- The SDK `CodeAction` post-formats only elastic-annotated spans; source nodes (unlike factory-created tokens) carry no elastic trivia.

## Test notes

- Fixtures using the `this` self-reference keyword are gated with `SkipTestIfVersionIsTooLow("14.0")` (runtime 14.0, BC 2024 wave 2).

## CodeFix: UseSetAutoCalcFieldsForLoopsCodeFixProvider

| Decision | Rationale |
|---|---|
| Remove the `CalcFields` statement and insert `SetAutoCalcFields(fields)` before the statement that fetches the record, passing the arguments through unqualified | Mirrors the recommended pattern; field names are already unqualified in `CalcFields` |
| Append the fields to an existing `SetAutoCalcFields` on the same variable (symbol identity) instead of inserting a second call, when that call always runs before the insertion target: the nearest one among the preceding siblings of the target and of each statement around it | One call per variable reads better; a second call would be equally correct because the list accumulates. A call inside a branch is not a sibling, so it is never extended |
| Insert a new call when the search meets a possible reset of the list before it finds a call: `Clear(Rec)`, an assignment to the variable, or `SetAutoCalcFields` without arguments, anywhere inside a statement (branches included), or anywhere in a loop that encloses the target but not the call | Appending to the earlier call would leave the field uncalculated on a path that resets the list, while a second call is always correct. A reset after the target in an enclosing loop runs before its next iteration. `Reset` and the filter methods do not stop the search. Matched by symbol |
| Insert a new call when the existing call contains a directive, or a directive lies between it and the insertion target | A call in an `#if` block may not be compiled |
| All `CalcFields` calls with the same destination and variable become one call: union of the fields in source order, deduplicated by field symbol, source spelling kept | Two calls in one loop, or two loops behind one existing call, share a destination |
| Custom `FixAllProvider.Create` that applies every edit through one `SyntaxEditor`; the single fix runs the same path | `BatchFixer` drops one of two inserts at the same position, so the second `CalcFields` stayed in the loop ([#556](https://github.com/ALCops/Analyzers/issues/556)). |
| Blank lines and comments around the removed statement stay; only its own indentation and line go. A trailing comment, or a block comment in front of the statement, keeps the line | They belong to the surrounding code ([#556](https://github.com/ALCops/Analyzers/issues/556)). The statement's trivia is reduced to what has to stay, then it is removed with `KeepLeadingTrivia`; keeping all trivia doubles the line (see SDK facts) |
| No fix when the `CalcFields` statement or the insertion target carries a directive (Common `BlocksStatementInsertion`), or a directive lies between them | Preserve-or-bail policy of `codefix-development.md`. A directive in between can move the call out of an `#if` block even though neither statement carries it |
| Insertion target: the statement that fetches the record, found by walking outward from the loop over the record (preceding siblings, then an enclosing `if` or `while` condition, then that statement's siblings, up to the method body) | The call only affects records fetched after it. Starting from the loop over the record, not the nearest loop, keeps the call out of the outer loop's body when the `CalcFields` sits in a loop over another record |
| A fetch in a branch, or a call to a procedure that can fetch (it gets the record as `var`, or belongs to its table), is the target only when no certain fetch precedes it; of several, the earliest uncertain fetch | `Rec.FindSet(); if X then Rec.FindLast(); repeat ...`: a call between the two leaves the first record uncalculated when `X` is false. A call before the earlier fetch covers both. The earliest position is safe because a reset ends the walk |
| No fix when nothing in the method fetches the record, or when the list may be reset between the fetch and the loop, in the fetching statement, in the body of a `while` whose condition fetches, or in a loop around the target | There is no position where the call works for every record: before the reset it is wiped, after the fetch it misses the first record |
| The first `CalcFields` passes its argument list through, separators and parentheses included; each argument that is added gets a comma in front of the last argument's trailing comment and keeps its own comments | A list rebuilt from the bare arguments lost comments behind a comma. A comma behind a line comment would become part of it. The lines of a multi-line list keep their original indentation |
| A comment inside the removed statement that does not travel with an argument gets its own line in the statement's place | No comment may vanish. This covers a comment behind `(`, between `)` and `;`, and on a field the call already has |
| No fix when the `CalcFields` call is the single statement of a loop body, or its return value is used | Neither can be removed as a statement: the body is a required child, and the assignment needs a value |
| Reuse the receiver expression from the `CalcFields` member access (trivia stripped) instead of rebuilding it from text | `SyntaxFactory.IdentifierName(expression.ToString())` turned `this.Job` into the quoted identifier `"this.Job"` ([#428](https://github.com/ALCops/Analyzers/issues/428)) |
| Attach `SyntaxFactory.ElasticMarker` leading trivia to the reused node | Without it the inserted statement loses its indentation (see SDK facts) |
| An insertion target that is the single statement of a branch or loop body is wrapped in `begin..end` (Common `InsertStatementsBefore`) | Same helper and layout as PC0030; `InsertNodesBefore` alone would throw ([#398](https://github.com/ALCops/Analyzers/issues/398)) |
