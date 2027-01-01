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
| Every record that calls `Next` in an `until` condition, or `Find`/`FindSet` in a `while` condition, drives the loop | `until (A.Next() = 0) or (B.Next() = 0)` reads a row of both records per iteration |
| Only `CalcFields` on a record driving the loop is flagged | Avoids false positives on other records touched inside the loop |
| The loop record and the `CalcFields` receiver are compared by symbol (Common `GetReceiverRecordSymbol`), never by name | `this.Job` and a local `Job` are different records. In a table `Rec`, `this` and the bare form bind differently but are one record, so all three resolve to the table |
| The current record of a table, tableextension or page is reported like any other record, in every receiver form | The loop costs the same queries, and `SetAutoCalcFields` works on the current record. The message calls it `Rec` |
| `CalcFields` inside `if`/`case` within the loop is skipped; a nested loop resets the conditional depth so its own body counts as unconditional | A conditional `CalcFields` may not run every iteration; accepted false negative for zero false positives, while a nested loop is unconditional relative to itself |
| Severity Warning | Stronger than Info because the perf impact in loops is significant |
| An existing `SetAutoCalcFields` call does not suppress | Always flag `CalcFields` in a loop even if `SetAutoCalcFields` exists |
| No version gate | `SetAutoCalcFields` available since runtime 1.0 |

### Receiver-form verdicts

"ok" and "fixed" both mean the form is handled and the named fixture pins it: `HasDiagnostic/` in the analyzer columns, `HasFix/` in the code fix columns, where `SetAutoCalcFields` gets the receiver form of the `CalcFields` call. "By design" and "known limitation" are not reported (or not fixed), pinned by a `NoDiagnostic/` (or `NoFix/`) fixture; a known limitation is a true positive that is missed. "n/a" means the form does not compile, or no diagnostic exists to fix.

| Form and context | Analyzer | Fixture | Code fix | Fixture |
|---|---|---|---|---|
| Local variable in a codeunit | ok | `FindSetRepeatUntil` | ok | `FindSetRepeatUntil` |
| Local variable in a table, tableextension | ok | `NamedVariableInTable`, `NamedVariableInTableExtension` | see Not pinned | |
| Local variable in a page, pageextension, request page | ok | `NamedVariableInPage`, `NamedVariableInPageExtension`, `NamedVariableInRequestPage` | see Not pinned | |
| Local variable in a data item or xmlport element trigger | ok | `NamedVariableInDataItem`, `NamedVariableInXmlPortElement` | see Not pinned | |
| Global variable, parameter, named return value | ok | `GlobalVariable`, `ParameterVariable`, `ReturnValueVariable` | see Not pinned | |
| `this.<Global>` in a codeunit | ok | `ThisQualifiedGlobalVariable` | ok | `ThisQualifiedGlobalVariable` |
| `this.<Global>` beside a local of the same name | fixed: two records | `ThisQualifiedGlobalBesideLocal`; `CalcFields` on the local: `ThisQualifiedGlobalLoopLocalCalcFields` (`NoDiagnostic/`) | ok | `ThisQualifiedGlobalBesideLocalExistingCall` |
| Namespaced fully qualified variable | ok | `NamespacedTableReference` | ok | `NamespacedTableReference` |
| Variable in parentheses (`(X).CalcFields(F)`) | fixed | `ParenthesizedReceiver` | fixed | `ParenthesizedReceiver` |
| Bare call in a `with` block | ok | `WithBlockBare` | fixed | `WithBlockBare` |
| Bare call in a `with` block, record fetched before the block | ok | `WithBlockInsideFetch` (`NoFix/`) | by design, no fix | `WithBlockInsideFetch` |
| `Rec` in a table, tableextension | ok | `RecSelf`, `RecSelfInTableExtension` | ok | `RecSelf`, `RecSelfInTableExtension` |
| Bare self in a table, tableextension | fixed | `BareSelf`, `BareSelfInTableExtension` | fixed | `BareSelf`, `BareSelfInTableExtension` |
| Bare self in a field trigger of a table, tableextension | fixed | `BareSelfInFieldTrigger`, `BareSelfInTableExtensionFieldTrigger` | fixed | `BareSelfInFieldTrigger` |
| `this` in a table, tableextension | fixed | `ThisSelf`, `ThisSelfInTableExtension` | fixed | `ThisSelf`, `ThisSelfInTableExtension` |
| `Rec`, bare and `this` mixed in one loop | fixed | `MixedSelfForms`, `MixedSelfFormsWithThis` | fixed | `BareSelfMixedForms`, `BareSelfExistingCallAppend`, `RecSelfExistingBareCallAppend`, `MixedSelfForms` (`HasFixAll/`) |
| Self form in a loop over another record, and the reverse (`xRec` included) | by design | `SelfFormsInLoopOverOtherRecord`, `ThisSelfInLoopOverOtherRecord`, `OtherRecordInSelfLoop` | n/a | |
| Self form in a `TableType = Temporary` table | by design | `TemporaryTableTypeSelfForms`, `TemporaryTableTypeThisSelf` | n/a | |
| `Rec` in a `TableNo` codeunit `OnRun` | ok | `OnRunRec` | ok | `OnRunRec` |
| Bare call in a `TableNo` codeunit `OnRun` | ok | `OnRunRecBare`, `OnRunRecMixedForms`, `OnRunRecNamespaced` | fixed | `OnRunRecBare`, `OnRunRecBareTwoLoops` (`HasFixAll/`) |
| `Rec`, bare call, `this.Rec` on a page | ok | `PageRec`, `PageRecBare`, `PageThisRec` | ok (`Rec`, `this.Rec`), fixed (bare) | `PageRec`, `PageRecBare`, `PageThisRec` |
| `Rec`, bare call on a page with `SourceTableTemporary` | by design | `TemporaryPageRec` | n/a | |
| `Rec`, bare call on a pageextension | ok | `PageExtensionRec`, `PageExtensionRecBare` | fixed (bare) | `PageExtensionRecBare` |
| `this.Rec` on a pageextension | n/a (AL0847) | | n/a | |
| `Rec`, bare call, `this.Rec` on a report request page | ok | `RequestPageRec`, `RequestPageRecBare`, `RequestPageThisRec` | fixed (bare) | `RequestPageRecBare` |
| `Rec` in the report body, on an xmlport request page | ok | `ReportBodyRec`, `XmlPortRequestPageRec` | see Not pinned | |
| `Rec`, bare call on a reportextension request page | n/a (AL0161, AL0118) | | n/a | |
| Data item in its `OnAfterGetRecord`, named, bare, `this.<DataItem>` | ok | `ReportOnAfterGetRecord`, `DataItemBare`, `DataItemThis` | by design, no fix (nothing in the trigger fetches the record) | `DataItemBareOnAfterGetRecord` |
| Local named like the data item in `OnAfterGetRecord` | fixed: another record | `DataItemLocalNamedLikeDataItem` (`NoDiagnostic/`) | n/a | |
| Data item in an explicit loop, named and bare | ok | `DataItemLoopNamed`, `DataItemLoopBare` | ok (named), fixed (bare) | `DataItemLoopNamed`, `DataItemLoopBare` |
| Data item added by a reportextension, named and bare | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBare` | see Not pinned | |
| Data item modified by a reportextension | known limitation | `ReportExtensionModifiedDataItem` | n/a | |
| Data item or xmlport element with `UseTemporary` | by design | `TemporaryDataItemBare`, `TemporaryXmlPortElement` | n/a | |
| Query data item | n/a (a query has no data item triggers) | | n/a | |
| Xmlport table element in an explicit loop, named | fixed | `XmlPortElement` | fixed | `XmlPortElement` |
| Xmlport table element in its `OnAfterGetRecord` | known limitation | `XmlPortElementOnAfterGetRecord` | n/a | |
| Xmlport table element, bare call | n/a (AL0118) | | n/a | |
| Element of a record array | known limitation | `ArrayElement` | n/a | |

**Not pinned:**

- Analyzer: a local variable in a reportextension or xmlport request page trigger.
- Code fix: a local variable outside a codeunit, a global, parameter or return value without `this`, `Rec` on a pageextension, request page or report body, `this.Rec` on a request page, and a loop in the trigger of an added data item. The fix copies the receiver as written and does not look at the containing object, so these take the path of the pinned cases.

## Deliberate non-reports

- Temporary records (`temporary` keyword or `TableType = Temporary`): `SetAutoCalcFields` rewrites the SQL SELECT, which in-memory records never issue ([#364](https://github.com/ALCops/Analyzers/issues/364)).
- `CalcFields` inside conditional branches within the loop, even when every branch calls it.
- `CalcFields` on a record passed to another method (cross-method tracking is out of scope).
- `RecordRef` and `foreach`: `RecordRef` has no `CalcFields`, and AL `foreach` works on List/Array only.
- Elements of a record array (`Items[1].CalcFields(F)`): the receiver operation has no symbol to match with the loop variable. The CodeFix therefore never has to tell array elements apart.
- The `OnAfterGetRecord` trigger of an xmlport table element, and the `OnBeforeAfterGetRecord` and `OnAfterAfterGetRecord` triggers of a data item that a reportextension modifies: only the `OnAfterGetRecord` trigger of a report data item counts as an implicit loop. An explicit loop over an xmlport table element is reported.

## Known issues

- The synthesized `Rec` of a pageextension or request page is typed as a regular record even when its source table is temporary, so a `CalcFields` loop over it is reported there although `SetAutoCalcFields` has no effect.
- `SetAutoCalcFields` on the current record of a table, or on a `var` parameter, stays active on the caller's variable after the procedure returns: the caller's later reads calculate the FlowFields as well.
- The search for an existing `SetAutoCalcFields` call does not see a reset through `ClearAll()` or in a procedure that receives the record as `var`. The fields are then appended to a call whose list may have been cleared, and running the fix again does not help because the `CalcFields` is gone: the developer has to add the field by hand. Accepted because it is rare, and stopping at every procedure call would make the append rule useless.
- `Rec.Copy(Other)` is not treated as a reset, although it carries over the list of the other record.
- An inserted call lands above the blank lines and comments that lead its target, because they are the target's leading trivia.

- A table procedure called on the record counts as a possible fetch whether its body fetches or not. When the caller positioned the record and the method only calls such a procedure before the loop (`CheckSetup(); repeat ...`), the fix places `SetAutoCalcFields` above that call and the first record is not calculated.
- A publisher with `IncludeSender = true` hands the record to its subscribers as `sender`, so a subscriber can fetch it. It is not treated as a possible fetch.

## SDK facts

- The callee of a setter call (`Load` in `Load := Value`) binds as a call of its own, without the argument. Only the operation of the assignment statement carries the argument.
- `InsertNodesBefore` throws `InvalidOperationException` in the SDK `SyntaxReplacer` when the target node is not in a statement list (`BlockSyntax` or `RepeatStatementSyntax` body).
- `SetAutoCalcFields` accumulates: fields are added to those set earlier, and only a call without arguments clears the list. Documented in the [NAV 2018 reference](https://learn.microsoft.com/en-us/previous-versions/dynamicsnav-2018-developer/setautocalcfields-function--record-); the current AL reference page no longer says it.
- `SyntaxNodeRemover` prepends the trivia it keeps to the next token's leading trivia, in front of that token's own indentation. `KeepLeadingTrivia | KeepTrailingTrivia | AddElasticMarker` therefore leaves an extra whitespace-only line, which the formatter does not remove.
- The formatter re-indents comments inside a formatted span. In a `begin..end` wrap, a comment that ends up directly before `until` gets the indentation of `until`, because it is that token's leading trivia. A comment outside a formatted span keeps its position.
- The SDK `CodeAction` post-formats only elastic-annotated spans; source nodes (unlike factory-created tokens) carry no elastic trivia.

## Test notes

- Fixtures using the `this` self-reference keyword are gated with `SkipTestIfVersionIsTooLow("14.0")` (runtime 14.0, BC 2024 wave 2).
- Fixtures that extend a table, page or report of the same file are gated at 13.0: older compilers reject an extension of a same-module object.
- The `HasFix` and `NoFix` tests assert the diagnostic at the markers first, because `TestCodeFix` and `NoCodeFix` do not need the analyzer to report it.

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
| A fetch in a branch, or a call to a procedure that can fetch (it gets the record as `var`, or belongs to its table), setter syntax (`Load := Value`) included, is the target only when no certain fetch precedes it; of several, the earliest uncertain fetch | `Rec.FindSet(); if X then Rec.FindLast(); repeat ...`: a call between the two leaves the first record uncalculated when `X` is false. A call before the earlier fetch covers both. The earliest position is safe because a reset ends the walk |
| Raising an event on the record (`OnBeforeX()`, `Rec.OnBeforeX()`) is not a possible fetch, but passing the record to a publisher as `var` is | A publisher has no body. With the `var` record a subscriber can fetch, as in the `IsHandled` pattern, and a call inserted behind the publisher would miss that first record |
| No fix when nothing in the method fetches the record, or when the list may be reset between the fetch and the loop, in the fetching statement, in the body of a `while` whose condition fetches, or in a loop around the target | There is no position where the call works for every record: before the reset it is wiped, after the fetch it misses the first record |
| The first `CalcFields` passes its argument list through, separators and parentheses included; each argument that is added gets a comma in front of the last argument's trailing comment and keeps its own comments | A list rebuilt from the bare arguments lost comments behind a comma. A comma behind a line comment would become part of it. The lines of a multi-line list keep their original indentation |
| A comment inside the removed statement that does not travel with an argument gets its own line in the statement's place | No comment may vanish. This covers a comment behind `(`, between `)` and `;`, and on a field the call already has |
| No fix when the `CalcFields` call is the single statement of a loop body, or its return value is used | Neither can be removed as a statement: the body is a required child, and the assignment needs a value |
| Reuse the receiver expression from the `CalcFields` member access (trivia stripped) instead of rebuilding it from text; a bare `CalcFields` gets a bare `SetAutoCalcFields` | `SyntaxFactory.IdentifierName(expression.ToString())` turned `this.Job` into the quoted identifier `"this.Job"` ([#428](https://github.com/ALCops/Analyzers/issues/428)) |
| Calls are found and matched through their bound operation (`GetCall`, `GetCalledRecord`), in every receiver form and without parentheses | A table procedure can be named like a built-in method, and `FindSet()`, `Rec.FindSet()` and `this.FindSet()` fetch the same record |
| No fix for a bare `CalcFields` in a `with` block when the insertion target lies outside that block | The bare call would bind to another record there, or not compile |
| Attach `SyntaxFactory.ElasticMarker` leading trivia to the reused node | Without it the inserted statement loses its indentation (see SDK facts) |
| An insertion target that is the single statement of a branch or loop body is wrapped in `begin..end` (Common `InsertStatementsBefore`) | Same helper and layout as PC0030; `InsertNodesBefore` alone would throw ([#398](https://github.com/ALCops/Analyzers/issues/398)) |
