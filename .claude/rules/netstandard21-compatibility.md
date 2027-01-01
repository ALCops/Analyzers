---
paths:
  - "src/ALCops.{ApplicationCop,DocumentationCop,FormattingCop,LinterCop,PlatformCop,TestAutomationCop,Common}/**"
---

# netstandard2.1 Backward Compatibility

All analyzer and common projects multi-target in CI: `netstandard2.1;net8.0;net10.0`. Several C# 9+ features and newer SDK APIs are unavailable in `netstandard2.1`. Code that compiles fine locally (net10.0 only) will fail in CI without conditional compilation guards; build every cop with `-p:ContinuousIntegrationBuild=true` before merging (see CLAUDE.md).

## C# language features that require guards

| Feature | Problem on netstandard2.1 | Guard pattern |
|---|---|---|
| `record` / `record struct` | CS0518: `IsExternalInit` is not defined | `#if NETSTANDARD2_1` with manual struct/class |
| `init` property accessors | CS0518: `IsExternalInit` is not defined | `#if NETSTANDARD2_1` with `set` accessor |
| `with` expressions on structs | Depends on `IsExternalInit` | Avoid or guard with `#if` |

## SDK API differences between target frameworks

Some `Microsoft.Dynamics.Nav.CodeAnalysis` APIs only exist in newer SDK versions (net8.0). When using these APIs, provide a netstandard2.1 fallback.

| API | Available in | netstandard2.1 workaround |
|---|---|---|
| `IFieldSymbol.Type` | net8.0 only | `fieldSymbol.OriginalDefinition.GetTypeSymbol()` (requires `using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols`) |
| `ThisExpressionSyntax`, `SyntaxKind.ThisExpression`, `IInstanceReferenceOperation` (AL `this`) | net8.0+ only | **Do not reference them at all** (a guard would silently drop `this` handling on the netstandard2.1 binary that serves AL 14.0 to 15.2). Resolve the receiver through the operation tree, which exists at the floor: `.claude/rules/receiver-forms.md`. |
| `IMethodSymbol.IsStatic` | net8.0+ (AL 16+) | `TargetMethod.ContainingSymbol is IClassTypeSymbol` whose name is not `"Table"` identifies a static built-in; see `GetReceiverTableType` in `OperationExtensions.cs`. |

### Pattern for `IFieldSymbol.Type`

Requires `using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;` for the `GetTypeSymbol()` extension method on netstandard2.1.

```csharp
#if NETSTANDARD2_1
var fieldType = fieldSymbol.OriginalDefinition.GetTypeSymbol();
if (fieldType?.NavTypeKind == EnumProvider.NavTypeKind.Blob)
    return;
#else
if (fieldSymbol.Type?.NavTypeKind == EnumProvider.NavTypeKind.Blob)
    return;
#endif
```

Existing examples:
- `ALCops.PlatformCop/Analyzers/RecordGetProcedureArguments.cs`
- `ALCops.PlatformCop/Analyzers/TransferFieldsSchemaCompatibility.cs`
- `ALCops.PlatformCop/CodeFixes/UsePartialRecordsForLoops.cs` (FieldAccessCollector)

## Required pattern for record types

Use `#if NETSTANDARD2_1` to provide a manual struct for the older target, and a `record struct` for net8.0+:

```csharp
#if NETSTANDARD2_1
    private readonly struct MyInfo
    {
        public string Name { get; }
        public int Value { get; }

        public MyInfo(string name, int value)
        {
            Name = name;
            Value = value;
        }
    }
#else
    private readonly record struct MyInfo(string Name, int Value);
#endif
```

## Required pattern for init-only properties

Use `set` instead of `init` on netstandard2.1:

```csharp
#if NETSTANDARD2_1
    public string? MyProperty { get; set; }
#else
    public string? MyProperty { get; init; }
#endif
```

## Existing examples in the codebase

| File | Pattern |
|---|---|
| `ALCops.PlatformCop/Analyzers/UsePartialRecordsForLoops.cs` | `ReadInfo` record struct |
| `ALCops.PlatformCop/Analyzers/TransferFieldsRelations.cs` | `ObjectName` and `TableRelation` record structs |
| `ALCops.Common/Helpers/AppSourceCopConfigurationProvider.cs` | `init` to `set` accessor |
| `ALCops.LinterCop/CodeFixes/BuiltInDateTimeMethod.cs` | `CodeFixProperties` record |
| `ALCops.LinterCop/CodeFixes/ObjectIdInDeclaration.cs` | `CodeFixProperties` record |

## Checklist before committing

1. Search your new/modified files for `record `, `record struct`, and `{ get; init` patterns.
2. If any are present, wrap them in `#if NETSTANDARD2_1` / `#else` / `#endif` guards.
3. The netstandard2.1 block must use a regular `struct` or `class` with explicit constructor and get-only properties (no `init`).
4. Search for `IFieldSymbol` `.Type` usage; use `OriginalDefinition.GetTypeSymbol()` on netstandard2.1 (requires `using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols`).
5. When in doubt, look at existing examples listed above.

## Reflection shims to clean up when dropping netstandard2.1 and net8.0

The `ALCops.Common/Reflection/` folder contains helpers that use `System.Reflection` to handle SDK API differences. Some are only needed on older TFMs and have `#if NET10_0_OR_GREATER` guards that call the SDK directly on net10.0. Others are needed on ALL TFMs.

When dropping netstandard2.1 and net8.0, grep for `COMPAT(netstandard2.1` to find all shims. Then:

| File | Status | Action when dropping old TFMs |
|---|---|---|
| `Reflection/StringHelper.cs` | Bypassed on net10.0 via `#if` in `StringExtensions.cs` | Delete file. Replace `QuoteIdentifierIfNeededWithReflection()` calls with `Microsoft.Dynamics.Nav.CodeAnalysis.Utilities.StringExtensions.QuoteIdentifierIfNeeded()`. |
| `Reflection/SymbolHelper.cs` (`GetContainingNamespaceQualifiedName`) | Bypassed on net10.0 via `#if` in `SymbolInterfaceExtensions.cs` | Delete method. Replace `GetContainingNamespaceQualifiedNameWithReflection()` calls with `symbol.ContainingNamespace?.QualifiedName`. |
| `Reflection/SymbolHelper.cs` (`ToDisplayStringWithReflection`) | Already `#if NETSTANDARD2_1` only | Delete method. Remove `ToDisplayStringWithReflection()` calls and use `symbol.ToDisplayString()` directly. |
| `Reflection/InterfaceTypeSymbolHelper.cs` | Whole file `#if NETSTANDARD2_1`; net8.0+ calls `IInterfaceTypeSymbol.GetAllExtendedInterfaces()` and reads `ExtendedInterfaces` directly in `InterfaceTypeSymbolExtensions.cs` (both members are absent from the 12.0 SDK and public from 14.0) | Delete file. Replace `GetAllExtendedInterfacesWithReflection()` calls with `GetAllExtendedInterfaces()` and `GetExtendedInterfacesWithReflection()` with `ExtendedInterfaces`. |
| `Reflection/ProjectManifestHelper.cs` | Used on every TFM; `ProjectManifestProps` is absent from the 12.0 SDK and from the 16.0 SDK the net8.0 binary is compiled against | Delete file. Call `ProjectManifestProps.LoadFromFile` and the four-argument `ProjectManifest.ReadFromString` directly in `ManifestHelper`. |
| `Reflection/CompilationHelper.cs` | Accesses non-public SDK internals | **Keep** (reflection needed on all TFMs). |
| `Reflection/EnumProvider.cs` | Runtime compat for enum value changes | **Keep** (reflection needed on all TFMs). |
| `Reflection/VersionProvider.cs` | Forward-compat for future version fields | **Keep** (reflection needed on all TFMs). |
| `Reflection/PropertyAccessor.cs` | Generic runtime compat utility | **Keep** (reflection needed on all TFMs). |
