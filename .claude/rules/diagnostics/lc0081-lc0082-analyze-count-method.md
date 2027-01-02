---
paths:
  - "src/ALCops.LinterCop/**/AnalyzeCountMethod*"
  - "src/ALCops.LinterCop.Test/Rules/UseIsEmptyMethodInsteadOfCount/**"
  - "src/ALCops.LinterCop.Test/Rules/UseQueryOrFindWithNextInsteadOfCount/**"
---

# LC0081/LC0082: AnalyzeCountMethod

## Purpose

Flags `Record.Count()` compared with a small literal, where the comparison does not need the full row count. LC0081 (`UseIsEmptyMethodInsteadOfCount`) reports a comparison with `0`, and `Count() < 1` or `1 > Count()`, and suggests `IsEmpty()`. LC0082 (`UseQueryOrFindWithNextInsteadOfCount`) reports every other comparison with `1`, and `Count() < 2` or `2 > Count()`, on a table likely to be large and suggests a query or `Find('-')` with `Next()`.

Registers `RegisterOperationAction` on `InvocationExpression`; one analyzer hosts both ids because they partition the same comparisons.

## Design decisions

| Decision | Rationale |
|---|---|
| Method identified by `BuiltInMethod` kind, name and the `Table` containing class, table through `GetReceiverTableType` | A name match alone also hits `List`, `Dictionary`, `RecordRef` and user procedures named `Count` |
| Literal accepted on either side of the operator | `0 = Rec.Count()` asks the same question; the LC0082 message is normalized to read `Count() <op> <value>` |
| Both ids require a comparison operator | `Count() + 0` and `0 - Count()` need the number itself, so `IsEmpty()` cannot replace them |
| Parentheses around the call are skipped before the comparison is looked up | `(Rec.Count()) = 0` is the same check; only the parentheses between the call and the operator are skipped, so the `Count()` in `(Rec.Count() - 1) = 0` belongs to the subtraction |
| LC0082 only on tables whose name holds the word `Ledger`, `GL`, `G/L`, `Posted`, `Pstd`, `Log`, `Entry` or `Archive`, or whose primary key holds `Entry No.` | On a small table the suggested rewrite costs readability without a measurable gain |
| The keywords match whole words, ignoring case; a word ends at any character that is not a letter and at a change of case inside a PascalCase name | A substring match makes `Catalog` and `Logo` a `Log` and `Global Setup` a `GL`. The change of case keeps names without spaces (`GLAccount`, `VATEntry`, `MyLogLine`) eligible |
| `Count() >= 1` and `1 <= Count()` belong to LC0082 | Classification is by literal, not by meaning: LC0081 claims the literal `1` only for `< 1` and its mirror. Both spellings ask whether records exist, so `IsEmpty()` would answer them too, and on a table that is not eligible for LC0082 they are not reported at all |
| Eligibility reads `PrimaryKey`, not `Keys` | A table without a `keys` section has a synthesized primary key that `Keys` never lists |
| Extension objects covered | The receiver of a tableextension, pageextension or reportextension resolves to the target's table, so eligibility is decided on the target table |

### Receiver-form verdicts

Every fixture name below exists in the test folders of both ids unless the row says otherwise.

| Form | Verdict | Fixture |
|---|---|---|
| Named variable | ok | `RecordCount*` |
| Named variable, namespaced fully qualified type | ok | `CountNamespacedNamedVariable` |
| `Rec`, bare self, `this` in a table | ok | `CountRecSelf`, `CountBareSelf`, `CountThisSelf` |
| Bare self in a field trigger of a table | ok | `BareSelfInFieldTrigger` |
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
| Pageextension whose target page has `SourceTableTemporary` (`Rec`, bare self), request page that has it itself (`Rec`, bare self, `this.Rec`) | known limitation: still reported; only `Rec` is pinned, the other forms bind to the same synthesized `Rec` | `HasDiagnostic/CountPageExtensionSourceTableTemporary`, `HasDiagnostic/CountRequestPageSourceTableTemporary` |
| Table with `TableType = Temporary`: named variable (also namespaced), `Rec`, bare self, `this` in a table and a tableextension, `Rec` and bare self in `OnRun`, on a page and on a pageextension, `this.Rec` on a page | by design silent | `CountTableTypeTemporary*` |
| Parenthesized call: named variable, `Rec` and bare self in a table and a tableextension, `this` in a table, `Rec` in `OnRun` and on a page | ok | `CountParenthesized*` |
| Arithmetic with the literal: named variable, `Rec` and bare self in a table and a tableextension, `this` in a table | by design silent | LC0081: `CountMathOperator*`; LC0082: `RecordCountMathOperator` (named variable only, both ids share the operator check) |
| Keyword as a word of the table name: named variable, `Rec` and bare self, bare self in a tableextension | ok | LC0082 only: `CountKeywordAsWord*` |
| Keyword inside a longer word of the table name, same forms | by design silent | LC0082 only: `CountKeywordInsideWord*` |
| `Rec` and bare self on a table that is not eligible for LC0082 | by design silent | LC0082 only: `CountRecSelfWithoutEntryNo`, `CountBareSelfWithoutEntryNo`, `CountBareSelfWithoutEntryNoInTableExtension` |

## Deliberate non-reports

- Temporary records, by the `temporary` keyword or by `TableType = Temporary` on the table: the count is taken in memory, so there is no SQL round trip to save.
- Inflected keywords in a table name (`Logs`, `Ledgers`, `Archived`) and keywords glued to another word in one case (`changelog`) do not make a table eligible for LC0082: the keyword has to be the whole word.
- `Count` on `List`, `Dictionary` and other non-record types (`CountOnCollections`), and user procedures named `Count`, on a codeunit or as an overload on a table (`CountUserProcedureInCodeunit`, `CountUserProcedureInTable`).
- `RecordRef.Count()` (`CountRecordRef`): the rule covers the `Table` class only. `RecordRef` has an `IsEmpty()` too, so LC0081 could apply, but the table behind it is unknown, which LC0082 needs.

## Known issues

- The compiler types `Rec` on a pageextension and on a request page as a regular record even when `SourceTableTemporary` is set (SDK facts), and the report or xmlport body gets its own `Rec` of the same shape from the request page's table, so both ids still report there, for `Rec.Count()`, bare `Count()` and the request page's `this.Rec.Count()` alike; the body forms take the same path and are not pinned. Resolving it needs the property of the page behind the synthesized `Rec`, which `GetReceiverTableType` does not expose.
- A parenthesized literal (`Rec.Count() = (0)`) is not reported by either id: the other operand must be the literal itself.

## SDK facts

- `PageObjectMembers` passes the page's `SourceTableTemporary` to the synthesized `Rec`; `PageExtensionBaseObjectMembers` and `RequestPageObjectMembers` pass `isTemporary: false`, and so do `ReportObjectMembers` and `XmlPortObjectMembers` for the body's `Rec` built from the request page's table. `ReportDataItemSymbol` and `SourceXmlPortTableElementSymbol` honour `UseTemporary` (verified against SDK 12.0 and 18.0.41 in `../nav-sdk-source`).
- A table can declare its own procedure named `Count`; no shape of it is a compile error (compiled on SDK 12.0, 16.0 and 18.0.41):
  - `Count()` and `Count(): Integer` raise the warning AL0524 ("The base type already defines a method called 'Count' with the same parameter types"). `ObjectMembers.CheckMethod` compares name and parameters (`HasMatchingSignature`), not the return type.
  - `Count(Value: Integer)`, with or without a return value, raises nothing: the parameters differ from the built-in's.
  - The built-in member collision (AL0755, an error AL0754 from the runtime version in `ErrorFacts`) does not apply to `Count`. `ObjectMembers.CheckIfBuiltInMemberIsColliding` compares the metadata name, which for a built-in is `AL` plus its name, so only a procedure named `ALCount` collides.

## Test notes

- `CountUserProcedureInTable` uses the overload `Count(MyParameter: Integer): Integer`, which compiles without a diagnostic on every SDK leg, so it needs no version gate or `InDocumentWithErrors` arrangement. The harness rejects compile errors but not warnings: a parameterless `Count()` would pass with the AL0524 warning unnoticed, and a procedure named `ALCount` fails with AL0754 on SDK 16.0 and later legs.
- `this` and `this.Rec` fixtures are gated on runtime 14.0.
- Tableextension, pageextension and reportextension fixtures are gated on SDK 13.0: older compilers reject an extension whose target is declared in the same module (AL0334).
- The two `SourceTableTemporary` fixtures under `HasDiagnostic` pin a known limitation, not wanted behaviour; move them to `NoDiagnostic` when it is resolved.
