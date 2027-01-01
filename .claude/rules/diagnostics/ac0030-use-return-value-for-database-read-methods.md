---
paths:
  - "src/ALCops.ApplicationCop/**/UseReturnValueForDatabaseReadMethods*"
  - "src/ALCops.ApplicationCop.Test/Rules/UseReturnValueForDatabaseReadMethods/**"
---

# AC0030: UseReturnValueForDatabaseReadMethods

## Purpose

Flags a single-record read (`Get`, `GetBySystemId`, `Find`, `FindFirst`, `FindLast`) called as a statement, so its Boolean result is discarded. The runtime then raises its generic "record not found" error instead of one the developer controls.

Registers `RegisterOperationAction` on `InvocationExpression`; main type `UseReturnValueForDatabaseReadMethods`.

## Design decisions

| Decision | Rationale |
|---|---|
| The receiver is resolved with `GetReceiverTableType`, with no syntax pre-filter and no `Instance` gate | One resolver covers every receiver form. A non-null `Instance` gate would drop bare calls in tables and tableextensions, where the instance is null. |
| Method set is `RecordMethodClassification.SingleRecordReadMethods`, not `ReadMethods` | `FindSet` belongs to the loop pattern and has different return value semantics (`record-method-classification.md`). |
| Discarded means that the parent of the invocation syntax is an `ExpressionStatement` | A call used as an expression has another parent, so no list of consuming constructs is needed; the exceptions are the assignment-syntax call and `asserterror` (Known issues). A call without parentheses has the same parent, whether it is a member access or a lone identifier. |

### Receiver-form verdicts

Fixtures are in `HasDiagnostic/` unless noted. The tableextension, `OnRun`, page, request page, report, xmlport and namespaced fixtures each call both `Get()` and `FindFirst` without parentheses; the table and plain named-variable fixtures cover one call shape each.

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable, with and without parentheses | ok | `GetMethod`, `GetBySystemIdMethod`, `GetMethodWithoutParentheses`, `FindFirstMethodWithoutParentheses`, `FindMethod`, `FindLastMethod` |
| Named variable, namespaced fully qualified type | ok | `GetNamespacedQualifiedRecordVariable` |
| `Rec` in a table, tableextension | ok | `GetRecSelf`, `GetRecSelfInTableExtension` |
| Bare self in a table, tableextension | ok | `GetBareSelf`, `GetBareSelfInTableExtension` |
| Bare self in a field trigger of a table | ok | `BareSelfInFieldTrigger` |
| Bare self without parentheses (lone identifier) in a table | ok | `FindFirstBareSelfWithoutParentheses` |
| `this` in a table, tableextension | ok | `GetThisSelf`, `GetThisSelfInTableExtension` |
| `Rec` and bare in a `TableNo` codeunit `OnRun` | ok | `GetOnRunRec`, `GetOnRunBareSelf` |
| `this` in a `TableNo` codeunit `OnRun` | n/a: `this` is the codeunit (AL0132) | none |
| `Rec`, bare and `this.Rec` on a page | ok | `GetPageRec`, `GetPageBareSelf`, `GetPageThisRec` |
| `Rec` and bare in a pageextension | ok | `GetPageExtensionRec`, `GetPageExtensionBareSelf` |
| `this.Rec` in a pageextension | n/a: does not compile (AL0847) | none |
| `Rec`, bare and `this.Rec` on a request page | ok | `GetRequestPageRec`, `GetRequestPageBareSelf`, `GetRequestPageThisRec` |
| `Rec` and bare on a reportextension request page | n/a: do not compile (AL0161, AL0118) | none |
| `Rec` and bare in a report trigger and procedure, request page declares a `SourceTable` | ok | `GetReportRec`, `GetReportBareSelf` |
| `Rec` and bare in an xmlport trigger and procedure, request page declares a `SourceTable` | ok | `GetXmlPortRec`, `GetXmlPortBareSelf` |
| `this.Rec` in report or xmlport code outside the request page | n/a: `this` is the report or xmlport, which has no `Rec` member (AL0132) | none |
| Report data item, named and bare | ok | `GetReportDataItemNamed`, `GetReportDataItemBareSelf` |
| Bare in a nested data item | ok | `GetReportNestedDataItemBareSelf` |
| Data item modified in a reportextension, named and bare | ok | `GetReportExtensionDataItemNamed`, `GetReportExtensionDataItemBareSelf` |
| Data item added by a reportextension, named and bare | ok | `GetReportExtensionAddedDataItemNamed`, `GetReportExtensionAddedDataItemBareSelf` |
| Query data item | n/a: a query has no data item triggers | none |
| Xmlport table element, named | ok | `GetXmlPortTableElementNamed` |
| Xmlport table element, bare | n/a: does not compile (AL0118) | none |
| Assignment syntax `Find := '-'`: named, bare self, `this` | known limitation, not reported | `NoDiagnostic/`: `FindAssignmentSyntaxNotReported`, `FindAssignmentSyntaxThisSelfNotReported` |
| Return value consumed: named variable, `Rec`, bare, `this`, data item | by design, silent | `NoDiagnostic/`: `GetMethod`, `GetRecSelfConsumed`, `GetBareSelf`, `GetBareSelfInTableExtension`, `GetThisSelf`, `GetOnRunBareSelf`, `GetPageBareSelf`, `GetReportDataItemBareSelf`, `GetReportDataItemNamedConsumed` |

## Deliberate non-reports

- `FindSet` as a statement (`NoDiagnostic/FindSetStatement`); see Design decisions.
- `IsEmpty` as a statement: the compiler already rejects it (AL0192), so the rule has nothing to add.
- `RecordRef` reads (`NoDiagnostic/RecordRefVariable`): the receiver has no table type, and the rule covers records only.
- Static built-ins with the same name, such as `IsolatedStorage.Get`. Inside a table their null instance looks like bare self, and `GetReceiverTableType` rejects them (`NoDiagnostic/IsolatedStorageGetInTable`).
- User procedures named like a read method (`NoDiagnostic/UserProcedureNamedLikeReadMethod`).
- Obsolete code (`IsObsolete()`).

## Known issues

- False positive ([#810](https://github.com/ALCops/Analyzers/issues/810)): `asserterror Customer.Get('MISSING');` is reported although the read is meant to raise the error, and consuming the result would break the test. The call under `asserterror` is an ordinary `ExpressionStatement` nested in the `AssertErrorStatement`, and the rule looks only at the direct parent. `HasDiagnostic/GetInAssertError` pins this.
- False negative ([#810](https://github.com/ALCops/Analyzers/issues/810)): a read with one argument written as an assignment (`MyTable.Find := '-';`, also `Get` and `GetBySystemId`) discards its result but is not reported. The syntax of that call is the `AssignmentStatementSyntax` itself, so its parent is never an `ExpressionStatement` (`symbol-resolution.md`, Property-style setter calls). The two `NoDiagnostic/FindAssignmentSyntax*NotReported` fixtures pin this.

## SDK facts

- `TableClassTypeSymbol` declares `FindFirst`, `FindSet` and `GetBySystemId` with `returnValueIsOptional: true` and `IsEmpty` without it. `Binder.BindInvocationExpression` raises AL0192 when a statement discards a return value that is not optional (verified against SDK 30.0.47 in `../nav-sdk-source`; `IsEmpty` as a statement is also rejected by SDK 18.0.41).

## Test notes

- `this` fixtures are gated on runtime 14.0.
- Tableextension, pageextension and reportextension fixtures are gated on SDK 13.0: older compilers reject an extension whose target is declared in the same module (AL0334).
