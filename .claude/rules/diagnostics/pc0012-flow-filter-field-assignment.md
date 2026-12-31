---
paths:
  - "src/ALCops.PlatformCop/**/FlowFilterFieldAssignment*"
  - "src/ALCops.PlatformCop.Test/Rules/FlowFilterFieldAssignment/**"
---

# PC0012: FlowFilterFieldAssignment

## Purpose

Reports an assignment to a FlowFilter field (`Item."Location Filter" := 'BLUE'`). The assignment compiles but sets no filter, so a following `CalcFields` calculates over all records; `SetRange` or `SetFilter` sets the filter.

Registers `RegisterOperationAction` on `AssignmentStatement`; main type `FlowFilterFieldAssignment`. There is no CodeFix.

## Design decisions

| Decision | Rationale |
|---|---|
| The field class is read from the bound field access (`IFieldAccess.FieldSymbol`), not looked up by name in the receiver's table | The binder attaches the same field symbol for every receiver form, including the null-instance bare form and a field declared in a tableextension, so the rule needs no receiver resolution. |
| Report on the field name only, not on the receiver or the index | The field is what makes the assignment wrong. A bare field has no member access, so its whole syntax is the name. |
| An index write (`Rec."My Filter"[1] := 'A'`) is reported like a whole-field write | It changes the value of the same field and sets no filter either; DC0002 treats FlowFields the same way. |
| No `IsObsolete()` check | The documented behaviour is that obsolete code is reported too: the published rule page states `ignoreObsolete = false` |

### Receiver-form verdicts

"Ok" and "fixed" both mean that the analyzer handles the form and the named fixture pins it; the rule has no CodeFix, so "fixed" never refers to a quick fix.

"Assignment" prefixes every fixture name in the table unless the full name is given; all are in `HasDiagnostic/`.

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable, `:=` and `+=` | ok | `AssignmentStatement`, `CompoundAssignmentStatement` (full names) |
| Namespaced fully qualified variable | ok | `NamespacedQualifiedRecordVariable` |
| Element of a record array | ok | `ArrayElementNamedVariable` |
| Field reached through a `with` statement | ok | `WithStatement` |
| `Rec`, bare self, `this` in a table | ok | `RecSelf`, `BareSelf`, `ThisSelf` |
| `Rec`, bare self in a tableextension, base and extension field | ok | `RecSelfInTableExtension`, `BareSelfInTableExtension` |
| `this` in a tableextension, base field | ok | `ThisSelfInTableExtension` |
| `this` in a tableextension, extension field | n/a (AL0847) | |
| `Rec`, bare self in a `TableNo` codeunit `OnRun` | ok | `OnRunRec`, `OnRunBareSelf` |
| `Rec`, bare self, `this.Rec` on a page | ok | `PageRec`, `PageBareSelf`, `PageThisRec` |
| `Rec`, bare self on a pageextension | ok | `PageExtensionRec`, `PageExtensionBareSelf` |
| `this.Rec` on a pageextension | n/a (AL0847) | |
| `Rec`, bare self, `this.Rec` on a report request page | ok | `RequestPageRec`, `RequestPageBareSelf`, `RequestPageThisRec` |
| Xmlport request page | same path as the report request page, not pinned | |
| Reportextension request page | n/a for `Rec` and bare field (AL0161, AL0118); a record variable takes the named variable path | |
| Report data item trigger, named and bare | ok | `ReportDataItemNamed`, `ReportDataItemBareSelf` |
| Data item trigger in a reportextension, named and bare | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBareSelf` |
| Xmlport table element, named | ok | `XmlportElementNamed` |
| Xmlport table element, bare self | n/a (AL0118) | |
| Query | n/a, a query column cannot be assigned; a record variable takes the named variable path | |
| Index write, named variable, `Rec`, bare self, `this` | fixed | `TextIndexNamedVariable`, `TextIndexRecSelf`, `TextIndexBareSelf`, `TextIndexThisSelf` |
| `for` and `foreach` loop variable | known limitation, see Known issues | `ForLoopVariable`, `ForeachLoopVariable` (full names, `NoDiagnostic/`) |
| `var` argument of a built-in or a procedure | known limitation, see Known issues | `VarArgumentWrite` (full name, `NoDiagnostic/`) |

## Deliberate non-reports

- Reading a FlowFilter field, also as the assigned value (`AssignmentFromFlowFilter`), and passing it to `SetRange` in any receiver form (`SetRange`, `SetRangeRecSelf`, `SetRangeBareSelf`, `SetRangeThisSelf`).
- Assignments to normal fields and FlowFields (`AssignmentNormalField`, `AssignmentFlowField`), also when another table has a FlowFilter of the same name (`AssignmentNormalFieldSameNameAsFlowFilter`).

## Known issues

- A FlowFilter used as a `for` loop variable (`for Rec."My Filter" := 1 to 10 do`) compiles and is not reported, for any receiver: the statement holds the field access in `IForLoopStatement.LoopVariable`, without a nested assignment statement.
- A FlowFilter used as a `foreach` iteration variable (`foreach "My Filter" in MyCodeList do`) is not reported either: the field access sits in `IForEachLoopStatement.IterationVariable`. Only the bare form exists, because a receiver there is a syntax error (AL0104).
- `Rec.Validate("My Filter", X)` is not reported, because the rule registers assignments only. Whether it should be is undecided, so no fixture pins it.
- A FlowFilter written through a `var` argument, of a built-in (`Evaluate(Rec."My Filter", MyText)`) or of a procedure, is not reported for the same reason: the write is not an assignment statement on the field.

## SDK facts

- `BoundTextIndexAccess` reports `OperationKind.FieldAccess` but implements `ITextIndexAccess` (public since the SDK 12 floor), not `IFieldAccess`; the field access sits in `TextExpression` (verified against SDK 12.0 and 30.0 in `../nav-sdk-source`, `BoundTextIndexAccess.cs`).
- The single `AssignmentStatement` registration covers `+=` and the other operators: see "Compound assignments bind as plain assignments" in `symbol-resolution.md` (verified against SDK 12.0 and 30.0 in `../nav-sdk-source`, `Binder.cs`, `Binder.BindCompoundAssignmentStatement`).

## Test notes

- Version gates: 13.0 for the tableextension, pageextension and reportextension fixtures (target declared in the same file), 14.0 for every fixture that uses `this`.
