---
paths:
  - "src/ALCops.LinterCop/**/InternalProcedureNotReferenced*"
  - "src/ALCops.LinterCop.Test/Rules/InternalProcedureNotReferenced/**"
  - "src/ALCops.LinterCop.Test/Rules/InternalProcedureOnlyUsedInCurrentObject/**"
---

# LC0052: InternalProcedureNotReferenced

## Purpose

Reports internal procedures (and public procedures of an `Access = Internal` object) that nothing in the app references: they cannot be called from another app, so an unreferenced one is dead code. The same analyzer class also reports LC0053 (`InternalProcedureOnlyUsedInCurrentObject`): an internal procedure referenced only from its own object can be made local.

Registers one `CompilationAction`; main type `MethodSymbolAnalyzer`, which collects candidate methods from the declared objects and then walks every syntax tree, resolving each matching `IdentifierNameSyntax` through `SemanticModel.GetSymbolInfo`.

## Design decisions

| Decision | Rationale |
|---|---|
| One `CompilationAction` that walks every syntax tree, instead of per-declaration callbacks | A reference can sit in any file, and per-declaration callbacks are skipped by the host's partial-analysis pass, so an accumulator across callbacks would report false positives. |
| References are counted when `GetSymbolInfo` resolves the identifier to an `IMethodSymbol`, with a case-insensitive name pre-filter in front | Name matching alone would count same-named variables, fields, and methods of other objects as references; the pre-filter keeps the binding cost to identifiers that can matter. |
| The method-name pre-filter unquotes the syntax `ValueText` before comparing it with `ISymbol.Name` | AL identifiers that need quotes (`"My Procedure"`) keep them in `ValueText` but not in the symbol name, so a raw comparison skips every quoted reference (LC0052 false positive). See `.claude/rules/symbol-resolution.md`. |
| LC0053's same-object check compares locations: the procedure's `DeclaringSyntaxReference` must lie in the current tree, inside the enclosing object's span | It needs no symbol lookup. Its verdict differs from a name-and-kind comparison only in code that fails with AL0197 (two same-named objects of one kind in one app), because the candidate check leaves only this app's procedures and their object names are unique per kind. Rejected: `SemanticModel.GetDeclaredSymbol` on the object syntax, which scans the whole namespace for a quoted object name (see SDK facts). |
| A resolved procedure counts only when it was collected as a candidate | The pre-filter compares names, so it lets through an excluded procedure that shares its name with a candidate; without this check LC0053 would report a procedure the rule excludes. |
| A reference inside the referenced procedure's own declaration does not count | Recursion does not make a procedure reachable: one that only calls itself is dead code, so it gets LC0052 and not LC0053. |
| The receiver is never inspected: every reference is the procedure's identifier, whatever stands before the dot | `GetSymbolInfo` on the name binds the same method for a variable, `Rec`, a bare call, `this`, a data item and an xmlport element, so no form needs its own branch. |
| An identifier that `GetSymbolInfo` leaves unresolved counts as a reference when `SemanticModel.GetMethodInvokedByAssignmentSyntax` (Common) returns a method for it | A property-style setter call (`Obj.Proc := Value`, bare `Proc := Value`, `this.Proc := Value`) leaves the identifier unresolved; only the assignment statement's operation names the method (`.claude/rules/symbol-resolution.md`, Property-style setter calls). Rejected: accepting `SymbolInfo.CandidateSymbols` for assignment targets, which would rely on overload-resolution-failure candidates instead of the binder's chosen method. The extra bind runs only for unresolved identifiers that pass the name pre-filter. |
| Any `internalsVisibleTo` entry in `app.json` turns the rule off for the whole app | A friend app (usually the test app) can call internal procedures, and its references are not in this compilation. |
| Single-parameter procedures taking `Notification` or `ErrorInfo` are skipped | They are action handlers bound by name at runtime (`Notification.AddAction`, `ErrorInfo.AddAction`), so no identifier references them. |
| Interface implementations, test-codeunit UI handlers (`IsHandler`), `[Test]` procedures, `ObsoleteState = Pending` procedures, and every procedure of an obsolete object (pending, removed or moved) are skipped | The platform or the test runner invokes them, or the procedure is already scheduled for removal, by itself or with its object. |
| Both descriptors (LC0052, LC0053) carry the `SkipObsolete` tag although the analyzer has no `ctx.IsObsolete()` guard, so it is on the exception list of the `SkipObsoleteTagMatchesGuard` convention test | A compilation action has no containing symbol to guard on; the skip is a symbol check per candidate procedure and its object. The test only recognizes the context guard. |
| Public procedures count only inside an `Access = Internal` object | Such a procedure is no more reachable from other apps than an internal one; public procedures of a public object are API. |
| LC0053 classifies only procedures declared `internal`; a public procedure of an internal object never gets LC0053 | Making it `local` changes the declared accessibility the author chose for the object's surface; LC0052 still covers it when it is unreferenced. |
| `FileNotFoundException` from `ManifestHelper.GetManifest` is caught and treated as no manifest | The assembly it loads by reflection is missing in some hosts, and an unhandled exception would silently drop the whole compilation's diagnostics. Trade-off: in such a host the `internalsVisibleTo` short-circuit cannot run, so an app with a friend app gets reports instead of none. |

### Receiver-form verdicts

LC0052 must count the call as a reference and stay silent. LC0053 must stay silent when the call comes from another object and report when every call comes from the declaring object.

Verdicts: **ok** means the form is handled and the named fixture pins it; **fixed** means the form was wrong before and the named fixture guards it; **known limitation** means the verdict is questionable and the fixture pins today's behaviour (see Known issues); **n/a** means the form does not compile. A fixture named for both rules exists in both test folders: for LC0052 under `NoDiagnostic`, for LC0053 under `NoDiagnostic` in the first table and under `HasDiagnostic` in the second.

Called from another object:

| Form | LC0052 | LC0053 |
|---|---|---|
| Named record variable | ok, `CallNamedVariable` | ok, `CallNamedVariable` |
| Named codeunit variable | ok, `PropertySyntaxGetter` (no parentheses) | ok, `UsedInOtherObjectOnly`, `UsedInBoth` |
| Namespaced, fully qualified type | ok, `CallNamespacedNamedVariable` | ok, `CallNamespacedNamedVariable` |
| Object of the same app with the same name and kind, in another namespace | n/a (AL0197); the call still binds and counts as a reference, `SameNamedObjectInOtherNamespace` | n/a (AL0197); fixed for the code the editor analyzes before the error is solved, `SameNamedObjectInOtherNamespace` under `NoDiagnosticInDocumentWithErrors` |
| `Rec` and bare self in `trigger OnRun` of a codeunit with `TableNo` | ok, `CallOnRunRec`, `CallOnRunBareSelf` | ok, same fixtures |
| `Rec`, bare self, `this.Rec` on a page | ok, `CallPageRec`, `CallPageBareSelf`, `CallPageThisRec` | ok, same fixtures |
| `Rec` and bare self on a pageextension | ok, `CallPageExtensionRec`, `CallPageExtensionBareSelf`; `this.Rec` is n/a (AL0847) | ok, same fixtures |
| `Rec` and bare self on a report request page | ok, `CallRequestPageRec`, `CallRequestPageBareSelf` | ok, same fixtures |
| Procedure of the target table through `Rec`, bare self, `this` in a tableextension | ok, `CallTargetRecSelfInTableExtension`, `CallTargetBareSelfInTableExtension`, `CallTargetThisSelfInTableExtension` | ok, same fixtures: the extension is another object |
| Report data item by name, and bare in its trigger | ok, `CallDataItemNamed`, `CallDataItemBareSelf` | ok, same fixtures |
| Target report's data item in a reportextension, by name | ok, `CallReportExtensionDataItemNamed` | ok, same fixture |
| Xmlport table element by name | ok, `CallXmlPortElementNamed`; bare is n/a (AL0118), through `this` is n/a (AL0161) | ok, same fixture |
| Assignment syntax `Obj.Proc := Value` | ok, `PropertySyntaxSetter` | ok, `UsedInOtherObjectOnlyPropertySyntax` |

Called only from the declaring object:

| Form | LC0052 | LC0053 |
|---|---|---|
| Bare self in a codeunit | same path as in a table, not pinned | ok, `OnlyUsedInCurrentObject`, `OnlyUsedInCurrentObjectTrigger` |
| `this` in a codeunit | ok, `CallThisSelfInCodeunit` | ok, `CallThisSelfInCodeunit` |
| `Rec`, bare self, `this` in a table | ok, `CallRecSelf`, `CallBareSelf`, `CallThisSelf` | ok, `CallBareSelf`, `CallThisSelf`; known limitation for `Rec`, `CallRecSelf` |
| `Rec`, bare self, `this` in a tableextension | ok, `CallRecSelfInTableExtension`, `CallBareSelfInTableExtension`, `CallThisSelfInTableExtension` | ok for bare and `this`, same fixtures; known limitation for `Rec`, `CallRecSelfInTableExtension` |
| Bare self, `this` on a page | ok, `CallBareSelfInPage`, `CallThisSelfInPage` | ok, same fixtures |
| Report procedure, bare from a data item trigger and from the request page | ok, `CallBareSelfInReportDataItem`, `CallReportProcedureFromRequestPage` | ok, same fixtures: a `local` procedure is reachable from both |
| Bare self in an xmlport | ok, `CallBareSelfInXmlPort` | ok, same fixture |
| Variable of the declaring object's own type | ok, `CallNamedVariableOfOwnTable`, `CallNamespacedSelfVariable` | known limitation, `OnlyUsedInCurrentObjectSelfVariable`, `CallNamedVariableOfOwnTable`, `CallNamespacedSelfVariable` |
| `CurrPage.MyProcedure()`, `CurrReport.MyProcedure()` | n/a (AL0161), also for a public procedure | n/a (AL0161) |
| Call from the procedure's own body only | fixed, `CalledOnlyByItself` under `HasDiagnostic`: dead code | fixed, `CalledOnlyByItself` under `NoDiagnostic` |
| Recursive procedure that another procedure of the object calls | ok, `RecursiveCalledByOtherProcedure` | ok, same fixture |
| Assignment syntax, bare and `this`, in a codeunit | ok, `PropertySyntaxSetterBare`, `PropertySyntaxSetterThis` | ok, `OnlyUsedInCurrentObjectPropertySyntax`, `OnlyUsedInCurrentObjectPropertySyntaxThis` |
| Assignment syntax, `Rec`, bare and `this`, in a table | ok, `PropertySyntaxRecSelfInTable`, `PropertySyntaxBareSelfInTable`, `PropertySyntaxThisSelfInTable` | ok for bare and `this`, same fixtures; known limitation for `Rec`, `PropertySyntaxRecSelfInTable` |

The LC0052 controls that must still report are `UnreferencedInTable`, `UnreferencedInTableExtension`, `UnreferencedInPage`, `UnreferencedInReport` and `UnreferencedInXmlPort`; in all but the tableextension one a same-named procedure of another object is called, so name matching alone would silence them.

#### Not pinned

Each binds like a pinned form:

- A data item through `this` (`this.MyDataItem.MyProcedure()`): as the data item by name.
- `Rec` or bare self on an xmlport request page, and in a report or xmlport body: as on the report request page.
- A pageextension or reportextension calling its own procedure: as in a tableextension.
- A call to an internal procedure of a dependency that declares this app a friend (`internalsVisibleTo`): the dependency's procedures are never candidates, so the call is ignored like a call to an excluded procedure (`ExcludedProcedureSharesName`). The test kit cannot give a `DependencyProject` an `internalsVisibleTo`.

## Deliberate non-reports

- Apps whose `app.json` declares `internalsVisibleTo`: nothing is reported, not even procedures the friend app cannot use.
- Test-codeunit UI handlers (`MessageHandler`, `ConfirmHandler`, `PageHandler` and the other attributes `IsHandler` recognises), interface implementations, test procedures, pending-obsolete procedures, and all procedures of an obsolete object (`ObsoleteObject`). `ExcludedProcedureSharesName` pins that a same-named candidate elsewhere does not bring an excluded procedure back.
- Public procedures of public objects.

## Known issues

- Event publishers (`[IntegrationEvent]`, `[BusinessEvent]`, `[InternalEvent]`) are not excluded, so an internal publisher that is never raised in the app is reported. The `IntegrationEvent` NoDiagnostic test case is disabled until the analyzer decides how publishers should be treated.
- Internal event subscribers are reported too: `IsHandler` only covers the test-codeunit handler attributes, and the `[EventSubscriber]` attribute names the event in a string literal, so no identifier ever references the subscriber.
- LC0053 reports a procedure that its own object calls through `Rec` or through a variable of its own type, but making that procedure `local` is compile error AL0161: a local procedure is reachable only bare or through `this`. A `Rec` call can be rewritten to a bare call; a call on another instance (a parent record, a second codeunit instance) cannot, so there the procedure has to stay `internal`. See #902.
- Procedures that only call each other (A calls B, B calls A) count as referenced, because only a direct self-call is recognised: LC0053 reports them instead of LC0052.
- Procedures declared inside a `requestpage` block are never checked: the request page is a member of the report or xmlport, and only the direct members of application objects are collected.

## SDK facts

- `MethodSymbol.IsHandler` is true only for attributes tagged `AttributeTagKind.Handler`, which are the test-codeunit handlers (`MessageHandler` through `HttpClientHandler`); `[EventSubscriber]` does not carry the tag and event publishers and subscribers both have `MethodKind.Method` (verified against SDK 30.0 in `../nav-sdk-source`, `AttributeDefinitions.cs`).
- `ManifestHelper.GetManifest(compilation)` returns null when `Compilation.FileSystem` is null or holds no `app.json`, and loads `Microsoft.Dynamics.Nav.Analyzers.Common` by reflection.
- Assignment-syntax calls: the binder mechanism and what `GetSymbolInfo` and `GetOperation` return are in `.claude/rules/symbol-resolution.md` (Property-style setter calls). They were probed on SDK 18.0.41 for the named, bare and `this` receivers.
- Object names are unique per kind within an app, also across namespaces (AL0197, `SourceModuleSymbol.CheckForDuplicateNames`, the same from 12.0 to 30.0). Across apps the name only has to be unique within a namespace, while the object ID has to be unique across the referenced apps (AL0264).
- `local` accessibility depends on the call form, not only on the calling object (`AccessCheck.IsNonPublicMemberAccessible`): any member access other than `this` fails with AL0161 inside the declaring object too, and nested scopes (data item triggers, the request page) can call the object's local procedures bare. Probed on SDK 30.0.
- `CurrPage`, `CurrReport`, `CurrXmlPort` and `CurrQuery` expose built-in methods only: `AccessCheck.IsMemberAccessible` rejects every user procedure on them with AL0161, whatever its accessibility. Read in 12.0, 14.0, 15.0 and 30.0; `CurrPage` and `CurrReport` with an internal procedure compiled to AL0161 on SDK 30.0.
- `SemanticModel.GetDeclaredSymbol` on an object syntax looks the object up by `Identifier.ValueText` (`SyntaxTreeSemanticModel.GetDeclarationName`), which keeps the quotes of a quoted name. The keyed `GetMembers(name)` then finds nothing and `GetDeclaredMember` falls back to `GetMembersUnordered()` on the containing namespace, a linear scan over the merged namespace with the dependencies' objects in it, on every call. The result is still correct. Read in 12.0 and 30.0.

## Test notes

- The `internalsVisibleTo` case needs a manifest: `CreateFixtureWithInternalsVisibleTo` injects an `app.json` through `MemoryFileSystem`, and the other cases keep the plain fixture so they compile without one. Dropping the `app.json` from that fixture makes the case fail, which proves the manifest is read.
- LC0052 and LC0053 tests share the analyzer class but live in separate test folders, one per diagnostic ID.
- `ImplementsInterfaceMethod` (an internal procedure implementing a public interface method) is skipped from SDK 30 with `SkipTestIfVersionIsTooHigh`. The compiler has gated `WRN_ERR_InternalMethodCannotImplementInterface` on `RuntimeVersion.Spring2027` since at least SDK 18 (`ErrorFacts.GetWarningErrorLimit`, `CodeunitObjectMembers`), but SDK 30 is the first whose default runtime is Spring2027 (30.0), so the harness compiles the fixture with error AL0921 there. An internal procedure implementing an `Access = Internal` interface stays warning-free on every runtime.
- Quoted-name fixtures: `QuotedProcedureName` (LC0052 NoDiagnostic) references quoted internal procedures of a table and a tableextension from a page; `QuotedProcedureNameSelfCall` and `QuotedProcedureNamePropertySyntaxSetter` cover the bare self call and the setter fallback, because the name pre-filter guards every reference path, including `GetMethodInvokedByAssignmentSyntax`. The two fixtures that declare the tableextension next to its table are skipped below runtime 13.0 (AL0334). `QuotedObjectName` (LC0053 HasDiagnostic) pairs an unquoted and a quoted procedure in a quoted-name codeunit, so the unquoted one isolates the same-object check from the name pre-filter; `UsedInOtherObjectOnlyQuotedObjectName` (LC0053 NoDiagnostic) guards the other direction: a quoted-name object's procedure called only from another object gets no LC0053.
- `PropertySyntaxSetterThis` uses `this` and is skipped below runtime 14.0 with `SkipTestIfVersionIsTooLow`. The LC0053 pair (`OnlyUsedInCurrentObjectPropertySyntax`, `UsedInOtherObjectOnlyPropertySyntax`) proves the same-object versus other-object classification sees the assignment-syntax call. `PropertySyntaxShadowedByVariable` guards the other direction: a same-named local assigned with `:=` binds as an assignment and must not count.
