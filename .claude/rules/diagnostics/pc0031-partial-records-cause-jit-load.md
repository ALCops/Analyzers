---
paths:
  - "src/ALCops.PlatformCop/**/PartialRecordsCauseJitLoad*"
  - "src/ALCops.PlatformCop.Test/Rules/PartialRecordsCauseJitLoad/**"
---

# PC0031: PartialRecordsCauseJitLoad

## Purpose

Detects `SetLoadFields`/`AddLoadFields`/`SetBaseLoadFields` calls on record variables that subsequently undergo full-field operations (Insert, Delete, Rename, TransferFields, Copy). These operations require all fields on the record to be loaded, so the platform will emit a JIT load if they're not already loaded. This makes the code strictly slower than not using partial records, and can cause "Inconsistent read of field(s)" or "JIT loading of field(s) failed" runtime errors under concurrent access.

Registers `RegisterCodeBlockAction` on method/trigger bodies; main type `PartialRecordsCauseJitLoad` with the `SetLoadFieldsWalker` operation walker. PC0030 (`UsePartialRecordsForLoops`) has its own walker; the two rules share no code beyond `RecordMethodClassification`.

**References:**
- [Issue #264](https://github.com/ALCops/Analyzers/issues/264) (Control flow false positive)
- [Issue #265](https://github.com/ALCops/Analyzers/issues/265) (Modify exclusion)
- [Issue #517](https://github.com/ALCops/Analyzers/issues/517) (roadmap verdict: globals, parameters, cross-procedure, events)
- [Discussion #155](https://github.com/ALCops/Analyzers/discussions/155)
- [MS Docs: Using Partial Records](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-partial-records)
- [MS Docs: Partial Records FAQ](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-partial-records-faq)
- [Demiliani: SetLoadFields Performances](https://demiliani.com/2021/06/03/dynamics-365-business-central-setloadfields-performances-with-reference-passing-or-value-passing-parameters/)
- [microsoft/AL#6893: Inconsistent Read Error](https://github.com/microsoft/AL/issues/6893)

## Design decisions

| Decision | Rationale |
|---|---|
| PlatformCop | Platform runtime behaviour: JIT loading, SQL roundtrips, runtime errors |
| Severity Warning, category Performance | Always slower and sometimes a runtime error: an actionable anti-pattern |
| JIT-load triggers are Insert, Delete, Rename, TransferFields, Copy; Modify, ModifyAll, DeleteAll, Init and `:=` are excluded | MS Docs list exactly "inserts, deletes, renames, field transfers, or copies to temporary records". Modify writes back only changed fields, ModifyAll/DeleteAll are set-based, Init is initialization-only, and `:=` copies the in-memory buffer without touching SQL (confirmed against the decompiled CodeCop Rule0242, which visits assignment RHS only for field access) |
| Full-field operations count only after a partial read (a read while `HasLoadFields` is true) | `SetLoadFields` affects only the next read; writes before it or between it and the next read use the full buffer already loaded, so `Get(); SetLoadFields(); Delete();` is fine while `SetLoadFields(); Get(); Delete();` JIT-loads |
| A read in an `if` condition counts for both branches and for the code after the `if`; there is no found/not-found distinction | The condition always runs. The empty buffer of the not-found branch of `if not Rec.Get() then Rec.Insert()` needs no special case, because writes inside branches are not recorded at all (next row, [#264](https://github.com/ALCops/Analyzers/issues/264)) |
| Full-field operations inside conditional branches (`if`/`case`/`while`/`for`/`foreach` bodies) are not recorded; `repeat-until` bodies are | Find-or-create (`if not FindFirst() then Insert()`), boolean-result and conditional-delete patterns would otherwise be noise; `repeat-until` always executes once, so the JIT load is guaranteed. Accepts false negatives inside branches for zero false positives ([#264](https://github.com/ALCops/Analyzers/issues/264)) |
| After a branch, a partial read on any path counts for a later write | The write JIT-loads on that path. How each flag merges is in the `HasLoadFields` row below |
| Report at each `SetLoadFields`/`AddLoadFields`/`SetBaseLoadFields` call, naming the operations; each location is charged with the JIT-load writes that followed it on the path | Where the developer makes the change. Findings are recorded at the write, per location, so a load-fields call that no write follows is never reported, and a write is attributed only to the load-fields calls that preceded it |
| `SetLoadFields()` without arguments resets the flow state; findings already recorded at a write survive | No-argument `SetLoadFields` cancels partial records entirely; the next read loads all fields. Findings are recorded at the write, not at the end of the walk, so the reset cannot erase them |
| Mutually exclusive with PC0030 on the same variable | Full-field operations suppress PC0030 and are the trigger for PC0031, so a variable never gets both suggestions |
| Flow-sensitive forward dataflow with fork/merge at `if`/`case`/`while`/`for`/`foreach`; `while`/`for`/`foreach` merge the pre-loop state with the post-body state, `repeat-until` uses the post-body state directly | Positional flags gave wrong answers when `SetLoadFields`, `Clear` or the read sat in one branch only; a `repeat` body always runs once |
| `HasLoadFields` merges with AND, `HasPartialRead` and the load-fields locations with OR (union); writes take no part in merges because they are recorded at branch depth 0 only | If any path lacks `SetLoadFields`, the read may load all fields; a partial read on any path can reach a later write, so a hand-off in one branch does not clear the other path's partial read |
| `Clear(var)` and `var.Reset()`, and for a `RecordRef` also `Open`, `Close`, `GetTable`, an assignment to the variable and its use as a `foreach` variable, reset the flow state; findings already recorded at a write survive | `Clear` and `Reset` reinitialize the partial-records state of the variable. The `RecordRef` operations make it refer to another table instance; an assignment to a `Record` only copies the buffer and does not reset. Findings are recorded at the write, not at the end of the walk, so the reset cannot erase them |
| Hand-offs that can change the instance's partial state reset it: `var` arguments to user procedures and event publishers, any built-in that takes the variable as an argument, including ones that only read it (`CopyFilters`, `GetTable`), and non-built-in methods on the record; by-value `Record` arguments do not reset, by-value `RecordRef` arguments and a `RecordRef` assigned to another variable do | The callee may call `SetLoadFields()`, `Reset` or a full read on the caller's instance, and a false positive is worse than a missed finding. The set of reference-passing built-ins is not enumerable with certainty, and a missed finding is cheaper than a false positive. A by-value `Record` argument is a copy with its own load selection and cannot change the caller's instance ([MS Docs: Using Partial Records](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-partial-records), "Iterating over records"). Findings are recorded at the write, so a `var` publisher raised after it (`Delete(); OnAfterDelete(MyTable)`) keeps the report. A `RecordRef` assigned or passed by value refers to the same table instance ([MS Docs: RecordRef data type](https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/methods-auto/recordref/recordref-data-type)), so the callee, or any later use of the other variable, can reset it. The source is handed off at the assignment, whether or not the alias is used, because following the alias needs alias tracking |
| Every read kind (`Find*`, `Get`, `GetBySystemId`) marks a partial read; the set is the analyzer's own `ReadMethods`, not PC0030's loop-entry set | Any read after `SetLoadFields` leaves a partial buffer, whether or not a loop follows |
| `RecordRef` variables are included, without temporary/table-type checks | The opened table is not statically determinable; `RecordRef.SetLoadFields` followed by a JIT-load operation is the same anti-pattern |
| Single pass over loops, no fixed-point iteration | Acceptable approximation; fixed-point adds complexity for rare edge cases |
| Local variables only; receivers and arguments must bind to a `SymbolKind.LocalVariable` before the name-keyed map is consulted | `this.<Global>` and `this.<DataItem>` reach an object-scope symbol that may share a local's name, and a bare identifier can be a field with that name (inside `with X do`, or as a field argument, see SDK facts), so uses are matched by binding, never by identifier text. The synthesized `OnRun` `Rec` of a `TableNo` codeunit is a `LocalVariable` too |
| Version gate `Spring2021OrGreater` (runtime 6.0, BC17); full netstandard2.1 support (`LoadFieldsInfo` has the `#if NETSTANDARD2_1` struct twin) | `SetLoadFields` was introduced with runtime 6.0; same gate as PC0030 |

### Receiver-form verdicts

"ok" and "fixed" both mean the form is handled and the named fixture pins it: the diagnostic is reported at the marker (`HasDiagnostic/`) or, where the verdict says "not reported", absent (`NoDiagnostic/`), and in the code fix columns the statement is removed (`HasFix/`). "By design" means the rule does not report the form, or the fix is not offered, pinned by a `NoDiagnostic/` or `NoFix/` fixture. "Known limitation" is an unreported true positive, pinned the same way. "n/a" means the form does not compile, or no diagnostic exists to fix. `PartialDelete` prefixes every analyzer fixture unless the full name is given.

| Form and context | Analyzer | Fixture | Code fix | Fixture |
|---|---|---|---|---|
| Local record variable in a codeunit | ok | `SetLoadFieldsThenDelete` (full name) | ok | `RemoveSetLoadFields` |
| Local `RecordRef` variable | ok | `RecordRefVariable` | see Not pinned | |
| Local `RecordRef` reopened or repointed between the partial read and the write | fixed: not reported | `RecordRefReopened`, `RecordRefOpened`, `RecordRefClosed`, `RecordRefGetTable`, `RecordRefAssigned`, `RecordRefForeachVariable` (`NoDiagnostic/`); still reported: `RecordRefSetLoadFieldsAfterReopen`, `RecordRefReopenedAfterDelete`, `RecordRefForeachOtherVariable` | n/a | |
| Local `RecordRef` assigned to another variable between the partial read and the write | fixed: a hand-off, not reported | `RecordRefAliasReset`, `RecordRefVariantAliasReset`, `RecordRefAssignedToOther` (`NoDiagnostic/`); still reported: `RecordRefAssignedToOtherAfterDelete` | n/a | |
| Local `Record` assigned from another record between the partial read and the write | ok | `RecordAssigned` | see Not pinned | |
| Local variable in a table, tableextension | ok | `NamedVariableInTable`, `NamedVariableInTableExtension` | see Not pinned | |
| Local variable in a page, pageextension, request page | ok | `NamedVariableInPage`, `NamedVariableInPageExtension`, `NamedVariableInRequestPage` | see Not pinned | |
| Local variable in a data item trigger, report and reportextension | ok | `NamedVariableInDataItem`, `NamedVariableInReportExtensionDataItem` | see Not pinned | |
| Local variable in an xmlport element trigger | ok | `NamedVariableInXmlPortElement` | see Not pinned | |
| Namespaced fully qualified variable | ok | `NamespacedNamedVariable` | see Not pinned | |
| Bare call in a `with` block on a local variable | ok | `WithBlockBare` | ok in a `begin..end` body; by design no fix when the call is the single statement of the `with` | `WithBlockBare`; `SingleStatementOfWithBlock` (`NoFix/`) |
| `Rec` in a `TableNo` codeunit `OnRun` | ok | `OnRunRec` | ok | `OnRunRec` |
| Bare call in a `TableNo` codeunit `OnRun` | ok | `OnRunRecBare` | ok | `OnRunRecBare`, `OnRunRecBareWithoutSemicolonInBlock`, `OnRunRecBareTwoDocuments` (`HasFixAll/`) |
| Bare call without parentheses in `OnRun` (`SetBaseLoadFields;`, `Delete;`) | ok | `OnRunRecBareWithoutParentheses` | ok | `OnRunRecBareWithoutParentheses` |
| `Rec` and bare calls mixed in `OnRun` | ok | `OnRunRecMixedForms` | ok | `OnRunRecBareAdjacentCalls` (`HasFixAll/`) |
| `Rec` and bare call in `OnRun`, fully qualified `TableNo` | ok | `OnRunRecNamespaced`, `OnRunRecBareNamespaced` | ok (`Rec`) | `OnRunRecNamespaced` |
| Bare `Reset` in `OnRun`, with and without parentheses | ok: not reported | `OnRunRecBareReset`, `OnRunRecBareResetWithoutParentheses` | n/a | |
| Bare table procedure in `OnRun`, called and in property syntax | ok: not reported | `OnRunRecBareTableProcedure`, `OnRunRecBareSetterPropertySyntax` | n/a | |
| `Rec` passed by `var` between bare calls in `OnRun` | ok: not reported | `OnRunRecBarePassed` | n/a | |
| Bare `Modify` in `OnRun` | ok: not reported | `OnRunRecBareModify` | n/a | |
| Field that shares the local's name, in a `with` block | fixed: not a use of the local | `WithBlockFieldNamedLikeLocal`; the local itself passed in the block: `WithBlockLocalPassed` (`NoDiagnostic/`) | see Not pinned | |
| Field argument that shares the local's name | fixed: not a use of the local | `FieldNamedLikeLocalInLoadFields`, `FieldNamedLikeLocalInFilter`, `OnRunFieldNamedLikeLocalPassed` | see Not pinned | |
| Parenthesized argument, `GetTable((MyRecord))` or a by-value `RecordRef` | fixed: a hand-off, not reported | `ParenthesizedGetTableArgument`, `ParenthesizedRecordRefArgument` | n/a | |
| Parenthesized argument to a `var` parameter, `Clear` or `Codeunit.Run` | n/a (AL0130) | | n/a | |
| `Rec`, bare self, `this` in a table | by design | `RecSelf`, `BareSelf`, `ThisSelf` | n/a | |
| `Rec`, bare self, `this` in a tableextension | by design | `RecSelfInTableExtension`, `BareSelfInTableExtension`, `ThisSelfInTableExtension` | n/a | |
| `Rec`, bare call, `this.Rec` on a page | by design | `PageRec`, `PageRecBare`, `PageRecBareBesideLocalNamedRec`, `PageThisRec` | n/a | |
| `Rec`, bare call on a pageextension | by design | `PageExtensionRec`, `PageExtensionRecBare` | n/a | |
| `this.Rec` on a pageextension | n/a (AL0847) | | n/a | |
| `Rec`, bare call, `this.Rec` on a report request page | by design | `RequestPageRec`, `RequestPageRecBare`, `RequestPageThisRec` | n/a | |
| `Rec` in the report body, on an xmlport request page | by design | `ReportBodyRec`, `XmlPortRequestPageRec` | n/a | |
| `Rec`, bare call on a reportextension request page | n/a (AL0161, AL0118) | | n/a | |
| Data item, named and bare | by design | `DataItemNamed`, `DataItemBare`, `DataItemBareBesideLocalNamedLikeDataItem` | n/a | |
| Data item added by a reportextension, named and bare | by design | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBare` | n/a | |
| Query data item | n/a (a query has no data item triggers) | | n/a | |
| Xmlport table element, named | by design | `XmlPortElement` | n/a | |
| Xmlport table element, bare call | n/a (AL0118) | | n/a | |
| Global variable, `this.<Global>`, parameter | by design | `GlobalVariable`, `ThisGlobalVariable`, `ParameterVariable` | n/a | |
| Element of a local record array | known limitation | `ArrayElement` | n/a | |

Bare calls in `OnRun` reset the load state and hand the record off like named ones, and a bare `Modify` is no JIT-load trigger either.

**Not pinned:**

- Analyzer: a local variable in a reportextension or xmlport request page trigger.
- Code fix: a local variable outside a codeunit, a `RecordRef`, a namespaced variable or bare call, and the field-named-like-the-local shapes. The fix removes the reported statement and does not look at the receiver or the containing object.

## Deliberate non-reports

- `Rec`, `this` and bare self forms inside tables, tableextensions, pages, pageextensions and request pages, data items and xmlport table elements: object-scope records, never in the local map. The `Rec` of a `TableNo` codeunit `OnRun` is a local and is reported.
- Modify, ModifyAll, DeleteAll, Init and `:=` after a partial read: none of them needs all fields loaded.
- Full-field operations that precede the first partial read, or sit between `SetLoadFields` and the next read.
- Full-field operations inside conditional branches, including the not-found branch of `if not Rec.Get() then Insert()`.
- Globals and parameters whose load state, read and write all sit in one body: no occurrence in the Base Application (0 same-body global hits, about one parameter hit in 1,663 load-fields call sites), not worth the extra bail-out on same-object calls a global would need.
- Globals across procedures: whether a write JIT-loads depends on which procedure ran first on the instance and on the instance's lifetime (single-instance codeunits, pages, test codeunits), which is invisible statically.
- Parameters whose partial state comes from the caller: the caller is unknown; 1,554 Base Application helpers take a `var` record and write it without reading it first, so reporting them would be noise.
- Flows through other procedures: a dependency procedure symbol has no body (`ReferenceMethodSymbol.DeclaringSyntaxReference` is null) and same-app callees would cost a body bind per call site on every editor pass; the Base Application has one such flow.
- Event subscribers: the publisher's load state is invisible to the subscriber, and the publishers raised with a partial record are deliberate extension points; the subscriber-side remedy is `AddLoadFields`.

## Known issues

- Genuine JIT-load problems inside conditional branches are false negatives by design; straight-line and `repeat-until` cases are still caught.
- A hand-off that only reads the record (a `var` helper that deletes without resetting) suppresses the finding: accepted false negative.
- A built-in that only reads the variable (`Other.CopyFilters(MyTable)`) between the partial read and the write suppresses the finding: accepted false negative.
- A `RecordRef` assigned to another variable that is never used (`Other := RecRef; RecRef.Delete();`) suppresses the finding: accepted false negative.
- A `RecordRef` alias made before the partial read (`Other := RecRef; RecRef.SetLoadFields(2); RecRef.FindFirst(); Reload(Other); RecRef.Delete();`) is not followed, so the write is still reported: a false positive, not pinned.
- A `RecordRef` used as a `foreach` variable is reset even when the collection can be empty, in which case it still refers to the partially loaded record: accepted false negative.
- Whether assigning a `Record` (`MyRecord := OtherRecord`) also copies or resets the load-field selection at runtime is unverified. The rule assumes that only the buffer is copied and keeps reporting a later write (`RecordAssigned`), so if the assignment does replace the selection, the rule errs towards a false positive.
- A write on an element of a local record array (`MyRecords[1].Delete()`) is not reported: the receiver is an array element access without a symbol, and pairing it with its read would need the identity of the index expression.
- A hand-off or call inside a conditional, `is` or `as` expression (`Flag ? Reload(MyRecord) : true`) is not seen, because the SDK `OperationWalker` does not descend into those kinds. A record reloaded there is still reported: a false positive, not pinned.

## SDK facts

- A record built-in with a field parameter (`SetLoadFields`, `SetRange`) binds a bare identifier argument as a member of the receiver, whatever local shares the name, so in `Item.SetRange(Item)` the argument is the field `Item`, not the local (`Binder.BindMemberArgument`, present from the 12.0 floor, fixtures `FieldNamedLikeLocalInLoadFields` and `FieldNamedLikeLocalInFilter`).
- `RecordRef` is a legal `List` element type from runtime 16.0 (`NavTypeExtensions.IsValidComplexTypeAsGenericTypeArgument`), and `foreach` accepts it as iteration variable. `Record` and `Variant` are not legal element types (AL0408).
- A bare call inside `with X do` binds with `X` as its `Instance`, so a local `X` is tracked there like a named receiver.

## Test notes

- Gates (`SkipTestIfVersionIsTooLow`): `this` fixtures 14.0; fixtures that extend a table, page or report of the same file 13.0; `foreach` over a `List of [RecordRef]` 16.0.
- The `HasFix` and `NoFix` tests assert the diagnostic at the markers first, because `TestCodeFix` and `NoCodeFix` create it when the analyzer does not report it.

## CodeFix: PartialRecordsCauseJitLoadCodeFixProvider

| Decision | Rationale |
|---|---|
| Remove the whole `ExpressionStatementSyntax` containing the load-fields call | Without partial records, full-field operations work normally; simple and safe |
| No fix when the call is part of a larger expression (`if SetLoadFields(...) then`, `Check(SetLoadFields(...))`) | Its result is used; removing the enclosing statement would delete the other call too |
| No fix when the statement is the single statement of an `if`/`else` branch, case line, loop body, `with` body or `asserterror` (Common `IsInStatementList`) | It is a required child: removing it needs a rewrite of the parent |
| No fix when a directive sits between the first and last token of the statement (Common `CanBeRemoved`); directives on the lines above and below stay | One inside the statement would be deleted with it. The others lie outside the deleted text, so a `#pragma` or `#region` pair stays balanced; an `#if` block can end up empty |
| Remove the statement's line, including a trailing same-line comment; comments and blank lines above stay (Common `RemoveStatementsAsync`) | General convention, see "Removing a statement" in `.claude/rules/codefix-development.md` |
| Fix All removes every call in one edit (Common `RemoveStatementsFixAllProvider`) | Whether a line goes depends on the other calls on it (`HasFixAll/OnlyRemovableCallsOnLine`), which separate fixes cannot see |
