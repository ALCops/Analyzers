---
paths:
  - "src/ALCops.DocumentationCop/**/WriteToFlowFieldRequiresComment*"
  - "src/ALCops.DocumentationCop.Test/Rules/WriteToFlowFieldRequiresComment/**"
---

# DC0002: WriteToFlowFieldRequiresComment

## Purpose

Reports a write to a FlowField, by assignment (`Rec.MyFlowField := X`) or through `Validate(MyFlowField, X)`, that has no explaining comment. A FlowField is calculated and never stored, so a write to it looks like a mistake unless the author states the intent.

Registers `RegisterOperationAction` on `AssignmentStatement` and `InvocationExpression`; main type `WriteToFlowFieldRequiresComment`.

## Design decisions

| Decision | Rationale |
|---|---|
| The FlowField is read from the bound field access (`IFieldAccess.FieldSymbol`), not looked up by name in the receiver's table | The binder attaches the same field symbol for every receiver form, including the null-instance bare form and a field declared in a tableextension, so the assignment path needs no receiver resolution. |
| `Validate` is gated on `GetReceiverTableType` | It separates the record method from same-named built-ins on other types; a non-null `Instance` gate would drop bare self in tables and tableextensions. |
| Only a `//` comment leading the statement or trailing its last token counts | The comment has to sit next to the write it explains. |

### Receiver-form verdicts

"Assignment" and "Validate" prefix every fixture name in the table (`AssignmentNamedVariable`, `ValidateNamedVariable`). Each form also has a `NoDiagnostic` fixture with the suffix `WithComment`, holding a leading-comment and a trailing-comment write.

| Form and context | Assignment | Validate | Fixture |
|---|---|---|---|
| Named variable | ok | ok | `NamedVariable` |
| Namespaced fully qualified variable | ok | ok | `NamespacedQualifiedRecordVariable` |
| `Rec` in a table | ok | ok | no suffix: `Assignment`, `Validate` (comment: `WithLeadingComment`, `WithTrailingComment`) |
| Bare self in a table | ok | ok | `BareSelf` |
| Bare self in a field trigger of a table | ok | ok | in full: `BareSelfInFieldTrigger` (no `WithComment` counterpart) |
| `this` in a table | ok | ok | `ThisSelf` |
| `Rec` in a tableextension, base and extension field | ok | ok | `RecSelfInTableExtension` |
| Bare self in a tableextension, base and extension field | ok | ok | `BareSelfInTableExtension` |
| `this` in a tableextension, base field | ok | ok | `ThisSelfInTableExtension` |
| `this` in a tableextension, extension field | n/a (AL0847) | n/a (AL0847) | |
| `Rec` in a `TableNo` codeunit `OnRun` | ok | ok | `TableNoOnRunRec` |
| Bare self in a `TableNo` codeunit `OnRun` | ok | ok | `TableNoOnRunBareSelf` |
| `Rec`, bare self and `this.Rec` on a page | ok | ok | `PageRec`, `PageBareSelf`, `PageThisRec` |
| `Rec` and bare self on a pageextension | ok | ok | `PageExtensionRec`, `PageExtensionBareSelf` |
| `this.Rec` on a pageextension | n/a (AL0847) | n/a (AL0847) | |
| `Rec`, bare self and `this.Rec` on a report request page | ok | ok | `RequestPageRec`, `RequestPageBareSelf`, `RequestPageThisRec` |
| Xmlport request page | same path as the report request page, not pinned | same path, not pinned | |
| Report data item trigger, named and bare | ok | ok | `ReportDataItemNamed`, `ReportDataItemBareSelf` |
| Data item trigger in a reportextension, named and bare | ok | ok | `ReportExtensionDataItemNamed`, `ReportExtensionDataItemBareSelf` |
| Xmlport table element, named | ok | ok | `XmlportElementNamed` |
| Xmlport table element, bare self | n/a (AL0118) | n/a (AL0118) | |
| Indexed text field (`Rec.MyFlowField[1] := X`), `Rec` and bare | ok | n/a | `TextIndex` |
| Compound assignment (`MyRecord.MyFlowField += X`), named variable | ok | n/a | `Compound` |
| Field argument with its own receiver (`Rec.Validate(Rec.MyFlowField, X)`) | n/a | ok | `QualifiedArgument` |

## Deliberate non-reports

- Obsolete code (`IsObsolete()`).

## Known issues

- A block comment (`/* */`) does not count as an explanation, because only line comment trivia is checked.
- A `//` comment that explains the write but belongs to another token is not seen, so the write is still reported: after `then`, `begin` or `else` on the line above, and inside a multi-line call (`Rec.Validate(MyFlowField, // why`). `HasExplainingComment` reads only the leading trivia of the write's first token and the trailing trivia of the statement's last token, while the lexer attaches an end-of-line comment to the token before it. A comment on its own line directly above the write is seen, also inside an `if`.
- `Validate(MyFlowField)` without a value is reported like a write, although it assigns nothing and only re-validates the current value: the analyzer inspects the first argument and never the argument count. Whether it should be reported is undecided, so no fixture pins it.
- A FlowField used as a `for` loop variable (`for Rec.MyFlowField := 1 to 10 do`) compiles and is not reported, for any receiver: the statement binds to an `IForLoopStatement` (`OperationKind.LoopStatement`) that holds the field access in `LoopVariable`, without a nested assignment statement, and the rule registers assignments and invocations only.

## SDK facts

- `BoundTextIndexAccess` reports `OperationKind.FieldAccess` but implements `ITextIndexAccess`, not `IFieldAccess`; the field sits in `TextExpression` (verified against SDK 12.0 and 30.0 in `../nav-sdk-source`, `BoundTextIndexAccess.cs`).
- A compound assignment binds to `BoundAssignmentStatement`, so the `AssignmentStatement` registration covers `+=` and the other operators; `BoundCompoundAssignmentStatement` and its operation kind exist but the binder does not produce them (verified against SDK 12.0 and 30.0, `Binder.BindCompoundAssignmentStatement`).
- `this` in a tableextension reaches only members of the target table: `Binder.ReportDiagnosticsIfNotInSameContainer` rejects a member whose containing object is the tableextension itself with AL0847, while `Rec` and bare self reach both (verified against SDK 30.0, `Binder.cs`).

## Test notes

- `this` fixtures (`ThisSelf`, `ThisSelfInTableExtension`, `PageThisRec`, `RequestPageThisRec`) are gated on 14.0.
- Tableextension, pageextension and reportextension fixtures are gated on 13.0, because the target is declared in the same file.
- `AssignmentNormalField` and `ValidateNormalField` (`NoDiagnostic`) write to a normal field without a comment and pin the FlowField gate; every other `NoDiagnostic` fixture is silent because of its comment.
