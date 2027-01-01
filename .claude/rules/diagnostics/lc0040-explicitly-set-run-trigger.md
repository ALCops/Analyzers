---
paths:
  - "src/ALCops.LinterCop/**/ExplicitlySetRunTrigger*"
  - "src/ALCops.LinterCop.Test/Rules/ExplicitlySetRunTrigger/**"
---

# LC0040: ExplicitlySetRunTrigger

## Purpose

Flags `Insert`, `Modify`, `ModifyAll`, `Delete` and `DeleteAll` calls on a record that omit the `RunTrigger` argument. The omitted argument means `false`, and a reader cannot tell whether skipping the table triggers was intended or forgotten.

Registers `RegisterOperationAction` on `InvocationExpression`; matches the built-in methods in `RecordMethodClassification.RunTriggerParameterMethods`.

## Design decisions

| Decision | Rationale |
|---|---|
| The argument is recognised by the bound parameter name `RunTrigger`, not by argument count or position | The other methods take it first, but `ModifyAll` takes it after the field/value pairs, and runtime 30.0 adds overloads with several pairs; the name holds for every overload |
| The receiver must resolve to a table through `GetReceiverTableType` | `Insert` and `Delete` are also built-ins on other types (`List`, `IsolatedStorage`), which have no triggers |
| The method name alone is the location, in every receiver form | The name is what lacks the argument; reporting the whole call would underline all arguments of a bare `ModifyAll` |
| No object-kind gate, so extension objects are covered | The rule looks at calls, which every object with code can contain |

### Receiver-form verdicts

"Fixed" means the call was already reported, but with the whole call as its location instead of the method name.

| Form | Verdict | Fixture |
|---|---|---|
| Named variable, with and without parentheses | ok | `Modify`, `ModifyWithoutParentheses` and siblings per method |
| `Rec` in table | ok | `InsertRecSelf` |
| Bare self in table | fixed | `InsertBareSelf`, `ModifyBareSelf`, `ModifyAllBareSelf` |
| Bare self in a field trigger of a table | ok | `BareSelfInFieldTrigger` |
| Bare self without parentheses in table | ok | `ModifyBareSelfWithoutParentheses`, `InsertBareSelfWithoutParentheses` |
| `this` in table | ok | `InsertThisSelf` |
| `Rec` in tableextension | ok | `ModifyRecSelfInTableExtension` |
| Bare self in tableextension | fixed | `ModifyBareSelfInTableExtension` |
| `this` in tableextension | ok | `ModifyThisSelfInTableExtension` |
| `Rec` in `TableNo` codeunit `OnRun` | ok | `ModifyTableNoOnRunRec` |
| Bare in `TableNo` codeunit `OnRun` | fixed | `ModifyTableNoOnRunBare`; without parentheses ok, `ModifyTableNoOnRunBareWithoutParentheses` |
| `Rec` on page, pageextension, request page | ok | `ModifyPageRec`, `ModifyPageExtensionRec`, `ModifyRequestPageRec` |
| Bare on page, pageextension, request page | fixed | `ModifyPageBare`, `ModifyPageExtensionBare`, `ModifyRequestPageBare`; without parentheses ok, `ModifyPageBareWithoutParentheses` |
| `this.Rec` on page, request page | ok | `ModifyPageThisRec`, `ModifyRequestPageThisRec` |
| `this.Rec` in pageextension | n/a | does not compile (AL0847) |
| `Rec` on xmlport request page | ok | `ModifyXmlPortRequestPageRec`; bare and `this.Rec` take the report request page path, not pinned |
| Named variable on reportextension request page | ok | `ModifyRequestPageNamedVariableInReportExtension` |
| `Rec` and bare on reportextension request page | n/a | do not compile (AL0161, AL0118) |
| Report data item, named | ok | `ModifyDataItemNamed` |
| Report data item, bare and nested bare | fixed | `ModifyDataItemBare`, `ModifyDataItemNestedBare` |
| Data item of the target report and added data item in reportextension | ok (bare: fixed) | `ModifyDataItemInReportExtension` |
| Query data item | n/a | a query has no data item triggers |
| Xmlport table element, named | ok | `ModifyXmlPortElementNamed` |
| Xmlport table element, bare | n/a | does not compile (AL0118) |
| Namespaced fully qualified type | ok | `ModifyNamespacedNamedVariable` |
| `RecordRef` variable | by design, not reported | `RecordRefVariable` |

## Deliberate non-reports

- `RecordRef` receivers, although their write methods have a `RunTrigger` parameter too: the documented scope is the `Record` type.
- User procedures that share a name with a write method, and same-named built-ins of other types (`List.Insert`, `IsolatedStorage.Delete`).
- Obsolete code (`IsObsolete()`).
- Calls with an argument the binder cannot match to a parameter, such as `Modify(1)` or `Delete(true, true)`: they do not compile, and the developer did pass an argument. `IArgument.Parameter` is null there, so it must be checked before its name is read.

## Test notes

- `this` and `this.Rec` fixtures are gated on runtime 14.0.
- Fixtures with a tableextension, pageextension or reportextension of a same-module object are gated on 13.0; the tableextension `this` fixture falls under the 14.0 gate.
- `ModifyAllTwoPairs` and `ModifyAllTwoPairsRunTriggerTrue` are gated on SDK 30.0.43, the first build with the multi-pair `ModifyAll` overloads (earlier 30.0 prereleases lack them), so they run only on the 30.x legs.
- The `InDocumentWithErrors` tests use fixtures that do not compile, and assert `NoException` first because the marker assertions do not surface an analyzer exception.
- `ReportsMethodNameOnly` asserts the message and the exact location text. Markers match on intersection, so `HasDiagnostic` alone passes when the whole call is reported.
