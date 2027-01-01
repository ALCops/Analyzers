---
paths:
  - "src/ALCops.LinterCop/**/MixedExitAndNamedReturnAssignment*"
  - "src/ALCops.LinterCop.Test/Rules/MixedExitAndNamedReturnAssignment/**"
---

# LC0097: MixedExitAndNamedReturnAssignment

## Purpose

Detects methods with a named return variable that mix both styles:
- assignment to the named return variable, and
- usage of `exit(...)` or `exit`.

Registers `CodeBlockAction`; main type `MixedExitAndNamedReturnAssignment` with an `OperationWalker`.

## Design decisions

| Decision | Rationale |
|---|---|
| Disabled by default; no CodeFix | Opt-in rule; tests enable it through a ruleset (see Test notes). |
| Scope: method and trigger declarations with a named return value | Every return-capable declaration is evaluated. A trigger such as `OnQueryClosePage` may name its return value too, and is then reported like a procedure. |
| Report at each `exit` statement; one `exit` suffices and the assignment may sit at any nesting depth | One mixed path already makes the declaration inconsistent, and the readability problem exists regardless of control-flow depth; the `exit` is the conflicting style. |
| Assignment-target detection prefers `ReturnValueReferenceExpression` and falls back to symbol identity only when the symbol `Kind` is `ReturnValue` (`IsNamedReturnTarget` in Common) | Without the kind check a field whose name matches the return variable (`Buf.Result := 5;` with return name `Result`) is misidentified as a return-variable assignment. |
| A write to an index of a returned text or an element of a returned array counts as an assignment, a write to a field of a returned record (or record array element) does not | The index write changes a part of the return variable itself; a field write goes through the variable to another symbol. For an array, element writes are the only form of assignment (`Result := Other` is AL0145), while `exit(Other)` compiles, so both styles exist there too. The unwrap sits in the walker, not in `IsNamedReturnTarget`, so each rule that shares that helper decides for itself which writes count (PC0038 unwraps indexers too, and also accepts field writes). |

### Receiver-form verdicts

The rule never reads the receiver: `IsNamedReturnTarget` looks at the operation kind and symbol kind of the assignment target. The receiver only decides whether a name equal to the return variable's binds to the return variable or to a record field. With a receiver it is the field (silent, `NoDiagnostic/`); bare it is the return variable, which shadows the field (reported, `HasDiagnostic/`). There is no CodeFix.

| Form and context | Verdict | Fixture |
|---|---|---|
| Named variable | ok, silent | `NamedFieldSameNameOnlyExit` |
| Named variable, namespaced fully qualified type | ok, silent | `FieldSameNameNamespaced` |
| `Rec`, `this` in a table | ok, silent | `FieldSameNameRecSelf`, `FieldSameNameThisSelf` |
| `Rec`, `this` in a tableextension | ok, silent | `FieldSameNameRecSelfInTableExtension`, `FieldSameNameThisSelfInTableExtension` |
| `Rec`, `this.Rec` on a page | ok, silent | `FieldSameNamePageRec`, `FieldSameNamePageThisRec` |
| `Rec` on a pageextension (`this.Rec` does not compile, AL0847) | ok, silent | `FieldSameNamePageExtensionRec` |
| `Rec`, `this.Rec` on a report request page | ok, silent | `FieldSameNameRequestPageRec`, `FieldSameNameRequestPageThisRec` |
| `Rec`, `this.Rec` on an xmlport request page | ok, silent | `FieldSameNameXmlportRequestPageRec`, `FieldSameNameXmlportRequestPageThisRec` |
| Bare self in a table, tableextension | ok, reported | `ReturnVariableShadowsFieldBareSelf`, `ReturnVariableShadowsFieldBareSelfInTableExtension` |
| Bare self on a page, pageextension | ok, reported | `ReturnVariableShadowsFieldPageBareSelf`, `ReturnVariableShadowsFieldPageExtensionBareSelf` |
| Bare self on a report or xmlport request page | ok, reported | `ReturnVariableShadowsFieldRequestPageBareSelf`, `ReturnVariableShadowsFieldXmlportRequestPageBareSelf` |
| Report data item by name, from a report procedure | ok, silent | `FieldSameNameReportDataItem` |
| Reportextension: target and added data item by name | ok, silent | `FieldSameNameReportExtension` |
| Reportextension request page | n/a for `Rec` and bare field (AL0161, AL0118); a record variable takes the named variable path | |
| Xmlport table element by name, from an xmlport procedure | ok, silent | `FieldSameNameXmlportElement` |
| `trigger OnRun` of a `TableNo` codeunit, data item triggers, xmlport element triggers | n/a, no return value | |
| Query | n/a, a query column cannot be assigned | |
| Field reached through a `with` statement | ok, silent: the `with` record is searched before the return variable | `FieldSameNameWithStatement` |
| Global variable through `this` | ok, silent | `GlobalVariableSameNameThisSelf` |
| Setter call in assignment syntax, named variable and `this` | ok, silent: it binds as an invocation | `SetterCallSameNameNamedVariable`, `SetterCallSameNameThisSelf` |
| Field of a returned record (`Result."No." := ...`) | by design silent, see Deliberate non-reports | `ReturnRecordFieldWriteNamedVariable` |
| Compound assignment (`+=`, `-=`, `*=`, `/=`) to the return variable | ok, reported | `CompoundAssignmentNamedReturn` |
| Compound assignment to a same-named field through `Rec` | ok, silent | `CompoundAssignmentFieldSameNameRecSelf` |
| Index of a returned text (`Result[1] := ...`) | fixed, reported | `TextIndexWriteNamedReturn` |
| Element of a returned array, and a character of a text array element (`Result[1][1] := ...`) | fixed, reported | `ArrayElementWriteNamedReturn` |
| Element of a same-named global array through `this` (a table field cannot be an array) | ok, silent | `ArrayElementWriteGlobalVariableThisSelf` |
| Field of an element of a returned record array | by design silent, see Deliberate non-reports | `ArrayElementFieldWriteNamedReturn` |
| Index of a same-named text field through `Rec` | ok, silent | `TextIndexWriteFieldSameNameRecSelf` |
| Return variable only read, inside an index or as the value | ok, silent | `TextIndexReadNamedReturn` |
| Return variable as `for` or `foreach` loop variable | by design silent, see Deliberate non-reports | `LoopVariableNamedReturn` |

## Deliberate non-reports

- Methods without a named return variable.
- `TryFunction` methods: platform-defined return semantics.
- Methods that only use `exit` without assigning the named return variable.
- Triggers whose return value is unnamed.
- Writes to a field of a returned record (`Result."No." := No;`): only an assignment to the return variable itself counts, although PC0038 does treat a field write as initializing the return value.
- The return variable used as a `for` or `foreach` loop variable: the loop writes it, but as a counter, not as an assignment statement that states the return value.

## SDK facts

- The return variable is looked up together with the parameters and locals of the method, before the members of the enclosing object and before the implicit `Rec` of a page, so a bare name equal to both binds to the return variable (`InMethodBinder.LookupSymbolsInSingleBinder`, same from the SDK 12 floor to SDK 30).
- A compound assignment reaches `VisitAssignmentStatement`; no compound override is needed (`symbol-resolution.md`, Operation-level resolution).
- `Result[1]` on a text binds as an `ITextIndexAccess` (public since the SDK 12 floor) that reports `OperationKind.FieldAccess` without being an `IFieldAccess`, so `GetSymbolSafe()` returns null; the variable is its `TextExpression`.
- `Result[1]` on an array binds as an `IArrayElementReferenceExpression` (public since the SDK 12 floor), for which `GetSymbolSafe()` returns null as well; the variable is its `ArrayReference`.

## Test notes

- `MixedExitAndNamedReturnAssignment.ruleset.json` is injected via `RuleSetPath` because the rule is disabled by default.
- Markers in `NoDiagnostic/` fixtures belong on the `exit` statement, the node the rule reports; a marker on the procedure name asserts nothing.
- Version gates: 13.0 for the tableextension, pageextension and reportextension fixtures (target declared in the same file), 14.0 for every fixture that uses `this`.
