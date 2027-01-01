---
paths:
  - "src/ALCops.*/Analyzers/**"
  - "src/ALCops.*/CodeFixes/**"
  - "src/ALCops.Common/Extensions/SemanticModelExtensions.cs"
---

# Symbol resolution and canonical names

How to get from syntax or operations to symbols, and which SDK members are misleading.

## Symbols, never text

`syntax.ToString()`, `Identifier.ValueText` and friends are case-sensitive, whitespace-dependent, and miss implicit conversions; the source spelling need not match the canonical name. Resolve first (`IOperation.GetSymbolSafe()`, `SemanticModel.GetSymbolInfo()`, `SemanticModel.GetDeclaredSymbol()`), then compare symbols (`symbol.Equals(other)`) or their compiler-resolved `Name` and `Kind`. When a text fallback is unavoidable (a variable name from `IConversionExpression.Syntax` when `GetSymbolSafe()` is null), call `.UnquoteIdentifier()` (`Microsoft.Dynamics.Nav.CodeAnalysis.Utilities`) on the `ValueText` first: AL identifiers may be quoted (`"My Table"`), `ValueText` keeps the quotes, `ISymbol.Name` does not.

## Getting a SemanticModel

- `SyntaxNodeAnalysisContext` and `CodeBlockAnalysisContext` expose `SemanticModel` directly.
- `SymbolAnalysisContext`: `ctx.Compilation.GetSemanticModel(symbol.DeclaringSyntaxReference.GetSyntax(ct).SyntaxTree)`.
- `OperationAnalysisContext` exposes only `Compilation`; the bound operation tree already carries symbols, so you rarely need one.
- `Compilation.GetSemanticModel` is **uncached** (a new model per call). Obtain it once per callback, not per node.

## Which API resolves what

| Method | Purpose |
|---|---|
| `GetDeclaredSymbol(node)` | The symbol a declaration node introduces (objects, methods, fields, variables, properties). Cheap for methods: it resolves the signature without binding the body. |
| `GetSymbolInfo(node)` | The symbol a reference resolves to. `CandidateSymbols` holds the overloads when binding failed. |
| `GetOperation(node)` | The bound operation tree; `IOperation.Type` is how you get a type. Expensive outside `CodeBlockAction` (`analyzer-performance.md`). |
| `GetTypeInfo(node)` | **Internal** in this SDK. Use `GetOperation(node)?.Type`, or switch on `GetSymbolInfo`: `IVariableSymbol.Type`, `IParameterSymbol.ParameterType`, `IMethodSymbol.ReturnValueSymbol?.ReturnType`. |

Not every node resolves:

| Node | `GetDeclaredSymbol` | `GetSymbolInfo` | Canonical name via |
|---|---|---|---|
| `PropertySyntax` | `IPropertySymbol` | no | `PropertyKind.ToString()` |
| `PropertyNameSyntax` | no | `IPropertySymbol` | `PropertyKind.ToString()` |
| `EnumPropertyValueSyntax`, `SimpleNamedDataTypeSyntax`, `MemberAttributeSyntax` | no | no | dictionaries: `PropertyAccessor` option names, `NavTypeKind` names, `EnumProvider.AttributeKind.CanonicalNames` |
| `IdentifierNameSyntax`, `QualifiedNameSyntax` | no | various | `ISymbol.Name` |
| `TriggerDeclarationSyntax` | `IMethodSymbol` | no | `IMethodSymbol.Name` |
| `FieldSyntax` | `IFieldSymbol` | no | user-defined; `Name` is source |

`IPropertySymbol.PropertyKind` is canonical; `Value`, `ValueText` and `Value.ToString()` are **source text** (the value is a `SourceOptionSymbol`). Only `PropertyKind.ToString()` is safe for the property name; enum property values need the `PropertyAccessor` dictionary.

### Canonical enum property values (`PropertyInfoLookup`)

`PropertyInfoLookup.Lookup(SymbolKind, PropertyKind)` returns an `EnumPropertyTypeInfo` whose `Options` carry the canonical names of enum property values (`Access = Public`, `PageType = Card`). The types are internal, so `ALCops.Common/Reflection/PropertyAccessor.cs` reads them via reflection once, merging options across all `SymbolKind`s (a few kinds such as `Access`, `Subtype` and `Type` differ per symbol kind). New SDK enum properties are discovered automatically. Wrap assembly scans in `try/catch (ReflectionTypeLoadException)`: some SDK types fail to load. Other canonical sources: property names via `PropertyKind.ToString()`, data types via `NavTypeKind` names, attributes via `EnumProvider.AttributeKind.CanonicalNames`, user identifiers via `GetSymbolInfo().Symbol.Name`.

## Batching identifier resolution

When many identifiers may refer to the same symbol, group by `Identifier.ValueText` (ordinal), resolve one representative per group with `GetSymbolInfo`, and apply the result to the group. See `CasingMismatch` in FormattingCop.

## Operation-level resolution

Inside an operation tree prefer `IOperation.GetSymbolSafe()` (a type check) over `GetSymbolInfo` (a semantic query).

**`GetSymbolSafe()` exists because the SDK's `GetSymbol()` throws.** `OperationExtensions.GetSymbol()` switches on `OperationKind.FieldAccess` and casts to `IFieldAccess`, but `BoundApplicationObjectAccess` (`DATABASE::X`, `CODEUNIT::X`, `TABLE::X`, and the other object-access forms) and the internal `BoundObjectAccess` report that kind without implementing the interface: `InvalidCastException`. `ALCops.Common/Extensions/OperationExtensions.cs` returns `IApplicationObjectAccess.ApplicationObjectTypeSymbol` for the first, null for any other `FieldAccess`-kind operation that is not an `IFieldAccess`, and delegates otherwise, with no try/catch on the happy path. Microsoft's CodeCop 243 sidesteps the same bug by casting to `IApplicationObjectAccess` directly.

**Unwrap `IConversionExpression`.** Arguments are often wrapped in an implicit conversion whose own symbol is null; fall back to `conversion.Operand.GetSymbolSafe()` (`TransferFieldsSchemaCompatibility`, `PossibleOverflowAssigning`, `UsePartialRecordsForLoops`, `UnnecessaryRecordParameterInMethodCall`).

**Compound assignments bind as plain assignments.** `Binder.BindCompoundAssignmentStatement` returns a `BoundAssignmentStatement` (same from the SDK 12 floor to SDK 30), so `x += 1` arrives as an `IAssignmentStatement` whose `Syntax` is a `CompoundAssignmentStatementSyntax`, and an `OperationKind.CompoundAssignmentStatement` registration or a `VisitCompoundAssignmentStatement` override never fires.

**Same-module check.** "Defined in the developer's own app" is `ctx.ContainingSymbol.ContainingModule == targetMethod.ContainingModule` (reference equality; the compiler creates one module object per app). Do not compare app ids or names.

## Property-style setter calls

A procedure with exactly one parameter can be called with assignment syntax: bare `Proc := Value`, named receiver `Obj.Proc := Value`, and `this.Proc := Value`. The parameter type is not restricted. Compound assignment has no call form (`Obj.Proc += 1` binds the target as an assignable value, so a method there is a compile error), and the getter form without parentheses (`X := Obj.Proc`) is an ordinary invocation that `GetSymbolInfo` resolves.

`Binder.BindAssignmentStatement` (`Microsoft.Dynamics.Nav.CodeAnalysis/*/Microsoft.Dynamics.Nav.CodeAnalysis/Binder.cs` in `../nav-sdk-source`; the same logic from the SDK 12 floor to SDK 30) binds the target non-invoked; when that yields a call to a method with one parameter it rebinds the statement as an invocation with the source as the argument, wrapped in a `BoundExpressionStatement`. The `BoundCall`'s `Syntax` is the `AssignmentStatementSyntax`, not an `InvocationExpressionSyntax`. What each API returns:

| Query | Result |
|---|---|
| `GetSymbolInfo` on the procedure identifier or the member access | `Symbol` is null; the method is the only `CandidateSymbols` entry, with `CandidateReason.OverloadResolutionFailure` |
| `GetOperation(assignmentStatement)` | the `IInvocationExpression` itself (the lowest bound node for that syntax), with `TargetMethod` set to the procedure |
| An `OperationKind.AssignmentStatement` registration or `VisitAssignmentStatement` | never sees it: the statement is not an `IAssignmentStatement` |
| An `OperationKind.InvocationExpression` registration or `VisitInvocationExpression` | sees it like any other call, with `.Syntax` the assignment statement |

So operation-based rules get setter calls for free, and syntax-based rules that resolve user-procedure calls through `GetSymbolInfo` (identifier or member-access walks, `InvocationExpressionSyntax` walks) miss them. When `GetSymbolInfo(...).Symbol` is null, fall back to `semanticModel.GetMethodInvokedByAssignmentSyntax(node, ct)` (`ALCops.Common/Extensions/SemanticModelExtensions.cs`). It accepts the bare identifier, the member access or the member-access name, and binds the statement whenever the node is an assignment target; it does not re-check `GetSymbolInfo`, so gate it on the null `Symbol` at the call site. The bind then happens only for assignment targets whose symbol is null (setter calls, and unresolved targets in invalid code); ungated, every resolved variable or field assignment would pay it too. Do not read `CandidateSymbols` instead: they are overload-resolution-failure candidates, not the binder's chosen method. Fixtures: `testing.md`.

## Method symbols

`IMethodSymbol.LocalVariables` (`IVariableSymbol.Name`, `.Type`) and `.Parameters` (`IParameterSymbol.Name`, `.ParameterType`, `.IsVar`) come pre-typed from `GetDeclaredSymbol(methodSyntax)`; `ReturnValueSymbol` (`.ReturnType`, `.IsNamed`) is the possibly named return value. This is the basis of the variable-map pattern in `analyzer-performance.md`.

Facts about method symbols that look discriminating but are not:

- **Bad calls.** When binding fails, a single candidate keeps the real `IMethodSymbol`; several candidates yield an `ErrorMethodSymbol` (`MethodKind.Method`, `Name` = callee, `ContainingSymbol` = receiver type or the first candidate's type). The result is still a `BoundCall : IInvocationExpression` with `IOperation.IsInvalid == true`; `GetSymbolInfo(...).CandidateSymbols` returns the original overloads. Branch on `IsInvalid` and receiver kind, not on symbol type. `IArgument.Parameter` is null for every argument of such a call, also for the arguments that are right: read it through a null check (`a.Parameter is { IsVar: true }`), or the analyzer throws while the developer is still typing the call. Pin it with an `InDocumentWithErrors` fixture (`testing.md`).
- **`Location` is null for more than built-ins.** `ReferenceMethodSymbol` (procedures from referenced apps) has null `DeclaringSyntaxReference` and `Location`, as do built-ins and `ErrorMethodSymbol`; `IsSynthesized` is not overridden. None of these separate "built-in" from "external procedure".
- **A non-null `DeclaringSyntaxReference` can point outside the compilation.** In a multi-project workspace, procedures of a project-referenced app are source symbols: their syntax reference is set, but its tree belongs to that app's compilation. `GetSemanticModel`, `GetSymbolInfo`, `GetDeclaredSymbol` and `ReportDiagnostic` on such a tree throw (`GetOperation` returns null), and the executor turns the exception into `AD0001`. Before binding syntax reached through another symbol, check `compilation.ContainsSyntaxTree(tree)` and treat a foreign tree like a symbol-only dependency.
- **Built-in identity is class plus method, not name.** `MethodKind.BuiltInMethod` plus a name can match a future built-in on another class; anchor classification to the exact built-in class (`Dialog`, `Table`, `FieldRef`, and so on) and method. See `FlowTerminatingBuiltIns` in Common. Bare `Error(...)` is a static built-in on the internal `Dialog` class; the `Table` and `FieldRef` built-in classes have `NavTypeKind.None`, so `NavTypeKind` cannot anchor a clean binding.
- **A bare built-in name can be a user procedure.** The compiler's collision check (`ObjectMembers.CheckIfBuiltInMemberIsColliding`; AL0755, an error AL0754 from runtime 15.0) compares *metadata* names, and built-in members carry an `AL` prefix there (`ALCount`, `ALFieldError`), so only a member literally named `AL<BuiltIn>` collides; it never checks extension objects. A codeunit can declare `FieldError()`, a table can declare `Count(): Integer` or overload the built-in with `FieldError(Value: Code[20])`, which then wins overload resolution. Classify the bound method, not the name.

## Key symbol interfaces

| Interface | Members you will need |
|---|---|
| `IVariableSymbol` | `Name`, `Type`, `VariableKind` |
| `IParameterSymbol` | `Name`, `ParameterType`, `IsVar`, `Ordinal` |
| `IMethodSymbol` | `Name`, `MethodKind`, `LocalVariables`, `Parameters`, `ReturnValueSymbol`, `ContainingModule` |
| `IRecordTypeSymbol` | `BaseTable`, `Temporary`, `OriginalDefinition` (the `ITableTypeSymbol`); see `receiver-forms.md` |
| `ITableTypeSymbol` | `Id`, `Name`, `TableType` |
| `IApplicationObjectTypeSymbol` | `Kind`, `Id`, `Name`, `GetMembers()`, `GetProperty()` |
| `IApplicationObjectExtensionTypeSymbol` | `Target` (the extended object). Implemented by table, page, report, enum, permissionset and profile extensions and by page customizations (`IPageCustomizationTypeSymbol : IPageExtensionBaseTypeSymbol`, like `IPageExtensionTypeSymbol`); the profile extension interface is internal, so identify profile extensions by `SymbolKind.ProfileExtension`, and the permissionset extension symbol also implements `IPermissionSetSymbol`, so an `is IPermissionSetSymbol` test matches both. |

Interfaces and control add-ins implement `IObjectTypeSymbol` but not `IApplicationObjectTypeSymbol`, so `GetContainingApplicationObjectTypeSymbol()` returns null for them; resolve the application object first, then fall back to the object type. Request pages are `IObjectTypeSymbol` with `Local` accessibility.

## Comparing AL names: `SemanticFacts`

AL is case-insensitive. Use the SDK's `SemanticFacts` (`Microsoft.Dynamics.Nav.CodeAnalysis`) so intent is explicit and matches Microsoft's CodeCops:

| Scenario | Use |
|---|---|
| Equality, non-null | `SemanticFacts.IsSameName(a, b)` |
| Equality, nullable (`SyntaxToken.ValueText`) | `a.IsSameName(b)` (`ALCops.Common.Extensions.StringExtensions`; false when either is null) |
| Set, dictionary, GroupBy comparer | `SemanticFacts.NameEqualityComparer` |
| StartsWith, EndsWith, Contains, IndexOf | `SemanticFacts.NameEqualityComparison` |
| Sorting | `SemanticFacts.NameComparer` |

Keep `OrdinalIgnoreCase` (or the documented culture compare) for non-AL text: property values (`"Always"`, `"#All"`), file paths, diagnostic ids, translation keys, user-configured affix lists, permission character strings, and FC0004's `NaturalStringComparer` (`InvariantCultureIgnoreCase`, matching AZ AL Dev Tools).
