---
paths:
  - "src/ALCops.PlatformCop/**/TemporaryRecordTriggerInvocation*"
  - "src/ALCops.PlatformCop.Test/Rules/TemporaryRecordTriggerInvocation/**"
---

# PC0027: TemporaryRecordTriggerInvocation

## Purpose

Detects trigger-executing calls (`Insert(true)`, `Modify(true)`, `Delete(true)`, `DeleteAll(true)`, `ModifyAll(..., true)`, `Validate`) on temporary records. The trigger code runs as it would for a persisted record, so it can change the database although the record itself is in memory.

Registers `RegisterOperationAction` on `InvocationExpression`; main type `TemporaryRecordTriggerInvocation`.

## Design decisions

| Decision | Rationale |
|---|---|
| The receiver counts as temporary when `IRecordTypeSymbol.Temporary` is set on `Instance.Type`, whatever produced the flag | The compiler sets it for the `temporary` keyword, a page's `SourceTableTemporary` and a data item's or xmlport element's `UseTemporary` alike, so every receiver form of those objects is covered without a check per object kind |
| A null `Instance` is skipped instead of resolved through `GetReceiverTableType` | A null instance is a static built-in or bare self in a table or tableextension, and the own record's type never carries the flag |
| Tables with `TableType = Temporary` are exempt, also when the variable, page or data item is temporary too | Triggers of such a table are written for in-memory data |

### Receiver-form verdicts

Verdicts: **ok** means the form is handled and the named fixture pins it, under `HasDiagnostic` unless the cell says otherwise; **by design** means the rule stays silent on purpose and the named `NoDiagnostic` fixture pins that; **known limitation** means the rule should report but does not, pinned by the named `NoDiagnostic` fixture; **known issue** means a call shape the rule misses for every receiver form, pinned the same way; **n/a** means the form does not exist or does not compile.

| Form | Verdict | Fixture |
|---|---|---|
| Named variable: local, global, parameter | ok | `TempVar`, `RunTriggerGlobalVariable`, `RunTriggerParameter` |
| Global variable through `this` in a codeunit | ok | `RunTriggerThisGlobalVariable` |
| Named variable inside its own table | ok | `RunTriggerNamedVariableInTable` |
| Namespaced, fully qualified `Record` type | ok | `RunTriggerNamespaced` |
| Array element | ok | `RunTriggerArrayElement` |
| Record returned by a procedure | ok | `RunTriggerReturnValue` |
| `Rec`, bare self, `this` in a table | by design | `ValidateRecSelf`, `ValidateBareSelf`, `ValidateThisSelf` |
| `Rec`, bare self, `this` in a tableextension | by design | `RunTriggerRecSelfInTableExtension`, `RunTriggerBareSelfInTableExtension`, `RunTriggerThisSelfInTableExtension` |
| `Rec` and bare self in `trigger OnRun` of a codeunit with `TableNo` | by design | `RunTriggerOnRunRec`, `RunTriggerOnRunBareSelf` |
| `Rec`, `xRec`, bare self, `this.Rec` on a page with `SourceTableTemporary` | ok | `RunTriggerPageRec`, `RunTriggerPageXRec`, `RunTriggerPageBareSelf`, `RunTriggerPageThisRec` |
| `Rec` and bare self on a page without `SourceTableTemporary` | by design | `RunTriggerRegularPageRec`, `RunTriggerRegularPageBareSelf` |
| `Rec` on a page with `SourceTableTemporary` over a `TableType = Temporary` table | by design | `RunTriggerPageRecOfTemporaryTable` |
| `Rec` and bare self on a pageextension whose target page has `SourceTableTemporary` | known limitation; `this.Rec` is n/a (AL0847) | `RunTriggerPageExtensionRec`, `RunTriggerPageExtensionBareSelf` |
| Named variable on a pageextension | ok | `RunTriggerPageExtensionNamedVariable` |
| `Rec`, bare self, `this.Rec` on a report request page with `SourceTableTemporary` | known limitation | `RunTriggerRequestPageRec`, `RunTriggerRequestPageBareSelf`, `RunTriggerRequestPageThisRec` |
| `Rec` on an xmlport request page with `SourceTableTemporary` | known limitation | `RunTriggerXmlPortRequestPageRec` |
| Report body using the `Rec` of such a request page | known limitation | `RunTriggerReportBodyRequestPageRec` |
| Named variable on a reportextension request page | ok; `Rec` and bare self are n/a (AL0161, AL0118) | `RunTriggerReportExtensionRequestPageNamedVariable` |
| Report data item with `UseTemporary`, named and bare | ok | `RunTriggerReportDataItemNamed`, `RunTriggerReportDataItemBareSelf` |
| Report data item without `UseTemporary`, named and bare | by design | `RunTriggerRegularReportDataItemNamed`, `RunTriggerRegularReportDataItemBareSelf` |
| Bare self in a nested data item | ok, the innermost data item decides | `RunTriggerReportDataItemNestedBareSelf` (under `HasDiagnostic` and `NoDiagnostic`) |
| Target report's data item with `UseTemporary` in a reportextension, named and bare | ok | `RunTriggerReportExtensionDataItemNamed`, `RunTriggerReportExtensionDataItemBareSelf` |
| Data item with `UseTemporary` added by a reportextension, named | ok | `RunTriggerReportExtensionAddedDataItem` |
| Xmlport table element with `UseTemporary`, named | ok; a bare call is n/a (AL0118) | `RunTriggerXmlPortElementNamed` |
| Xmlport table element without `UseTemporary`, named | by design | `RunTriggerRegularXmlPortElementNamed` |
| `Insert(true, true)` (with `InsertWithSystemId`), any receiver form | known issue, not reported (Known issues) | `RunTriggerInsertWithSystemId` |
| Query data item | n/a, a query data item has no triggers | |
| Assignment syntax (`TempMyTable.Insert := true`) | n/a, does not compile (AL0129) | |

Not pinned, same path as a pinned form:

- Bare self and `this.Rec` on an xmlport request page: as on the report request page.
- Bare self in a report body, and `Rec` or bare self in an xmlport body, over the request page's `SourceTable`: as `Rec` in the report body.
- Bare self in a data item added by a reportextension: as in a data item of the report itself.

## Deliberate non-reports

- The own record of a table or tableextension (`Rec`, bare, `this`) and the `OnRun` record of a codeunit with `TableNo`. The caller may pass a temporary record, but the type does not say so.
- A `RunTrigger` argument that is not the constant `true`, such as a variable: its value is unknown at compile time.
- Every record of a table with `TableType = Temporary`.

## Known issues

- `Rec` on a pageextension, on a request page, and in the body of the report or xmlport that owns the request page is typed as a regular record even when `SourceTableTemporary = true` (SDK facts), so the rule is silent there. Reporting needs the property of the page behind the synthesized `Rec`, which `GetReceiverTableType` does not expose.
- `Insert(true, InsertWithSystemId)` is not reported: `RunTrigger` is read only from calls with exactly one argument (three for `ModifyAll`). Pinned by `NoDiagnostic/RunTriggerInsertWithSystemId`. The same check skips the `ModifyAll` overloads that set several fields, which is not pinned: SDK 18.0 rejects such a call (AL0126).

## SDK facts

- `PageObjectMembers` passes the page's `SourceTableTemporary` to the synthesized `Rec` and `xRec`; `ReportDataItemSymbol` and `SourceXmlPortTableElementSymbol` pass `UseTemporary`. `PageExtensionBaseObjectMembers`, `RequestPageObjectMembers`, `ReportObjectMembers`, `XmlPortObjectMembers`, `TableObjectMembers`, `TableExtensionObjectMembers` and `SourceMethodOrTriggerSymbol` (the `OnRun` record) pass `isTemporary: false` (verified against SDK 30.0 in `../nav-sdk-source`; the page, data item, xmlport and `OnRun` sites also against 12.0).

## Test notes

- Fixtures that extend a table, page or report declared in the same file are gated on runtime 13.0, and fixtures that use `this` (including `this.Rec`) on 14.0.
- The known-limitation and known-issue fixtures live under `NoDiagnostic` and do not describe wanted behaviour; move them to `HasDiagnostic` when the gap is resolved.
