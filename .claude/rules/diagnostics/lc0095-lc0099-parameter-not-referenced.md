---
paths:
  - "src/ALCops.LinterCop/**/ParameterNotReferenced*"
  - "src/ALCops.LinterCop.Test/Rules/ParameterNotReferenced/**"
---

# LC0095 / LC0099: ParameterNotReferenced

## Purpose

Flags parameters that are declared but never referenced in the procedure body.

- **LC0095** covers non-subscriber methods (internal/public procedures), extending CodeCop AA0137. Severity Warning.
- **LC0099** covers event subscriber parameters that are declared but never referenced in the subscriber body. Severity Info.

Both IDs are emitted by the single analyzer class `ParameterNotReferenced` and fixed by the shared `ParameterNotReferencedCodeFixProvider` (removes the parameter from the signature).

Registers `CodeBlockAction`; main type `ParameterNotReferenced` (descriptor selected by `method.IsEventSubscriber()`).

## Design decisions

| Decision | Rationale |
|---|---|
| Two IDs with different severities from one analyzer and one CodeFix provider ([#425](https://github.com/ALCops/Analyzers/issues/425)) | Event subscriber signatures are often scaffolded with optional parameters, so LC0099 reports at Info while LC0095 stays Warning; the shared implementation keeps detection and fixes identical. |
| References are resolved through the operation tree: a parameter is referenced when an `IParameterReferenceExpression.Parameter` in the bound body equals it, or through the two fallbacks in the rows below (an identifier resolved by `GetSymbolInfo` inside expressions the walker cannot enter, and the name alone when no symbol comes back); a case-insensitive name scan (`SemanticFacts.NameEqualityComparer`) runs first, and binding is skipped only when no parameter name appears in the body. Otherwise the body is bound once (pre-computed for a `CodeBlockAction`, see `analyzer-performance.md`) and walked until every name-matched candidate is confirmed, which ends early in the common case where parameters are used near the top | An identifier with the parameter's name may be a field, method or member name (`MyTable.Name`, a `SetRange` field argument), which hid unused parameters. |
| When `GetOperation` returns null or the bound body `IsInvalid`, the name-scan result stands | Binding errors propagate up to the block, and references under invalid nodes (a call on a record of an unresolved table) are missing from the tree; reporting from it would flag parameters that are used. |
| A global reference confirms a candidate only through the receiver of a member access (`OtherPage.MyProtectedVar`): the walker binds that receiver and visits its operation | The implicit `Rec` receiver of a bare record call carries the whole object as its syntax, so scanning it found the parameter's own declaration and confirmed every candidate; ignoring global references altogether would report a parameter whose only use is a `protected var` access. `IGlobalReferenceExpression.Instance` is missing from the 12.0 SDK, so the receiver is bound from syntax. A global in it may share the parameter's name (`this.Helper.MyGlobal`), so a name match is not enough. `GetOperation` can return null (it swallows binder exceptions, and not every bound node is an `IOperation`); the identifiers of the receiver are then resolved as in the next row. |
| Inside `is`, `as` and conditional expressions, each identifier with a candidate's name is resolved through `GetSymbolInfo` and confirms only when the symbol is that parameter; the name alone decides only when no symbol comes back | The walker cannot descend into these expressions, and a field, global or enum type in them may share the parameter's name. An unresolved identifier may still be the parameter, so it stays silent. |
| `VisitEnumTypeAccess` confirms nothing | It covers only the type name in `Enum::Status::Open`; in `Status::Open` a parameter `Status` binds as a parameter reference under the option access. |

### Receiver-form verdicts

Two questions per form: does a field, method or global that merely shares the parameter's name keep an unused parameter reported (`HasDiagnostic`), and does a real reference through the form count as a use (`NoDiagnostic`).

| Form | Verdict | Fixture |
|---|---|---|
| Field of a named variable, namespaced type | ok | `ParameterNamedLikeAccessedField`, `FieldAccessNamespacedNamedVariable` |
| Field through `Rec`, `this` in table and tableextension | ok | `FieldAccessRecSelf`, `FieldAccessThisSelf`, `FieldAccessRecSelfInTableExtension`, `FieldAccessThisSelfInTableExtension` |
| Bare field with the parameter's name | n/a: the name binds to the parameter | |
| Bare record method beside a `Rec` field, table and tableextension | ok | `FieldAccessBesideBareSelf`, `FieldAccessBesideBareSelfInTableExtension` |
| Field through `Rec` on page, pageextension, request page | ok | `FieldAccessPageRec`, `FieldAccessPageExtensionRec`, `FieldAccessRequestPageRec` |
| Field through `this.Rec` on page, request page | ok; does not compile in a pageextension (AL0847) | `FieldAccessPageThisRec`, `FieldAccessRequestPageThisRec` |
| Same-named field argument, named variable | ok | `ParameterUsedAsSetRangeField` |
| Same-named field argument, `Rec` and `this` in table and tableextension | ok | `FieldArgumentRecSelf`, `FieldArgumentThisSelf`, `FieldArgumentRecSelfInTableExtension`, `FieldArgumentThisSelfInTableExtension` |
| Same-named field argument, bare in table and tableextension | n/a: the argument binds to the parameter and does not compile (AL0166) | |
| Same-named field argument, `Rec` and `this.Rec` in the page family | ok | `FieldArgumentPageRec`, `FieldArgumentPageThisRec`, `FieldArgumentPageExtensionRec`, `FieldArgumentRequestPageRec` |
| Same-named field argument, bare on page, pageextension, request page | fixed | `FieldArgumentPageBareSelf`, `FieldArgumentPageExtensionBareSelf`, `FieldArgumentRequestPageBareSelf` |
| Same-named field argument, bare in a report or xmlport procedure over the request page's `SourceTable` | fixed | `FieldArgumentReportBodyBareSelf`, `FieldArgumentXmlPortBodyBareSelf` |
| Same-named field argument, bare on an xmlport request page | fixed; the other forms take the report request page path | `FieldArgumentXmlPortRequestPageBareSelf` |
| Reportextension request page | n/a for `Rec` and bare (AL0161, AL0118); a named variable takes the named variable path | |
| Parameter that no identifier in the body names, bare call on a page | ok: reported without binding | `NeverNamedPageBareSelf`, `NeverNamedPageBareSelfWithoutParentheses` |
| Parameter named `Rec` on a page, bare call and `this.Rec` | ok; `this.Rec` fixed | `ParameterNamedRecPageBareSelf`, `ParameterNamedRecPageThisRec` |
| Global with the parameter's name through `this`, as the value or as a receiver | fixed | `GlobalNamedLikeParameterThis`, `GlobalReceiverNamedLikeParameterThis` |
| Enum type with the parameter's name, plain and namespaced | fixed | `EnumTypeNamedLikeParameter`, `EnumTypeNamedLikeParameterNamespaced` |
| Same-named enum type or field inside a conditional expression | fixed | `ConditionalEnumTypeNamedLikeParameter`, `ConditionalFieldNamedLikeParameter` |
| Same-named global through `this` as operand of `is` or `as` | fixed | `IsExpressionGlobalNamedLikeParameterThis`, `AsExpressionGlobalNamedLikeParameterThis` |
| Object id with the parameter's name (`Database::Customer`) | ok | `ObjectIdNamedLikeParameter` |
| Data item or xmlport element by name from an object procedure | ok | `FieldAccessReportDataItemNamed`, `FieldArgumentReportDataItemNamed`, `FieldAccessXmlPortElementNamed` |
| Procedure with the parameter's name, named variable and `this`, call and setter syntax | ok | `ProcedureNamedLikeParameterNamedVariable`, `ProcedureNamedLikeParameterThis`, `ProcedureNamedLikeParameterPropertySyntax`, `ProcedureNamedLikeParameterThisPropertySyntax` |
| Triggers (`TableNo` `OnRun`, data item, xmlport element) | n/a: triggers are exempt | |
| Use: parameter as field, record method or procedure receiver | ok | `ParameterUsedAsFieldReceiver`, `ParameterUsedAsFieldReceiverNamespaced`, `ParameterUsedAsModifyReceiver`, `ParameterUsedAsModifyReceiverWithoutParentheses`, `ParameterUsedAsProcedureReceiver` |
| Use: parameter as argument of a named, bare or `this` call | ok | `ParameterUsedAsArgumentNamedVariable`, `ParameterUsedAsArgumentBareSelf`, `ParameterUsedAsArgumentThis` |
| Use: setter syntax, parameter as value or receiver | ok | `ParameterUsedAsPropertyValueNamedVariable`, `ParameterUsedAsPropertyValueBareSelf`, `ParameterUsedAsPropertyValueThis`, `ParameterUsedAsPropertyReceiver` |
| Use: parameter as receiver of a `protected var` | ok | `ParameterUsedAsProtectedVariableReceiverPage`, `ParameterUsedAsProtectedVariableReceiverTable`, `ParameterUsedAsProtectedVariableReceiverReport`, `ParameterUsedAsProtectedVariableReceiverPageExtension`, `ParameterUsedAsProtectedVariableReceiverTableExtension`, `ParameterUsedAsNestedProtectedVariableReceiver` |
| Use: parameter beside a same-named enum type, as `::` qualifier, as enum method receiver | ok | `ParameterUsedBesideSameNamedEnumType`, `ParameterUsedAsEnumValueQualifier`, `ParameterUsedAsOptionValueQualifier`, `ParameterUsedAsEnumMethodReceiver` |
| Use: parameter inside `is`, `as` or a conditional expression | ok | `ParameterUsedInIsExpression`, `ParameterUsedInAsExpression`, `ParameterUsedInConditionalExpression`, `ConditionalParameterBesideSameNamedEnumType`, `ConditionalParameterUsedAsEnumValueQualifier`, `ConditionalParameterUsedAsFieldReceiver` |
| Use: parameter assigned to the same-named field | ok | `ParameterAssignedToSameNamedFieldRecSelf`, `ParameterAssignedToSameNamedFieldThisSelf`, `ParameterAssignedToSameNamedFieldPageRec` |
| Use: parameter as value in a bare record call | ok | `ParameterUsedAsFilterValueBareSelf`, `ParameterUsedAsFilterValueBareSelfInTableExtension`, `ParameterUsedAsFilterValuePageBareSelf`, `ParameterUsedAsFilterValuePageExtensionBareSelf`, `ParameterUsedAsFilterValueRequestPageBareSelf` |
| CodeFix: procedure called bare, through `this` or a named variable | by design: only the signature changes, the calls keep their arguments | `RemoveParameterCalledBareSelf`, `RemoveParameterCalledThisSelf`, `RemoveParameterCalledNamedVariable` |
| CodeFix: parameter named like a field of a bare record call on a page | ok | `RemoveParameterNamedLikeFieldPageBareSelf` |

## Deliberate non-reports

- Local methods: CodeCop AA0137 already covers them; avoids duplicate diagnostics.
- Interface implementations: the parameters are contractually required.
- Default interface method bodies (runtime 18.0): the interface declares the contract for all implementers, and defaults are typically no-op hooks or overload bridges that ignore a parameter by design (Microsoft's PEPPOL Tax Info Provider interface, w1-29, ships one of each). A codeunit that overrides a default method is already covered by the interface-implementation exemption, also when the interface comes from a dependency app.
- Handler functions (`MessageHandler`, `ConfirmHandler`, ...): platform-enforced signatures, detected through reflection on `MethodSymbol.IsHandler`.
- ErrorInfo/Notification `AddAction` callbacks: a single `ErrorInfo`/`Notification` parameter on a public/internal codeunit method is required by the platform API.
- Triggers: platform-defined signatures.
- Event declarations: the parameters define the subscriber contract.
- Obsolete methods: no value in modifying deprecated code.

## SDK facts

- `OperationWalker` does not descend into `IIsExpression`, `IAsExpression`, `IConditionalOperatorExpression` (SDK 14+), the test page accesses (`ITestPartAccess`, `ITestFilterAccess`, `ITestFilterFieldAccess`), `IPagePartAccess`, `IQueryElementAccess`, `IQueryDataItemAccess`, `ITableKeyAccess`, `ITableFieldGroupAccess`, the report accesses (`IReportLabelAccess`, `IReportDataItemAccess`, `IReportColumnAccess`, `IReportLayoutAccess`) or `IXmlPortNodeAccess`: they fall to `DefaultVisit`. `IOperation` has no `Children`. The access kinds have visit methods at the 12.0 floor, so the walker overrides them to visit their `Instance`. Is/as/conditional do not exist in the netstandard SDK the analyzer compiles against, so only they (and operand-free leaves) go through a `DefaultVisit` override that resolves the identifiers in the node's syntax. `GetSymbolInfo(SyntaxNode)` accepts any expression node at the 12.0 floor, and the semantic model's bound-node map covers the operands of all three expressions from 14.0, where they first parse.
- A default-bodied interface method has the interface type symbol as its `ContainingSymbol` (the SDK's own `MethodSymbol.IsDefaultInterfaceMethod` tests `ContainingSymbol.Kind == SymbolKind.Interface`, nav-sdk-source v30.0.44.47290-prerelease `Microsoft.Dynamics.Nav.CodeAnalysis/net10.0/Microsoft.Dynamics.Nav.CodeAnalysis.Symbols/MethodSymbol.cs:96`), so the analyzer checks `ContainingSymbol is IInterfaceTypeSymbol`, which exists at the 12.0 floor. `IMethodSymbol.IsOptional` would say the same but is missing from the 12.0 (netstandard) SDK. Below runtime 18.0 an interface method has no body, so the check needs no runtime gate.
- `ObjectBinder.MakeGlobalMap` builds the implicit `Rec` receiver of pages, request pages, reports and xmlports once per object, as a `BoundGlobal` whose `Syntax` is the object's `DeclaringSyntaxNode`; an explicit `Rec` or `this.Rec` carries its own expression as syntax.
- A `protected var` of a page, table or report is reachable through a variable of the same object type, in the object and in its extensions (`Other.MyGlobal`); it binds to an `IGlobalReferenceExpression` whose syntax is the whole member access. Codeunits and xmlports cannot declare one (AL0676), and an unprotected global is out of reach (AL0161).

## Test notes

- `RequireMinimumVersion("13.0")` on all tests: `IMethodSymbol.IsLocal` is only reliable from SDK v13.
- That gate also covers the extension fixtures whose target is declared in the same file. Fixtures that use `this`, `is`/`as` or the conditional expression are gated at 14.0.
- The default-interface-method tests (`*DefaultInterfaceMethod`, `NoDiagnosticWithDependencyProject`) are gated at 18.0: default bodies need runtime 18.0 and the harness compiles at the SDK's current release. The dependency case puts the interface in a `DependencyProjects` workspace project.
- Fixture sets include `HasFixAll/` (multi-parameter, comments, pragmas, mixed procedure kinds) and `NoFix/` (conditional-compilation parameter).

## CodeFix: ParameterNotReferencedCodeFixProvider

| Decision | Rationale |
|---|---|
| Removes the parameter from the signature only; call sites are never rewritten | Call-site updates are complex and risky; the signature edit is deterministic. |
| No fix offered for a parameter that owns `#if`/`#else`/`#endif` trivia (diagnostic still reported) | Such a parameter can also own inactive branch text; removing it could silently delete or reformat inactive code. |
| One equivalence key per ID (`...RegularProcedure`, `...EventSubscriber`); FixAll derives the procedure kind from the key | FixAll on LC0095 must not touch subscribers and vice versa. |
| Custom `FixAllProvider` with a single-pass `RemoveNodes` instead of `WellKnownFixAllProviders.BatchFixer` | Multiple removals in one signature share the `ParameterListSyntax` ancestor; `BatchFixer` produces conflicting `ReplaceNode` edits and keeps only one, so only one of N parameters would be removed. See `.claude/rules/codefix-development.md`. |
| `RemoveNodes` with `KeepNoTrivia`; parameter-bound comments are dropped except those immediately preceding a preserved pragma | `SeparatedSyntaxList` handles separator removal correctly when nodes are removed as a set; a comment that annotates a pragma belongs with that pragma. |
| Pragma pairing: only balanced, active `#pragma warning` pairs that lie wholly inside the parameter list and wrap removed parameters exclusively are deleted; every other directive (pairs spanning retained parameters, the body or beyond the procedure, mismatched code lists, inactive branches) is transferred with its comments to the next remaining parameter | A directive attached to a removed parameter may have its matching partner on a neighbouring parameter or outside the procedure; deleting it would change the diagnostic scope of unrelated code. |
| Fall back to `GetDocumentDiagnosticsAsync` when `fixAllSpans` is empty | The `Optional<ImmutableArray<TextSpan>>` HasValue-with-empty quirk; see `.claude/rules/codefix-development.md`. |
