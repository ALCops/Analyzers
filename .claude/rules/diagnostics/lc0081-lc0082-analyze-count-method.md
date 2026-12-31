---
paths:
  - "src/ALCops.LinterCop/**/AnalyzeCountMethod*"
  - "src/ALCops.LinterCop.Test/Rules/UseIsEmptyMethodInsteadOfCount/**"
  - "src/ALCops.LinterCop.Test/Rules/UseQueryOrFindWithNextInsteadOfCount/**"
---

# LC0081/LC0082: AnalyzeCountMethod

## Purpose

Flags `Record.Count()` compared with a small literal, where the comparison does not need the full row count. LC0081 (`UseIsEmptyMethodInsteadOfCount`) reports a comparison that only asks whether records exist and suggests `IsEmpty()`. LC0082 (`UseQueryOrFindWithNextInsteadOfCount`) reports a comparison that asks for "exactly one" or "more than one" on a table likely to be large and suggests a query or `Find('-')` with `Next()`.

Registers `RegisterOperationAction` on `InvocationExpression`; one analyzer hosts both ids because they partition the same comparisons.

## Design decisions

| Decision | Rationale |
|---|---|
| Method identified by `BuiltInMethod` kind, name and the `Table` containing class, table through `GetReceiverTableType` | A name match alone also hits `List`, `Dictionary`, `RecordRef` and user procedures named `Count` |
| Literal accepted on either side of the operator | `0 = Rec.Count()` asks the same question; the LC0082 message is normalized to read `Count() <op> <value>` |
| LC0082 only on tables whose name contains a ledger, log, entry, archive or posted keyword, or whose primary key holds `Entry No.` | On a small table the suggested rewrite costs readability without a measurable gain |
| Eligibility reads `PrimaryKey`, not `Keys` | A table without a `keys` section has a synthesized primary key that `Keys` never lists |
| Extension objects covered | The receiver of a tableextension, pageextension or reportextension resolves to the target's table, so eligibility is decided on the target table |

### Receiver-form verdicts

Every fixture name below exists in the test folders of both ids unless the row says otherwise.

| Form | Verdict | Fixture |
|---|---|---|
| Named variable | ok | `RecordCount*` |
| Named variable, namespaced fully qualified type | ok | `CountNamespacedNamedVariable` |
| `Rec`, bare self, `this` in a table | ok | `CountRecSelf`, `CountBareSelf`, `CountThisSelf` |
| `Rec`, bare self, `this` in a tableextension | ok | `CountRecSelfInTableExtension`, `CountBareSelfInTableExtension`, `CountThisSelfInTableExtension` |
| `Rec` and bare self in `trigger OnRun` of a codeunit with `TableNo` | ok; `this` is the codeunit there | `CountOnRunRec`, `CountOnRunBareSelf` |
| `Rec`, bare self, `this.Rec` on a page | ok | `CountPageRec`, `CountPageBareSelf`, `CountPageThisRec` |
| `Rec` and bare self on a pageextension | ok; `this.Rec` does not compile (AL0847) | `CountPageExtensionRec`, `CountPageExtensionBareSelf` |
| `Rec`, bare self, `this.Rec` on a report request page | ok | `CountRequestPageRec`, `CountRequestPageBareSelf`, `CountRequestPageThisRec` |
| Xmlport request page, and the report or xmlport body using the request page's `Rec` | same path, not pinned | |
| Report data item trigger, named and bare | ok | `CountReportDataItemNamed`, `CountReportDataItemBareSelf` |
| Reportextension trigger on a data item of the target, named and bare | ok | `CountReportExtensionDataItemNamed`, `CountReportExtensionDataItemBareSelf` |
| Reportextension request page | n/a for `Rec` and bare (AL0161, AL0118); a named variable takes the named variable path | |
| Query data item | n/a, a query data item has no triggers | |
| Xmlport table element, named | ok; bare does not compile (AL0118) | `CountXmlPortElementNamed` |
| `Count` without parentheses, member and bare | ok | `CountWithoutParenthesesNamedVariable`, `CountWithoutParenthesesBareSelf` |
| Literal on the left, `Rec` and bare | ok | `CountLiteralOnLeftRecSelf`, `CountLiteralOnLeftBareSelf` |
| `Rec` and bare self on a page with `SourceTableTemporary` | by design silent | `CountPageSourceTableTemporaryRec`, `CountPageSourceTableTemporaryBareSelf` |
| Data item or xmlport element with `UseTemporary` | by design silent | `CountReportDataItemUseTemporaryNamed`, `CountReportDataItemUseTemporaryBareSelf`, `CountXmlPortElementUseTemporary` |
| `Rec` on a pageextension whose target page, or on a request page that itself, has `SourceTableTemporary` | known limitation: still reported | `HasDiagnostic/CountPageExtensionSourceTableTemporary`, `HasDiagnostic/CountRequestPageSourceTableTemporary` |
| `Rec` and bare self on a table that is not eligible for LC0082 | by design silent | LC0082 only: `CountRecSelfWithoutEntryNo`, `CountBareSelfWithoutEntryNo`, `CountBareSelfWithoutEntryNoInTableExtension` |

## Deliberate non-reports

- Temporary records: the count is taken in memory, so there is no SQL round trip to save.
- `Count` on `List`, `Dictionary` and other non-record types (`CountOnCollections`), and user procedures named `Count`, on a codeunit or as an overload on a table (`CountUserProcedureInCodeunit`, `CountUserProcedureInTable`).
- `RecordRef.Count()` (`CountRecordRef`): the rule covers the `Table` class only. `RecordRef` has an `IsEmpty()` too, so LC0081 could apply, but the table behind it is unknown, which LC0082 needs.

## Known issues

- The compiler types `Rec` on a pageextension and on a request page as a regular record even when `SourceTableTemporary` is set (SDK facts), so both ids still report there. Resolving it needs the property of the page behind the synthesized `Rec`, which `GetReceiverTableType` does not expose.
- A record of a table with `TableType = Temporary` is reported unless the variable is also declared `temporary`: the exemption reads `IRecordTypeSymbol.Temporary` only. This holds for every receiver form.
- LC0081 does not check that the operator is a comparison, so arithmetic with a literal zero (`0 - Rec.Count()`) is reported; LC0082 does check it.
- A parenthesized call (`(Rec.Count()) = 0`) is not reported, because the direct syntax parent must be the binary expression.

## SDK facts

- `PageObjectMembers` passes the page's `SourceTableTemporary` to the synthesized `Rec`; `PageExtensionBaseObjectMembers` and `RequestPageObjectMembers` pass `isTemporary: false`. `ReportDataItemSymbol` and `SourceXmlPortTableElementSymbol` honour `UseTemporary` (verified against SDK 12.0 and 18.0.41 in `../nav-sdk-source`).

## Test notes

- `this` and `this.Rec` fixtures are gated on runtime 14.0.
- Tableextension, pageextension and reportextension fixtures are gated on SDK 13.0: older compilers reject an extension whose target is declared in the same module (AL0334).
- The two `SourceTableTemporary` fixtures under `HasDiagnostic` pin a known limitation, not wanted behaviour; move them to `NoDiagnostic` when it is resolved.
