---
paths:
  - "src/ALCops.PlatformCop/**/AutoCalcFieldsOnlyOnFlowFields*"
  - "src/ALCops.PlatformCop.Test/Rules/AutoCalcFieldsOnlyOnFlowFields/**"
---

# PC0007: AutoCalcFieldsOnlyOnFlowFields

## Purpose

Reports every argument of `Record.SetAutoCalcFields` that is neither a FlowField nor a Blob field. The method accepts only those two; a normal field compiles but fails at runtime.

Registers `RegisterOperationAction` on `InvocationExpression`; each argument is judged on its own, on the bound field symbol.

**References:** [Record.SetAutoCalcFields](https://learn.microsoft.com/dynamics365/business-central/dev-itpro/developer/methods-auto/record/record-setautocalcfields-method)

## Design decisions

| Decision | Rationale |
|---|---|
| The receiver is not inspected; only the arguments are | The compiler requires every argument to be a field of the receiver, so the bound field symbol already identifies the table. The rule needs no receiver resolution, and a null `Instance` (bare self in a table) needs no special case |
| Method identified by `BuiltInMethod` kind, name and the `Table` containing class | A name match alone also hits `RecordRef.SetAutoCalcFields`, whose arguments are field numbers: a normal Integer field that holds such a number is correct there |
| Extension objects covered | Operations are analyzed in every body, and fields added by a tableextension carry their own `FieldClass` |
| No `IsObsolete()` check | The documented behaviour is that obsolete code is reported too |

### Receiver-form verdicts

Every fixture name below exists under both `HasDiagnostic` (a normal field) and `NoDiagnostic` (a FlowField and a Blob field) unless the row says otherwise. Except where noted, a fixture covers the bare argument (`SetAutoCalcFields(MyField)`) and the qualified argument (`SetAutoCalcFields(Rec.MyField)`).

| Form | Verdict | Fixture |
|---|---|---|
| Named variable, qualified argument | ok | `SetAutoCalcFields` |
| Named variable, bare argument | ok | `NamedVariableBareArgument` |
| Named variable, bare argument that is also a field of the calling table | ok, the receiver's field decides | `NamedVariableBareArgumentSameNameInOwnTable` (FlowField only) |
| Named variable, namespaced fully qualified type | ok | `NamespacedNamedVariable` |
| Array element, record returned by a procedure | ok | `ArrayElement`; `HasDiagnostic/ReturnValueBareArgument` |
| `Rec`, bare self, `this` in a table | ok | `RecSelf`, `BareSelf`, `ThisSelf` |
| `Rec`, bare self, `this` in a tableextension, field of the target | ok | `RecSelfInTableExtension`, `BareSelfInTableExtension`, `ThisSelfInTableExtension` |
| `Rec` and bare self in a tableextension, field of the extension | ok; `this."Field"` does not compile (AL0847) | `RecSelfExtensionFieldInTableExtension`, `BareSelfExtensionFieldInTableExtension` |
| `Rec` and bare self in `trigger OnRun` of a codeunit with `TableNo` | ok; `this` is the codeunit there | `OnRunRec`, `OnRunBareSelf` |
| `Rec`, bare self, `this.Rec` on a page | ok | `PageRec`, `PageBareSelf`, `PageThisRec` |
| `Rec` and bare self on a pageextension | ok; `this.Rec` does not compile (AL0847) | `PageExtensionRec`, `PageExtensionBareSelf` |
| `Rec`, bare self, `this.Rec` on a report request page | ok | `RequestPageRec`, `RequestPageBareSelf`, `RequestPageThisRec` |
| `Rec` and bare self on an xmlport request page | ok | `XmlPortRequestPageRec`, `XmlPortRequestPageBareSelf` |
| Report or xmlport body using the request page's `Rec` | ok | `ReportBodyRequestPageRec`, `XmlPortBodyRequestPageRec` |
| Report data item trigger, named and bare | ok | `ReportDataItemNamed`, `ReportDataItemBareSelf` |
| Reportextension trigger on a data item of the target, named and bare | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBareSelf` |
| Named variable on a reportextension request page | ok; `Rec` and bare self do not compile (AL0161, AL0118) | `ReportExtensionRequestPageNamedVariable` |
| Query data item | n/a, a query data item has no triggers | |
| Xmlport table element, named | ok; a bare call does not compile (AL0118) | `XmlPortElementNamed` |
| Assignment syntax (`MyTable.SetAutoCalcFields := MyTable.MyField`) | ok | `HasDiagnostic/PropertySyntax` |
| Argument in parentheses or a ternary | n/a, does not compile (AL0166) | |
| `RecordRef.SetAutoCalcFields` with a field that holds a field number | not reported | `NoDiagnostic/RecordRefFieldNumberInField` |

## Deliberate non-reports

- `RecordRef.SetAutoCalcFields`: the field behind a number is not known at compile time.
- User procedures named `SetAutoCalcFields`, on a codeunit or as an overload on a table (`UserProcedure`).

## SDK facts

- A bare argument of `SetAutoCalcFields` always binds in the scope of the receiver when there is one, also when the name exists in the calling scope: the parameter has `MemberMustBeOnSame`, and `OverloadResolution.TryRebindBadMemberArgumentInReceiverScope` rebinds the identifier to an `IFieldAccess` on the receiver. With a null receiver (bare self in a table) the ordinary binding already is the own field (verified against SDK 12.0, 14.0 and 30.0 in `../nav-sdk-source`).
- `OverloadResolution.CheckArgumentForMemberApplicability` rejects an argument that is not a direct member access on the same receiver, so no parenthesized or conditional argument reaches the rule.

## Test notes

- `this` and `this.Rec` fixtures are gated on runtime 14.0.
- Tableextension, pageextension and reportextension fixtures are gated on SDK 13.0: older compilers reject an extension whose target is declared in the same module (AL0334).
- `RecordRefFieldNumberInField` is gated on SDK 15.0: `RecordRef.SetAutoCalcFields` does not exist before runtime 15.0, so the fixture does not compile there.
