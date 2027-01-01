---
paths:
  - "src/ALCops.LinterCop/**/OptionTypeShouldBeEnum*"
  - "src/ALCops.LinterCop.Test/Rules/OptionTypeShouldBeEnum/**"
---

# LC0088: OptionTypeShouldBeEnum

## Purpose

Reports `Option` as the type of a table field, parameter, return value or variable. An option cannot be extended by another app and its members are positional; an enum has neither problem.

Registers `SyntaxNodeAction` on `SyntaxKind.OptionDataType` (fields, parameters, return values) and `SymbolAction` on `SymbolKind.GlobalVariable` and `SymbolKind.LocalVariable`; main type `OptionTypeShouldBeEnum`.

## Design decisions

| Decision | Rationale |
|---|---|
| A variable passed to a call that another module owns is not reported | The dependency's signature dictates the type. Reporting it pushes developers to a bare integer (`SetItemTrackingHandling(1)`), which is worse than the option. |
| The call is bound and the module of the called procedure is compared, instead of looking the receiver's name up among the object's variables | Only named variables, and `Rec` in `OnRun`, have such an entry. A bound call covers every receiver form, honours scoping and casing, and does not depend on where in a statement the call stands. |
| For a built-in method the module of the receiver's type decides | Every built-in belongs to the platform, so its own module says nothing. `DepRecord.SetRange(Mode, Mode)` filters a field whose type the dependency dictates; `MyRecord.SetRange(Mode, Mode)` does not. A platform type (`Dialog`, `FieldRef`, `JsonObject`) has no module and dictates no option: the variable can become an enum freely, so it stays reported. |
| A call on a test page field is judged by the page that the test page opens, also for a field on a part | The field itself has a platform type, but the page behind it dictates the values. |
| One semantic model per option variable, created at the first call that names it | The model keeps the bodies it has bound, so the calls of one variable share the work, and a variable that is never an argument binds nothing. An object with many option variables binds the same bodies once per variable; accepted, because only the variables that a call names bind at all. |
| Module identity, not `Location.IsInSource` | The objects of a project-referenced app in a multi-project workspace are source symbols, but they are not the developer's to change in this app. |
| Extension objects are covered | A variable or parameter in an extension object is the developer's own; a procedure that a tableextension adds to a dependency's table belongs to the extension's module, so its callers are reported. |

### Receiver-form verdicts

The receiver matters only for the variable exception. "Dependency" is a call on an object of another module (`NoDiagnostic`), "own" the same call on an object of the current module (`HasDiagnostic`). Each `RecordArgument*` fixture holds a procedure call and a `SetRange` and exists in both folders, except `RecordArgumentRecSelf`, `RecordArgumentBareSelf` and `RecordArgumentThisSelf`: a table's own record is never a dependency, so they are in `HasDiagnostic/` only.

| Form and context | Dependency | Own | Fixture |
|---|---|---|---|
| Codeunit variable | ok | ok | `OptionParameter`; `OptionParameterGlobalVar`, `OptionParameterLocalVar` |
| Record variable | ok | ok | `RecordArgumentNamedVariable` |
| Record variable, namespaced and fully qualified | ok | ok | `NamespacedRecordArgumentNamedVariable` |
| `Rec`, bare self, `this` in a table | n/a, the table is always the module's own | ok | `RecordArgumentRecSelf`, `RecordArgumentBareSelf`, `RecordArgumentThisSelf` |
| `Rec`, bare self, `this` in a tableextension | fixed | ok | `RecordArgumentRecSelfInTableExtension`, `RecordArgumentBareSelfInTableExtension`, `RecordArgumentThisSelfInTableExtension` |
| Bare self in a field trigger of a tableextension | ok | not pinned | `BareSelfInFieldTrigger` (a `SetRange` only) |
| `Rec` in `OnRun` of a `TableNo` codeunit | ok | ok | `RecordArgumentOnRunRec` |
| Bare self in `OnRun` | fixed | ok | `RecordArgumentOnRunBareSelf` |
| Page: `Rec`, bare self, `this.Rec` | fixed | ok | `RecordArgumentPageRec`, `RecordArgumentPageBareSelf`, `RecordArgumentPageThisRec` |
| Pageextension: `Rec`, bare self (`this.Rec` does not compile, AL0847) | fixed | ok | `RecordArgumentPageExtensionRec`, `RecordArgumentPageExtensionBareSelf` |
| Report request page: `Rec`, bare self, `this.Rec` | fixed | ok | `RecordArgumentRequestPageRec`, `RecordArgumentRequestPageBareSelf`, `RecordArgumentRequestPageThisRec` |
| Xmlport request page | fixed | ok | `RecordArgumentXmlportRequestPageRec`; bare self and `this.Rec` take the report request page path, not pinned |
| Reportextension request page | n/a, `Rec` and bare self do not compile (AL0161, AL0118) | n/a | |
| Report data item: named, bare self | fixed | ok | `RecordArgumentReportDataItem` |
| Reportextension: data item of the target | fixed | ok | `RecordArgumentReportExtension` |
| Query data item | n/a, a query has no triggers | n/a | |
| Xmlport table element: named (bare self does not compile, AL0118) | fixed | ok | `RecordArgumentXmlportElement` |
| Parameter as receiver | fixed | ok | `RecordArgumentParameter` |
| Global receiver, local option | fixed | ok | `RecordArgumentGlobalReceiver` |
| Receiver or option that shadows a global of the same name | fixed | fixed | `GlobalReceiverShadowedInOtherProcedure`, `LocalOptionShadowingGlobal`; `GlobalReceiverShadowedByLocal`, `GlobalOptionShadowedByLocal` |
| Setter call `Proc := Value` on a named variable | fixed | ok | `PropertySyntaxNamedVariable`; `PropertySyntax` |
| Setter call on `Rec`, bare self, `this` | fixed | ok | `PropertySyntaxRecSelfInTableExtension`, `PropertySyntaxBareSelfInTableExtension`, `PropertySyntaxThisSelfInTableExtension`; `PropertySyntax`, `PropertySyntaxThisSelf` |
| Setter call on a built-in method (`MyQuery.TopNumberOfRows := Mode`, `CurrReport.Language := Mode`) | fixed | ok | `BuiltInSetterRecord`; `BuiltInSetterQuery`, `BuiltInSetterReport` |
| Field of a test page, of a part on it, or of a test request page (`MyTestPage.Mode.SetValue(Mode)`) | ok; test request page parameter fixed | fixed | `TestPageFieldOnDependencyPage`; `TestPageFieldOnOwnPage` |
| Argument in parentheses (`SetMode((Mode))`, `SetMode := (Mode)`) | fixed | ok | `ParenthesizedArgument` |
| Own procedure of a tableextension on a dependency's table | n/a | named variable fixed; `Rec`, bare self, `this` ok | `OwnProcedure*InDependencyTableExtension` |
| Call in a condition, an assignment or `exit`; other casing; `this.Mode` as the argument | fixed | n/a | `ArgumentCallPosition`, `ArgumentGlobalOptionThisSelf` |
| Own call nested in a call to a dependency (`Dep.SetMode(GetMode(Mode))`) | n/a | fixed | `ArgumentOfNestedOwnCall` |

## Deliberate non-reports

- Fields of a table with `TableType = CDS`: the table proxy generator produces the options.
- Parameters of an event subscriber: the publisher dictates the type.
- A FlowField whose `CalcFormula` reads an option field.
- Variables passed to a procedure of another module, or to a built-in method called on an object of another module (Design decisions). One such call is enough, whatever else the variable is used for.

Still reported: a variable passed to a built-in method or setter of a platform type (`Window.Update(1, Mode)`, `MyJsonObject.Add('mode', Mode)`, `MyFieldRef.Value := Mode`; the `PlatformType*` fixtures) and to a static built-in (`Message`, `Format`; `StaticBuiltInArgument`).

## Known issues

- An option parameter or return value that is only passed on to a dependency is reported: the exception covers variables. The developer owns that signature, so an enum with a conversion at the call is possible.
- An option variable that is assigned to or from an option field of a dependency (`Mode := DepRecord.Mode`), or assigned from the option that a dependency procedure returns (`Mode := DepCodeunit.GetMode()`), is reported: only calls that receive the variable are looked at.
- `DepRecord.SetRange(MyField, Mode)` is not reported when `MyField` is added by the developer's own tableextension: the receiver decides, not the field.
- An option passed to a dependency through a ternary (`Dep.SetMode(Flag ? Mode : OtherMode)`) is reported: the argument must be the variable itself, `Mode::Value` or either in parentheses.
- A `protected var` or a report global that only an extension object of the same module passes to a dependency is reported: only the declaring object is scanned for calls.

## SDK facts

- `NavTypeSymbol.ContainingSymbol` is null, and `RecordTypeSymbol` does not override it, so the `ContainingModule` of a record type is null. The module of a record receiver is on `OriginalDefinition` (the table). A platform type such as `Dialog` has no module at all. Verified against SDK 30.0 in `../nav-sdk-source` (`Microsoft.Dynamics.Nav.CodeAnalysis.Symbols/NavTypeSymbol.cs`, `RecordTypeSymbol.cs`).
- `GetSymbolInfo` on the target of a setter call returns no symbol for a user procedure, but the method symbol for built-in setters such as `FilterGroup`, `Language` and `TopNumberOfRows`, whose only parameter is optional. A gate on a null symbol skips those.
- The `OriginalDefinition` of a test page type is the page, and of a test request page type the request page, so their module is the target's; the `ContainingModule` of the type itself is the app that declares the variable. A test field access (`ITestFieldAccess`) has the platform type `TestField`, and only its `Instance` leads to the test page. A test filter needs no such step: its `SetFilter` takes text, and an option does not convert to it (AL0133). Verified against SDK 12.0 and 30.0 (`TestPageTypeSymbol.cs`, `TestRequestPageTypeSymbol.cs`, `BoundTestFieldAccess.cs`).

## Test notes

- The dependency is a second workspace project (`DependencyProject/`), shared by all fixtures of the `*WithDependencyProject` methods; the namespaced fixture has its own. `NoException` runs next to the marker assertion.
- Every option variable in a fixture is used in exactly one call, so each marker proves its own call.
- Gates: 13.0 for the `HasDiagnostic` fixtures that extend an object of the same file, 14.0 for every `this` fixture. Fixtures that extend an object of the dependency need no 13.0 gate.
