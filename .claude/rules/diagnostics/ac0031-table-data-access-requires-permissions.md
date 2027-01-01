---
paths:
  - "src/ALCops.ApplicationCop/**/TableDataAccessRequiresPermissions*"
  - "src/ALCops.ApplicationCop.Test/Rules/TableDataAccessRequiresPermissions/**"
---

# AC0031: Table Data Access Requires Permissions

## Purpose

Detects table data access (reads, inserts, modifies, deletes) that is not covered by any declared permission source. Reports an Info-level diagnostic so developers add the `Permissions` property to the containing object.

Registers `RegisterOperationAction` on `InvocationExpression` and `RegisterSymbolAction` on `ReportDataItem`, `QueryDataItem` and `XmlPortNode`; main type `TableDataAccessRequiresPermissions`, with detection and coverage resolution shared in `ALCops.Common/Permissions` (`RequiredPermissionDetector`, `PermissionResolver`).

## Design decisions

| Decision | Rationale |
|---|---|
| `DatabaseOperation` is a simple enum, not `[Flags]` | Each method call maps to exactly one operation; matches the AppSourceCop pattern. |
| Namespace-aware table matching is primary, object ID matching secondary | Namespaces are the modern AL convention; IDs keep pre-namespace code working. |
| The `[InherentPermissions]` attribute is parsed by splitting its syntax text | The attribute's syntax is well-defined; semantic analysis would add complexity for no gain. |
| `Next` counts as a Read ([#466](https://github.com/ALCops/Analyzers/issues/466)) | `Next()` fetches the next row in the object that calls it, and permissions do not flow through the call stack, so `repeat ... until Rec.Next() = 0` needs `r` even when another object positioned the set with `FindSet`. No repeat/until shape analysis: a stand-alone `Next()` / `Next(-1)` counts the same. |
| `DeleteAll` and `ModifyAll` need Read in addition to Delete and Modify ([#574](https://github.com/ALCops/Analyzers/issues/574)) | A runtime probe on a BC sandbox, with only indirect `rimd` on the table and each scenario codeunit's `Permissions` as the sole grant: `Insert` with `i`, `Delete(false/true)` with `d` and `Modify(false/true)` with `m` all succeed, also on a record never read or read by another object; `DeleteAll(false/true)` with `d` and `ModifyAll(false/true)` with `m` fail with a Read permission error, filtered or not, and `rd` / `rm` succeed. `MethodOperationMap.ImpliesRead` flags the two methods and `RequiredPermissionDetector.TryGetImpliedRead` builds the extra Read; each rule adds it next to the primary permission. Base App objects such as codeunit 382 `BankAccStmtLines-Delete` (`d` + `DeleteAll`) therefore report. |
| `DataTransfer` executors require permissions: `CopyFields` needs `r` on the source and `m` on the destination, `CopyRows` needs `r` and `i` ([#465](https://github.com/ALCops/Analyzers/issues/465)) | The tables come from the `SetTables(Database::X, Database::Y)` call that reaches the executor in flow order within the same method or trigger body (a later `SetTables` replaces an earlier one; branches merge as a union; loop bodies are visited twice so a back-edge `SetTables` is seen). The flow walk is `DataTransferTableResolver`, shared with AC0032 through `RequiredPermissionDetector.TryGetFromDataTransfer` so the two rules stay symmetric; the AC0032 doc holds the pairing details. |
| `DataTransfer` detection lives in a separate `DataTransferOperations` set, not `MethodOperationMap` | `MethodOperationMap` is keyed on record receivers; see the AC0032 doc. |
| Diagnostics anchor on the executor, not on `SetTables` | The executor performs the database work and is where a developer looks; it also keeps every permission one transfer needs on a single location, which the CodeFix merges into one `Permissions` entry. |
| An object-level `AccessByPermission = tabledata X = <mask>` on a page or report covers the chars in its mask for table X (case-insensitive); the `table X = X` execute form and other tables are not covered | The property grants nothing at runtime: it hides the object from users who lack the mask, so an object that declares it is built for users who hold that permission themselves and does not rely on indirect access through the object. The Base App never pairs it with a `Permissions` entry for the same table (report 299 "Delete Invoiced Sales Orders" is the canonical shape), and an Info-level rule must not ask for a redundant declaration next to an explicit one. Only the mask chars count, so `RD` still leaves a `Modify` reported. |

### Receiver-form verdicts

How each way of reaching the record resolves for a record method call, and the fixture that pins it (`HasDiagnostic/` unless noted). The CodeFix edits the containing object and never the call, so its column only says which object is edited.

| Form and context | Verdict | Fixture | CodeFix |
|---|---|---|---|
| Named variable in a codeunit | ok | `ProcedureCalls` | codeunit: `HasFix/AddNewPermissionsProperty` |
| Fully qualified namespaced `Record` type | ok | `NamedVariableNamespaced` | same path, not pinned |
| `Rec` in a table | ok | `RecSelfCallInTable` | same path, not pinned |
| Bare self in a table, with and without parentheses | ok | `BareSelfCallInTable`, `BareSelfCallInTableWithoutParentheses` | table: `HasFix/BareSelfCallInTable` |
| Bare self in a field trigger of a table | ok | `BareSelfInFieldTrigger` | same path, not pinned |
| `this` in a table | ok | `ThisKeywordSelfCallInTable` | table: `HasFix/ThisSelfCallInTable` |
| `Rec`, bare self and `this` in a tableextension | ok | `RecSelfCallInTableExtension`, `BareCallInTableExtension`, `ThisSelfCallInTableExtension` | by design none: `NoFix/BareSelfCallInTableExtension` |
| `Rec` and bare self on a `TableType = Temporary` or `InherentPermissions` table | by design silent | `NoDiagnostic/TableTypeTemporaryRecSelf`, `NoDiagnostic/TableTypeTemporaryBareSelf`, `NoDiagnostic/RecSelfCallWithInherentPermissions`, `NoDiagnostic/BareSelfCallWithInherentPermissions` | n/a |
| `Rec` and bare self (with and without parentheses) in the `OnRun` of a `TableNo` codeunit | ok | `OnRunRec`, `OnRunBareSelf`, `OnRunBareSelfWithoutParentheses` | codeunit: `HasFix/OnRunBareSelf` |
| `this` in a `TableNo` codeunit | n/a: `this` is the codeunit, not a record | none | n/a |
| `Rec`, bare self and `this.Rec` on a page's own `SourceTable` | by design silent (SourceTable exemption) | `NoDiagnostic/PageSourceTable`, `NoDiagnostic/PageBareSelf`, `NoDiagnostic/PageThisRec` | n/a |
| `Rec` and bare self in a pageextension | by design silent (exemption through the target page) | `NoDiagnostic/PageExtensionRec`, `NoDiagnostic/PageExtensionBareSelf` | n/a |
| `this.Rec` in a pageextension | n/a: does not compile (AL0847) | none | n/a |
| Named variable, `Rec`, `this.Rec` and bare self in a report request page | ok; the request page's own `SourceTable` is not exempt | `RequestPageNamedVariable`, `RequestPageRec`, `RequestPageThisRec`, `RequestPageBareSelf`, `RequestPageBareSelfWithoutParentheses`; `NoDiagnostic/RequestPageWithPermissions` | fixed, report: `HasFix/RequestPageRec`, `HasFix/RequestPageBareSelf`, `HasFix/RequestPageExistingPermissions`, `HasFix/ObjectWideRequestPage` |
| Request page with `SourceTableTemporary = true` | known limitation: still reported | `RequestPageSourceTableTemporary` | same path, not pinned |
| `Rec` and bare self in an xmlport request page | ok, as in a report request page | `XmlPortRequestPageRec`, `XmlPortRequestPageBareSelf` | fixed, xmlport: `HasFix/XmlPortRequestPageRec` |
| `Rec` and bare self (with and without parentheses) in a report's own trigger or procedure, when its request page declares a `SourceTable` | ok, not exempt | `ReportRec`, `ReportBareSelf` | report: `HasFix/ReportRec` |
| The same in an xmlport's own trigger or procedure | ok, not exempt | `XmlPortRec`, `XmlPortBareSelf` | same path, not pinned |
| Named variable in a reportextension request page | ok | `ReportExtensionRequestPageNamedVariable` | fixed, none offered: `NoFix/RequestPageInReportExtension` |
| `Rec` and bare self in a reportextension request page | n/a: no `Rec` exists there | none | n/a |
| Report data item, by name and bare (with and without parentheses) | ok | `ReportDataItemNamed`, `ReportDataItemBareSelf`, `ReportDataItemBareSelfWithoutParentheses` | same path, not pinned |
| Data item trigger in a reportextension `modify`, by name and bare (with and without parentheses) | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBareSelf` | by design none (extension object), not pinned |
| Report data item with `UseTemporary`, by name and bare | by design silent | `NoDiagnostic/ReportDataItemUseTemporary` | n/a |
| Query data item | n/a: a query has no data item triggers; the data item itself is reported | `Queries` | same path, not pinned |
| Xmlport table element, by name | ok; silent with `UseTemporary` | `XmlPortTableElementNamed`, `NoDiagnostic/XmlPortUseTemporaryTableElementNamed` | same path, not pinned |
| Xmlport table element, bare | n/a: does not compile (AL0118) | none | n/a |

## Deliberate non-reports

- Accesses covered by any permission source: the page's own `SourceTable` (all CRUD), table-level `InherentPermissions`, a method-level `[InherentPermissions]` attribute, or the object's `Permissions` property.
- Accesses on the table named in the object-level `AccessByPermission = tabledata` mask of a page or report, for the chars in that mask (see Design decisions).
- Test codeunits with `TestPermissions = Disabled`: they intentionally run without permission checks.
- `permissionset` and `permissionsetextension` objects: declaring permissions is their purpose, and skipping them saves work.
- Temporary tables in every form (`temporary` keyword, `TableType = Temporary`, report/xmlport `UseTemporary`; not a request page's `SourceTableTemporary`, see Known issues): per Microsoft docs they never touch the database. Detection is centralized in the `IRecordTypeSymbol.IsTemporary()` / `ITableTypeSymbol.IsTemporary()` extensions. Page `SourceTableTemporary` is already covered by the SourceTable exemption.
- `DataTransfer` executors that cannot be resolved: no `SetTables` reaches the executor on any path, a reaching `SetTables` has a table argument that is not a `Database::X` literal, or the receiver is neither a plain identifier nor `this.<variable>`. Guessing a table would demand a permission the developer cannot verify; AC0032 bails out of the whole object in the mirror case.

## Known issues

- `CalcFields` (FlowField reads) is not traced. The read lands on the CalcFormula *source* table, not the receiver (Microsoft Learn, Security considerations: a user needs read permission on both tables), so adding it to `MethodOperationMap` would charge the wrong table; it needs FlowField source resolution.
- The unresolvable-`DataTransfer` silence means a genuinely missing permission there goes unreported.
- The flow walk lets state flow past `exit`, so an executor can be attributed a table from before an early exit. That is conservative for AC0032 but can make AC0031 ask for a permission the code never needs.
- A request page with `SourceTableTemporary = true` is still reported, both on its own `Rec` and on the `Rec` that the same `SourceTable` gives the report or xmlport body: the compiler types both as regular records (SDK facts), and neither has a `SourceTable` exemption to hide it the way a page does. The CodeFix then adds a `Permissions` entry to the report or xmlport for a table that, going by the property, is never read from or written to in the database (runtime behaviour not verified).
- CodeFix: Fix All (Document and Project scope) adds only one of several missing permissions when their edits overlap in one object. `BatchFixer` computes every fix against the original document and drops the text changes that conflict. This happens when the object has no `Permissions` property (`Rec.FindFirst(); Rec.Modify();` in a request page ends with `= r` instead of `= rm`; reads of two tables end with one entry), when two chars go into the same existing entry (`= d` ends with `= rd` instead of `= rmd`), and when two new entries go to the same position in an existing property (reads of `TableB` and `TableC` next to an existing `TableA` entry add only one of the two). Edits at different positions in an existing property compose. The object-wide action adds everything in one step ([#811](https://github.com/ALCops/Analyzers/issues/811)).
- CodeFix: adding a new `Permissions` property drops the blank line between the properties and the first member.
- CodeFix: a table from another namespace can be written fully qualified in a file that has no namespace declaration ([#660](https://github.com/ALCops/Analyzers/issues/660)).
- `AccessByPermission` coverage is an intent signal, not a runtime guarantee: the mask is OR-evaluated (with `RIMD` the user needs only one of the chars), the gate only applies when the server's UI Elements Removal setting is `LicenseFile` or `LicenseFileAndUserPermissions` (never with `None`), and the object can still be run from code or a `RunObject` action by a user who lacks the mask. Whether an indirect-only permission passes the UI check is unverified. Field-, part- and action-level `AccessByPermission` are not considered.

## SDK facts

- `IRecordTypeSymbol.Temporary` reflects only the `temporary` keyword (`Binder` checks `syntax.Temporary.Kind == TemporaryKeyword`); `TableType = Temporary` must be read from `ITableTypeSymbol.TableType`.
- XmlPort `UseTemporary` makes the node's record `Temporary`, but nodes are not variables, so the check must be made on the node record itself in `GetFromXmlPortNode`.
- `Permissions` and `AccessByPermission` bind through the same `Binder.BindPermissionPropertyValue`, so both values are a `PermissionPropertyValueSyntax` and `ObjectPermissionCovers` reads either. `AccessByPermission` holds a single entry. Outside permission sets the SDK upper-cases the chars, so casing carries no meaning on application objects.
- `AccessByPermission` is registered as an object-level property only for pages and reports (`ObjectParser.GetPageProperties`, `GetReportProperties`); the other registrations are field, action and part properties, which `IApplicationObjectTypeSymbol.GetProperty` does not see. `tabledata X = X` does not compile (AL0195); `table X = X` parses and binds.
- `RequestPageSyntax` and `RequestPageExtensionSyntax` derive from `ObjectSyntax` directly, not from `ApplicationObjectSyntax`, and carry no name.
- A request page's `SourceTable` gives two `Rec` globals: `RequestPageObjectMembers` creates the one its own triggers bind to, and `ReportObjectMembers` / `XmlPortObjectMembers` create the one the report or xmlport body binds to. All three pass `isTemporary: false`, while a page reads `SourceTableTemporary` (`PageObjectMembers`).
- Receiver forms and self-reference symbol shapes: see `receiver-forms.md`.
- The editor host's `CodeFixService` groups every fixable diagnostic by `Location.SourceSpan` and hands each group, ordered by descending severity, to one `CodeFixContext`; `BatchFixAllProvider` builds one context per diagnostic. A provider that reads only `Diagnostics[0]` therefore drops the rest in the lightbulb.
- `CompilationWithAnalyzers.GetAnalyzerSemanticDiagnosticsAsync(model, filterSpan)` returns no diagnostics for an AL compilation, with or without a filter span (observed with the net10.0 SDK); `GetAnalyzerDiagnosticsAsync` over the whole compilation returns them. Its result still contains pragma-suppressed diagnostics, flagged `IsSuppressed` by `DiagnosticFilter`; ruleset-suppressed ones are dropped.

## Test notes

- The `this` fixtures (`this.Rec` on pages and request pages included) are gated on runtime 14.0; the tableextension, pageextension and reportextension fixtures, whose target is declared in the same file, on 13.0.
- The `IntegerTable` test case is commented out.
- The single-file test framework cannot exercise cross-namespace qualified table names in the CodeFix; both objects must sit in one file.
- `HasFixAll` cases hold one missing permission per object, or edits at different positions of an existing property; the overlapping shapes in Known issues have no fixture.

## CodeFix: TableDataAccessRequiresPermissionsCodeFixProvider

| Decision | Rationale |
|---|---|
| Creates `Permissions = tabledata {Table} = {op};` when the property is absent, merges the missing char in canonical `rimd` order when the table is already listed, and otherwise appends or inserts a new entry | Covers every shape of an existing property with one entry per table. |
| Edits the nearest `ApplicationObjectSyntax`, not the nearest `ObjectSyntax` | A request page is an `ObjectSyntax` too but cannot declare `Permissions`; it has no name either, so a fix anchored on it cannot be re-found by `ApplyFix`. The provider therefore anchors on the application object. In a reportextension request page that is the extension, where no fix is offered. |
| Skipped on extension objects | Extensions cannot declare `Permissions`. |
| Table names use C#-like namespace resolution (`PermissionTableNameResolver`): simple name when in the same namespace or imported via `using`, qualified name otherwise | Produces the shortest name that still resolves. |
| Added chars follow the existing casing (`RM` becomes `RIM`), lowercase for new entries | Keeps a list consistent with itself. |
| `ApplyFix` re-finds the object syntax by kind and name in the current tree | `ApplyFixes` applies several chars and tables one after the other on the evolving document, where a captured node reference is stale and gives phantom entries and wrong merges. |
| New entries are inserted at their `PermissionEntryComparer` (FC0004) position, but only when the tabledata group is already in order; otherwise appended | Never introduces a new FC0004 violation while leaving an already unordered list alone. The check is flat, so a `#region`-grouped list whose tabledata entries are not globally ordered gets an append. |
| Multi-line insertion copies an existing separator's trailing trivia onto the new comma via `ReplaceToken` | `SeparatedSyntaxList.Insert()` creates bare separators, and the alternative is the internal `SeparatedSyntaxList` constructor. |
| Inserting at index 0 of a multi-line list re-indents the displaced entry | The first entry sits on the `Permissions =` line with no leading indentation. |
| One quick fix covers every AC0031 diagnostic in the context, merged per table, and applies them one char at a time through `ApplyFix` | The host groups same-span diagnostics into one context, and a `DataTransfer` executor (one per table) or `DeleteAll`/`ModifyAll` (one per char) report several on one span. Reusing `ApplyFix` on the evolving document composes the edits without new merge logic. |
| A single diagnostic keeps the per-table title; several use `TableDataAccessRequiresPermissionsMultipleCodeAction`, listing `Table = chars` | The title says exactly what one click adds. |
| FixAll reuses the same action and equivalence key; no separate FixAll title exists | BatchFixer passes one diagnostic per context, so every FixAll step is the single-diagnostic path, computed on the original document (overlap limitation in Known issues). |
| An object-wide `CodeActionKind.Refactor` action (`TableDataAccessRequiresPermissionsObjectCodeAction`) is registered on every AC0031 diagnostic, with `SupportsFixAll = false` | Adds every missing permission of the containing object in one step. In VS Code it shows in the lightbulb on the diagnostic's line next to the quick fix. |
| The object-wide action re-runs AC0031 through `CompilationWithAnalyzers.GetAnalyzerDiagnosticsAsync` when applied, then keeps the unsuppressed diagnostics in this document inside the object's span | Fixes exactly what the rule reports (pragma suppressions and ruleset included) without duplicating detection. The whole compilation is analyzed because the per-tree API returns nothing (SDK facts); the cost is paid only on apply, never while registering. AC0031 reads no settings or additional files; the project's `AnalyzerOptions` are passed anyway. |
