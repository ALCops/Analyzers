---
paths:
  - "src/ALCops.ApplicationCop/**/RestClientInitializeWithHttpClientHandler*"
  - "src/ALCops.ApplicationCop.Test/Rules/RestClientInitializeWithHttpClientHandler/**"
---

# AC0035: RestClientInitializeWithHttpClientHandler

## Purpose

Reports a `Codeunit "Rest Client"` variable that is used or initialized without a custom `"Http Client Handler"`: `Initialize`/`Create` without a handler argument, with the System Application's default codeunit 2360 `"Http Client Handler"`, or no initialization at all before use. Such a client sends through the System Application, so the external-call permission, outgoing web-service telemetry and test mocking belong to the System Application instead of the calling app. AC0033 checks that the app has a handler at all; this rule checks that each variable receives one.

Registers `RegisterSymbolAction` on Codeunit, Table, TableExtension, Page, PageExtension, Report, ReportExtension, Query and XmlPort; main type `TrackedWalker` (an `OperationWalker` per root, sharing one `RootState`).

## Design decisions

| Decision | Rationale |
|---|---|
| Roots are locals (any method or trigger body) and globals of the object (not those of its request page, see Known issues); parameters and return values are never roots | The caller owns a parameter's initialization and the callee of a return value decides what to do with it; reporting them would flag every helper that receives a ready client. |
| Good = an argument bound to an `Interface "Http Client Handler"` parameter whose static type is not codeunit 2360 `"Http Client Handler"` (id and name) | Interface-typed values, factory results, parameters and codeunits from any app cannot be proven to be the default handler; tracing their origin was rejected as unbounded. |
| Silence (root becomes unknown) when it is passed to anything not followable (another object, a method without source, an interface method, an event, a built-in such as `Clear`), assigned from anything but `Root.Create(...)`, assigned to another variable, returned via `exit`, or an invocation on it is invalid | Past those points the rule no longer sees every call on the instance; reporting anyway was rejected because it would flag clients initialized elsewhere. |
| A root passed to a procedure declared inside the same object syntax is followed into the callee, `var` and by-value alike, unlimited depth, each callee parameter walked at most once per root (cycle-safe and linear on diamond-shaped call graphs) | Codeunit variables are reference types, so a by-value callee initializes the caller's instance too. Containment is checked on syntax (same tree, span contains the callee), not by comparing `GetContainingApplicationObjectTypeSymbol()`, which is null for request-page procedures. |
| Location: the first default `Initialize`/`Create` found directly on the root; otherwise the variable's name | The call is where the fix goes. A default call inside a followed callee reports at the root's declaration, because the callee's call also serves other callers. |
| A default call is reported even when a good call exists elsewhere on the same root | `Initialize()` after `Initialize(MyHandler)` replaces the handler; ordering analysis was rejected as too costly for the gain. |
| No ordering analysis and no request-method list: any other member invocation marks the root used | A list of `Get`/`Post`/`Send`... would miss new members; "used before initialization" order is not tracked (a good initialization anywhere counts). |
| Roots discovered on symbols (`LocalVariables`, `GetMembers()`), with a body-text pre-filter only for globals | A declaration can spell the type `Codeunit 2350`, so text cannot find roots; a reference to a global always spells its name, so skipping bodies that do not contain it is sound and saves binding. |
| One symbol action per object instead of a code-block action | A global's initialization and use live in different bodies; a per-object callback analyzes and reports in one place (`sdk-analysis-scope.md`) and binds only objects that declare a root. |
| `DescendKinds` and the member descent are copied from `RequiredInterfaceImplementation` instead of shared through Common | Two call sites do not yet justify a Common helper; extracting one is a follow-up that touches both analyzers. |
| Warning, enabled by default, `Category.Design`, no settings, no CodeFix, no version gate | Same impact class as AC0033; the right handler codeunit cannot be generated; every SDK member used exists at ns2.0 / AL 12.0 (`../nav-sdk-source` at the 12.0 tag). |

### Receiver-form verdicts

The axis is the call to a procedure of the same object that receives the tracked variable. Fixtures named `PassedNeverInitialized*`, and `GlobalThisPassedNeverInitialized`, are in `HasDiagnostic/` and report only when the call is followed and the callee's parameter is matched; `PassedToSetup*` are the `NoDiagnostic/` counterparts of the former, where the callee initializes with a handler. The other `GlobalThis*` fixtures follow no call: they pin that a global reached through `this.` is recognised as the tracked variable, and are in `HasDiagnostic/` unless noted.

| Form and context | Verdict | Fixture |
|---|---|---|
| Bare, `Rec`, `this` in a table | ok | `PassedNeverInitializedBareSelf`, `...RecSelf`, `...ThisSelf`; `PassedToSetup*` pairs |
| Bare, `Rec`, `this` in a tableextension, procedure declared in the extension | ok | `PassedNeverInitializedBareSelfInTableExtension`, `...RecSelfInTableExtension`, `...ThisSelfInTableExtension`; `PassedToSetup*` pairs |
| Bare, `Rec`, `this` in a tableextension, procedure declared in the target table | by design, not followed (another object) | `NoDiagnostic/PassedToTargetTableBareSelfInTableExtension`, `...RecSelfInTableExtension`, `...ThisSelfInTableExtension` |
| Bare in a pageextension or reportextension, procedure declared in the extended page or report | by design, not followed (another object) | `NoDiagnostic/PassedToTargetPageBareSelfInPageExtension`, `NoDiagnostic/PassedToTargetReportBareSelfInReportExtension` |
| Bare, `this` in a codeunit | ok | `LocalPassedToSameObjectProcedureNeverInitialized`, `ThisReceiverProcedureCall` |
| Bare, `this` on a page, pageextension, request page, own procedure | ok | `PassedNeverInitializedPageBareSelf`, `...PageThisSelf`, `...PageExtensionBareSelf`, `...PageExtensionThisSelf`, `...RequestPageBareSelf`, `...RequestPageThisSelf`; `PassedToSetup*` pairs |
| Request page calling a procedure of its report | ok | `PassedNeverInitializedRequestPageToReportProcedure` |
| Bare, `this` in a report | ok | `PassedNeverInitializedReportBareSelf`, `...ReportThisSelf`; `PassedToSetup*` pairs |
| Bare in a report data item trigger, report procedure | ok | `PassedNeverInitializedReportDataItemBareSelf`; `PassedToSetup*` pair |
| Bare in a reportextension and on its request page | ok | `PassedNeverInitializedReportExtensionBareSelf`, `...ReportExtensionRequestPageBareSelf` |
| Bare in an xmlport and on its request page | ok | `PassedNeverInitializedXmlPortBareSelf`, `...XmlPortRequestPageBareSelf` |
| `this` in a reportextension, xmlport | same path, not pinned | none |
| `Rec`, `this.Rec`, implicit `Rec` on a page; `Rec` on a request page: procedure of the source table | by design, not followed (another object) | `NoDiagnostic/PassedToPageRec`, `PassedToPageThisRec`, `PassedToPageRecBareSelf`, `PassedToRequestPageRec` |
| `Rec` in a `TableNo` codeunit `OnRun` | by design, not followed (another object) | `NoDiagnostic/PassedToOnRunRec` |
| Procedure of a data item's or xmlport table element's record | by design, not followed; same path as a named variable of another object | `NoDiagnostic/PassedToOtherObjectProcedure` |
| `CurrPage.Proc(...)`, `CurrReport.Proc(...)` | n/a: do not compile for an own procedure (AL0161; `CurrPage` on a request page AL0118) | none |
| Property-style setter `Proc := RestClient`: bare, `this.`, `Rec.` | ok | `PassedNeverInitializedPropertySyntaxBareSelf`, `...PropertySyntaxThisSelf`, `...PropertySyntaxRecSelf`; `PassedToSetup*` pairs |
| Property-style setter on another object | by design, not followed | `NoDiagnostic/PassedToOtherObjectPropertySyntax` |
| `RestClient.Initialize := Handler` | n/a: does not compile with the overloads of `Initialize` (AL0129) | none |
| Unqualified variable of the object's own type (`Self.Proc(...)`), table and codeunit | ok | `PassedNeverInitializedNamedVariable`, `...NamedVariableInCodeunit`; `PassedToSetup*` pairs |
| Namespaced own object: `Rec` and a fully qualified variable of the object's own type | ok | `PassedNeverInitializedNamespacedRecSelf`, `...NamespacedNamedVariable`; `PassedToSetup*` pairs |
| `this.<Global>` as receiver and argument | ok | `GlobalThisBareInitialize`, `GlobalThisUsedWithoutInitialization`, `GlobalThisPassedNeverInitialized`, `GlobalThisCreateWithoutHandlerAssigned`, `NoDiagnostic/GlobalThisInitializedWithHandler` |
| `this.<Global>` as assignment target | ok | `NoDiagnostic/GlobalThisAssignedFromFactory` |
| Client declared in the `var` section of a request page (report, reportextension, xmlport) | known limitation, never checked | `NoDiagnostic/RequestPageGlobalNotCollected`, `ReportExtensionRequestPageGlobalNotCollected`, `XmlPortRequestPageGlobalNotCollected` |

## Deliberate non-reports

- Parameters and return values of type `Codeunit "Rest Client"` (not roots).
- A root passed to `Clear` or any other built-in, to another object (including the source table of a page or request page, the `TableNo` table of a codeunit and the target object of an extension), an interface method or an event publisher (unknown).
- `Codeunit::"Rest Client"` object references without a variable.
- `array[n] of Codeunit "Rest Client"`, `List of [...]` and interface-typed variables: the variable type is not the codeunit symbol.
- A declared but never used root without an `Initialize`/`Create` call.
- Test and test-runner codeunits, obsolete objects and locals of obsolete procedures.

## Known issues

- A same-named codeunit 2360 from another module would count as the default handler (id and name match only); accepted.
- A client declared in the `var` section of a request page is never checked, also on a reportextension or xmlport request page: `AnalyzeObject` collects globals from the members of the top-level object only, while `CollectMethods` descends into request pages. Locals of request page procedures and triggers are checked. Collecting those globals too would widen the reported set. Tracked in [#813](https://github.com/ALCops/Analyzers/issues/813).
- A call that fails to bind (for example a root passed where an `Integer` is expected) makes the root unknown, so a default initialization reachable only through that call is not reported; the compiler error is the signal there.

## SDK facts

- `RestClient.Initialize;` without parentheses in statement position binds to an `IInvocationExpression` whose `Syntax` is the `MemberAccessExpressionSyntax` (verified with the `LocalInitializeWithoutParentheses` fixture, net10.0 SDK).
- `ISymbol.GetLocation()` on a local or global variable is the name identifier, not the whole declaration (verified by dumping fixture diagnostics).
- `IArgument.Parameter` is null when no parameter could be matched; arguments bound to an interface parameter are wrapped in `IConversionExpression`, so values are compared after `UnwrapConversions()`.
- The SDK has no `SymbolEqualityComparer`; `ISymbol.Equals` is the only equality contract.

## Test notes

- Every fixture that uses `this` is gated on 14.0; every tableextension, pageextension and reportextension fixture is gated on 13.0, because its target is declared in the same file. A `this` fixture in an extension carries both gates.
- Fixtures declare their own System Application stubs with the real ids (2350 `"Rest Client"`, 2360 `"Http Client Handler"`, 2358 `"Http Authentication Anonymous"`); no stub implements both interfaces, so `Initialize`/`Create` overloads resolve unambiguously. A user procedure named `Run` collides with the built-in codeunit `Run` (AL0440).
