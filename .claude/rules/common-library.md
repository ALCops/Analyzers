---
paths:
  - "src/ALCops.Common/**"
---

# ALCops.Common: Shared Library for AL Analyzers

## Project Role

ALCops.Common is the shared foundation library referenced by every cop, every test project, and the aggregator package. Any change here affects every analyzer; update all callers in the same change.

Target frameworks, LangVersion, nullable enforcement and conditional package references are defined in the csproj (the csproj is the source of truth). Always use `#if NETSTANDARD2_1` / `#if NET8_0_OR_GREATER` guards when APIs differ between target frameworks (e.g. `System.Text.Json` for net8.0, `Newtonsoft.Json` for netstandard2.1). See `.claude/rules/netstandard21-compatibility.md`.

## Directory Purposes

- `Extensions/` — Extension methods on SDK types, one static class per extended type. Home of `GetSymbolSafe()` and `GetReceiverTableType`, and of `GetReceiverRecordSymbol`/`GetRecordSymbol` (same record or not) (`.claude/rules/symbol-resolution.md`, `receiver-forms.md`) and the shared `IsTemporary()` checks, plus `UnwrapIndexers` (the variable behind `Result[1]`, shared by PC0038 and LC0097). CodeFix syntax helpers live here too: `CompilationUnitSyntaxExtensions` (file namespace, imported namespaces, `AddUsingDirectiveIfNeeded`, which mirrors the SDK's internal using placement with public API so it works on netstandard2.1), `MethodOrTriggerDeclarationSyntaxExtensions` (find or add a codeunit variable), `VariableDeclarationBaseSyntaxExtensions`, `StatementSyntaxExtensions` (where a statement can be inserted, when a directive forbids it, and what goes when a statement is removed: `CanBeRemoved`, `GetRemovalSpans`), `SyntaxNodeExtensions.GetLineBreak` and `RemoveStatements`, `DocumentExtensions.RemoveStatementsAsync`, and `SyntaxEditorExtensions.InsertStatementsBefore` (insert before a statement, wrapping an embedded one in `begin..end`). `SyntaxEditorExtensions`, `DocumentExtensions` and `Helpers/RemoveStatementsFixAllProvider` are the only Common classes that need the Workspaces assembly; keep every Workspaces-dependent member in them, off analyzer code paths, so the assembly only loads from CodeFixes. They live in Common because several CodeFixes share them (PC0030 and PC0035 insert, PC0031, PC0035 and PC0042 remove).
- `Helpers/` — Utilities wrapping SDK functionality: `SyntaxFactoryHelper` (syntax builders the netstandard2.1 `SyntaxFactory` lacks, such as `NamespaceName` in place of `ParseQualifiedName`, and `MemberInvocationStatement` for `receiver.Method(args);`, or the bare `Method(args);` when the receiver is null), `CodeunitVariableFactory` (codeunit variable declarations for CodeFixes), AppSourceCop configuration and mandatory affixes (not cached; cache per compilation at the call site), manifest access (`ManifestHelper.GetManifest` returns null without a file system or a readable `app.json`; it reads the file through the compiler's own `ProjectManifest`, see Microsoft.Dynamics.Nav.Analyzers.Common below), OData name mangling, acronym registry.
- `Reflection/` — Runtime access to internal or version-dependent SDK members; the most sensitive area of Common. `EnumProvider` is the only allowed way to name an SDK enum value.
- `Settings/` — `ALCopsSettings` (defaults) and `ALCopsSettingsProvider` (hierarchical `alcops.json` lookup, below). Load failures become CM0001. Schema parity: `.claude/rules/settings-schema.md`.
- `Analyzers/` — Common's own `CM` diagnostics. Hosting an analyzer in Common is loader-safe; a Common *base class* for cop analyzers is not (`.claude/rules/diagnostics/cm0001-configuration-could-not-be-loaded.md`, `analyzer-exception-harness.md`).
- `Diagnostics/` — the exception harness (`.claude/rules/analyzer-exception-harness.md`).
- `Permissions/` — the permission model shared by AC0031 and AC0032 (`RequiredPermissionDetector`, `PermissionResolver`, `DataTransferOperations`, `DataTransferTableResolver`) and the AZ AL Dev Tools-compatible ordering used by FC0004 (`PermissionEntryComparer`, `NaturalStringComparer`). Why `DataTransferOperations` stays out of `MethodOperationMap`: its XML doc. What an unresolvable `DataTransfer` obliges a cop to do: `.claude/rules/diagnostics/ac0032-table-data-access-unused-permissions.md`.
- `FlowTerminatingBuiltIns.cs` — classifies `Dialog.Error`, `Table.FieldError` and `FieldRef.FieldError` by exact built-in class and method (`symbol-resolution.md`). Collectible `Error(ErrorInfo)` is deliberately treated as terminating because collectibility depends on the enclosing `ErrorBehavior::Collect` scope.
- `RecordMethodClassification.cs` — `.claude/rules/record-method-classification.md`.
- `DiagnosticTags.cs` — custom tags for `DiagnosticDescriptor.CustomTags`. `SkipObsolete` declares that the rule's callbacks start with the `IsObsolete()` guard or an equivalent symbol check; the pairing is explained in `.claude/rules/analyzer-development.md`.
- `Constants.cs` — permission-set XPath and the label property names that mirror the SDK's `LabelPropertyHelper`.

## Why Reflection Is Used Everywhere

The `Microsoft.Dynamics.Nav.CodeAnalysis` SDK treats many types, properties, and enum values as internal or changes their signatures between Business Central releases. Direct references would break compilation against older (or newer) SDK versions. The reflection pattern used throughout Common:

1. **Enum values**: `EnumProvider` wraps every enum value in `Lazy<T>` using `Enum.Parse`. A value missing from the loaded SDK resolves to a fallback, identical in Debug and Release: `default(T)` for most enums, but for `SymbolKind`, `ActionKind`, `ControlKind` and `PageTypeKind` an out-of-range sentinel (`int.MaxValue`), because their zero member is a real value an unresolved member would impersonate — `Module` for `SymbolKind` (an unresolved kind passed to `RegisterSymbolAction` would fire for the module symbol), `Area` for `ActionKind` and `ControlKind` (an unresolved kind would read as an action or layout area) and `Card` for `PageTypeKind` (an unresolved page type would match every card page). `Undefined` (-1) is no alternative: it crashes the SDK driver's per-kind bucketing, while the driver skips kinds above the loaded enum's maximum.
2. **Properties**: `PropertyAccessor`, `SymbolHelper` use `Lazy<PropertyInfo?>` with `GetProperty()` and cache results.
3. **Methods**: `StringHelper`, `ProjectManifestHelper` use `Lazy<MethodInfo?>` with `GetMethod()`. `StringHelper` detects the SDK method signature at runtime (with/without bool parameter) and creates typed delegates; `ProjectManifestHelper` invokes the manifest reader that applies `Directory.App.Props.json` when the loaded SDK has it, and calls the older overload otherwise.
4. **Static fields**: `VersionProvider` uses `GetField()` and, when the loaded SDK lacks the field, falls back to `VersionCompatibility.Parse` of the field's runtime version (e.g. `"18.0"`, meaning 18.0 or greater, the same range the SDK's own fields use). Every field must declare that version. The SDK can support a runtime version before it ships the matching `*OrGreater` field: early builds of SDK 13.0, 14.0 and 16.0 lack `Spring2024OrGreater`, `Fall2024OrGreater` and `Fall2025OrGreater`, and SDK 18.0 has `RuntimeVersion.Fall2026` without `Fall2026OrGreater`. No SDK ships `Spring2025OrGreater`. A "never supported" fallback would silently disable rules on SDKs that support their runtime version.
5. **Internal members**: `CompilationHelper` uses `BindingFlags.NonPublic` to access `ReferenceManager` and `CompiledModule`.

**Key rule**: All `Lazy<T>` instances use `LazyThreadSafetyMode.PublicationOnly` for thread safety without locking overhead. Follow this pattern for any new reflection code.

## Microsoft.Dynamics.Nav.Analyzers.Common

Microsoft's cops share helpers through `Microsoft.Dynamics.Nav.Analyzers.Common.dll`. The AL hosts (editor and `alc`) add that assembly to the analyzer list only when the list names one of Microsoft's cops (`${CodeCop}`, `${AppSourceCop}`, `${PerTenantExtensionCop}`, `${UICop}`), and nothing else makes it resolvable. In a project that runs ALCops alone, the first call of a method that uses one of its types throws `FileNotFoundException`, which the host reports as an analyzer exception.

- **Do not add a use of it.** Common reimplements what it needs on `Microsoft.Dynamics.Nav.CodeAnalysis`, which is always loaded. `ManifestHelper` does this: the SDK's helper only reads `app.json` from `Compilation.FileSystem` and passes it to the public `ProjectManifest.ReadFromString`.
- **Keep the manifest equal to the SDK's.** From SDK 16.0 the compiler applies `Directory.App.Props.json` (variables and default values for `app.json`, searched from the app folder upwards). `ProjectManifestHelper` loads it by reflection, because the SDKs that the netstandard2.1 and net8.0 binaries are compiled against do not have the type. A reader without it returns an unexpanded `$(Variable)` or a missing publisher.
- **Two helpers still use it**: `AppSourceCopConfigurationProvider` and `FileSystemInterfaceExtensions.GetPermissionSetDocuments`. In such a host LC0054, PC0020/PC0021 and AC0010 throw when they reach them. LC0092 degrades silently instead: it catches every exception around the affix lookup and checks names without stripping the mandatory affix, so a wrong LC0092 report can come from the missing assembly although no analyzer exception shows.
- The convention test `AnalyzersCommonDependencyIsConfined` holds the list of types in use and fails when one is added or the list is out of date.

## Settings System

Analyzers pass the compilation captured from `CompilationStart` and the current callback's cancellation token. Compilation actions can use their own `context.Compilation`. Do not substitute `SemanticModel.Compilation`: the SDK can supply a different object there, splitting the configuration snapshot across callbacks.
```csharp
var settings = ALCopsSettingsProvider.GetSettings(compilation, context.CancellationToken);
int threshold = settings.CognitiveComplexityThreshold;
```

### Lookup hierarchy

Settings are resolved using `.editorconfig`-style upward traversal. The first local `alcops.json` found wins:

1. **App folder** (where `app.json` lives) — checked via `IFileSystem.OpenRead("alcops.json")`
2. **Parent directories** — walks up the physical filesystem indefinitely until root or an inaccessible directory
3. **Assembly location** — directory where `ALCops.Common.dll` is located
4. **Defaults** — built-in default values from `ALCopsSettings`

The selected local file can declare an external base through `Extends.Source`. Exactly one anonymously accessible HTTP(S) URL or absolute local file path is supported. HTTP(S) URLs with a non-empty `Uri.UserInfo` are rejected before any request is made, and the user info is omitted from the diagnostic source. `ALCopsSettingsInheritanceResolver` merges the referenced JSON before deserialization: local scalar values and arrays replace inherited values, while nested objects merge property by property. A referenced configuration that declares `Extends` is rejected, so inheritance chains are not followed. A declared base and its local overrides form one configuration: if inheritance fails, both are discarded in favor of built-in defaults, with CM0001 explaining why.

This allows a multi-root workspace to share a single `alcops.json` at the workspace root:
```
/workspace/
├── alcops.json           ← shared settings (found by parent traversal)
├── App1/
│   ├── app.json
│   └── alcops.json       ← app-specific override (wins for App1)
└── App2/
    └── app.json          ← inherits from workspace-level
```

### Public API

`GetSettings(Compilation, CancellationToken)` returns settings; `GetLoadResult(Compilation, CancellationToken)` adds recorded failures for CM0001. A weak compilation cache keeps one immutable load-result snapshot across callbacks. The workspace cache, keyed by `IFileSystem.GetDirectoryPath()`, retains successful loads and deterministic configuration failures indefinitely. Retryable HTTP failures stay there for 30 seconds after the failed request completes: new compilations inside that window reuse defaults and CM0001, preventing repeated waits during offline editing. Cache hits do not extend the window. After expiry, the first new compilation requesting settings retries under the workspace lock; a failed retry starts a fresh cooldown. Existing compilation snapshots never expire. Result and expiry are published as one immutable object, with a monotonic clock so wall-clock changes cannot affect retries. Timed monitor acquisition lets a waiting caller cancel independently; cancellation exceptions are never memoized or start a cooldown. The `IFileSystem` overloads omit compilation snapshots and are used by isolated provider tests; an empty directory path bypasses the workspace cache.

`ALCopsSettingsDocument` owns both TFM JSON implementations, parsing each local/base document once and reusing it for type validation, unknown-key scanning and merge. Comments, trailing commas and case-insensitive keys share one policy. Local type validation deliberately precedes network access; inherited type validation precedes the merge so an override cannot hide an invalid base value.

### Error handling

- Inaccessible directory during parent traversal: stops traversal (treats as boundary)
- Unreadable or malformed `alcops.json` (invalid syntax, unknown enum values, wrong types): returns defaults — that fallback contract is unchanged — and records an `Unreadable`/`Invalid` failure that `Analyzers/ConfigurationCouldNotBeLoaded` reports as CM0001. An unreadable app-folder file does **not** fall through to a parent-directory file.
- Unknown top-level keys (typo'd setting names): recognized settings still apply; one `UnknownSetting` failure per key. The known-key set is reflection-derived from `ALCopsSettings` properties (case-insensitive, `$schema` allowlisted), so new settings extend it automatically.
- Empty, whitespace-only, comment-only or JSON-null local input means defaults without CM0001. An inherited document must still be an object; malformed comments, other root types and invalid settings remain failures.
- HTTP request failures (transport errors, timeout, non-success status or buffer-limit rejection) retry on a new compilation after the workspace cooldown. Caller cancellation propagates through the provider and HTTP body read, without CM0001, a cached result or a new cooldown. Synchronous NAV callbacks must still wait for an uncached source or an eligible retry; the async HTTP helper uses `ConfigureAwait(false)` throughout, independent of a host synchronization context.
- Unavailable, unreadable, chained, or invalid `Extends.Source`: applies built-in defaults for the entire configuration, including all local overrides, and records an `Unreadable`/`Invalid` failure for CM0001. HTTP requests time out after five seconds and buffer at most 1 MiB (1,048,576 bytes); the limit also covers chunked responses and bodies without Content-Length. The configured source is trusted by the project; no additional host or address restrictions are imposed.
- `MemoryFileSystem` (in tests, `GetDirectoryPath()` returns `""`): only checks virtual FS, no parent traversal
- Only `IFileSystem` members present at the AL 12 interface floor may be called (`Exists`, `OpenRead`, `GetDirectoryPath`, …). `GetAbsolutePath` is not among them — the netstandard2.1 binary would throw `MissingMethodException` on old compilers.

Users configure settings by placing an `alcops.json` file in their AL project root or any parent directory:
```json
{
    "CognitiveComplexityThreshold": 20,
    "CyclomaticComplexityThreshold": 10,
    "MaintainabilityIndexThreshold": 15
}
```

Successful settings and deterministic configuration failures remain cached for the analyzer session. A local edit or corrected malformed source therefore requires a process restart. HTTP request failures can recover on a new compilation after the cooldown without restarting; there is no timer, file watcher or background refresh. The internal cache instance owns both lifetimes and accepts an elapsed-millisecond clock, allowing retry tests to advance time without changing a global clock or sleeping. Production uses Stopwatch for all supported TFMs. Tests also inject isolated workspace paths to avoid contaminating the process cache.

## Coding Standards

- **Nullable annotations**: All public APIs must have correct nullability. The project treats CS8600-CS8605 as errors.
- **Extension method conventions**: One static class per extended type. Class named `{TypeName}Extensions`. Methods that use reflection append `WithReflection` to the method name (e.g., `QuoteIdentifierIfNeededWithReflection`, `GetContainingNamespaceQualifiedNameWithReflection`).
- **Conditional compilation**: Use `#if NETSTANDARD2_1` for older framework paths, `#if NET8_0_OR_GREATER` for newer ones. Keep both paths tested.
- **Reflection caching**: Always use `Lazy<T>` with `LazyThreadSafetyMode.PublicationOnly`. Never call `GetProperty()`/`GetMethod()`/`GetField()` in a hot path without caching.
- **Enum access**: Never reference `Microsoft.Dynamics.Nav.CodeAnalysis` enum values directly. Use `EnumProvider.{EnumName}.{Value}` instead.

## Guidelines

### When to Add to Common vs a Cop Project
- Add to Common if the utility is needed (or likely to be needed) by two or more cop projects.
- Add to Common if it wraps SDK internals or handles version compatibility.
- Keep it in the cop project if it is analyzer-specific logic (e.g., a particular diagnostic rule's helper).

### How to Add a New Extension Method
1. Find the appropriate file in `Extensions/` by the type you are extending. Create a new file only if no existing file covers that type.
2. Follow the naming convention: `{TypeName}Extensions` class, same namespace (`ALCops.Common.Extensions`).
3. If the method uses reflection, suffix the method name with `WithReflection`.
4. Add null checks; use nullable return types where the value may not exist.
5. If the method delegates to a reflection helper, put the reflection logic in `Reflection/` and expose a clean extension in `Extensions/`.

### How to Add a New Enum Value to EnumProvider
1. Open `Reflection/EnumProvider.cs` and find the nested class for the enum type.
2. Add a new `private static readonly Lazy<T>` field using `ParseEnum<T>(nameof(...))` or a string literal for values that may not exist in all SDK versions. In the `SymbolKind`, `ActionKind`, `ControlKind` and `PageTypeKind` classes use that class's `Parse(...)` helper so a missing member resolves to its out-of-range `Unresolved` sentinel, never the zero member. Before relying on `default(T)` for a new enum, check that its zero member is inert; if it is a real, dispatchable value, give that nested class its own fallback helper like `SymbolKind.Parse`.
3. Add a public static property that returns `_field.Value`.
4. If the enum value requires conditional compilation for different frameworks, use `#if` guards.

### How to Add a New Setting
1. Add a new property with a default value to `ALCopsSettings.cs`.
2. No changes needed to `ALCopsSettingsProvider.cs` for scalar / string / list / dictionary properties — JSON deserialization picks them up automatically.
3. **For enum-typed properties**, `ALCopsSettingsDocument` registers `JsonStringEnumConverter` (net8+) and `StringEnumConverter` (netstandard2.1); both are case-insensitive. Add a schema-parity guard test that compares `Enum.GetNames(typeof(YourEnum))` with the `enum` array in `alcops.schema.json` (see `StatementBlockSpacingSchema` in `src/ALCops.FormattingCop.Test/Rules/StatementBlocksSeparatedByBlankLine/` for a template).
4. **For nested-class properties with a default instance** (e.g. `public MySettings MyGroup { get; set; } = new();`): JSON deserializers ignore NRT annotations and happily set the property to `null` when the JSON contains `"MyGroup": null`, which then NREs on the first consumer access — violating the "malformed alcops.json → defaults" contract. Keep the public property non-nullable and normalize in `ALCopsSettingsDocument.DeserializeSettings` after the deserialize call: `settings.MyGroup ??= new MySettings();`. Consumers then use the property directly without `!` or a duplicate fallback.
   - Add a regression fixture that injects `{"MyGroup": null}` and asserts the analyzer falls back to defaults without NRE (see `StatementBlockSpacingNull` test case in `StatementBlocksSeparatedByBlankLine.cs` for a template). An explicit `null` is normalized, not reported as CM0001.
5. Document the new setting in the project README and update `alcops.schema.json` (`.claude/rules/settings-schema.md`).

### Changing the Public API

Common is a **private dependency**: it is compiled into every cop package and ALCops does not support third parties extending or consuming it. Public methods, properties and classes may therefore be removed, renamed, or have their signatures changed freely, as long as every in-repo caller is updated in the same change - no compatibility overloads, no deprecation cycle. Revisit this if ALCops.Common ever ships as a package external consumers depend on.

- Do not change default values in `ALCopsSettings` without discussion (users may depend on them).
- When adding reflection for a new SDK version, keep the fallback path for older versions.

### Testing
`src/ALCops.Common.Test` holds unit tests for pure helpers (settings provider, acronym registry, `NaturalStringComparer`) plus the CM0001 analyzer tests (a manual `Compilation.Create` + `CompilationWithAnalyzers` harness in `Analyzers/`, because RoslynTestKit's marker-based asserts cannot match `Location.None`) and `FlowTerminatingBuiltInsTests`, which compiles inline AL to pin the classifier shared by several cops; everything else that needs an AL compilation is tested through the 6 cop test projects. The shared `Conventions/` tests run here too now that Common ships an analyzer. When modifying Common:
- Run the full test suite (`dotnet test` at the solution level) to verify no regressions.
- If adding a new utility, write tests in the cop test project that will use it.
- Pay special attention to conditional compilation paths; CI builds both `net8.0` and `netstandard2.1`.
