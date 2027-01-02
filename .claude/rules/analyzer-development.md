---
paths:
  - "src/ALCops.*/Analyzers/**"
---

# Analyzer Development

Core rules for every analyzer in the six cops. Sibling guides that load with this one: `sdk-analysis-scope.md` (how the host runs callbacks), `symbol-resolution.md` (symbols, canonical names, the `GetSymbol()` bug), `receiver-forms.md` (the four ways AL reaches a record), `analyzer-performance.md` (cost model and patterns). Creating a rule: `/new-analyzer`. Tests: `.claude/rules/testing.md`.

## NAV SDK source (mandatory)

`../nav-sdk-source` (sibling of this repo) holds the decompiled `Microsoft.Dynamics.Nav.CodeAnalysis` SDK, Microsoft's own CodeCops, and the compiler and editor host. It is the only documentation of syntax kinds, operation shapes, symbol members and driver behaviour. Read it before using an SDK API, when an SDK shape surprises you, and when a build fails on one TFM only. Its `.github/instructions/` folder explains how to navigate it; Microsoft's `Rule0xxx` classes are the reference implementations for callback shapes and fix registration.

The repo is version-controlled per AL release: `git -C ../nav-sdk-source tag` lists the releases, `git diff <refA>..<refB> -- Microsoft.Dynamics.Nav.CodeAnalysis/...` shows what changed in the binder or semantic model between two AL versions, and `git checkout <ref>` browses one version (`VERSION.json` records what is checked out; restore the original ref afterwards). Pin a "behaviour X changed in AL y" claim with such a diff, not with an empirical probe alone. Decide availability the same way: read the member at the 12.0 tag (`git -C ../nav-sdk-source show <tag>:<path>`), never from memory or from the latest source; a member missing at 12.0 needs a guard or a version gate. The source settles what the compiler and the analyzer host do, not what the server, the client or SQL do at run time: a rule decision that rests on such runtime behaviour, and that the source cannot settle, is recorded in the rule doc as an assumption, never as a fact, and its issue gets the `probe` label so that the maintainer verifies it in a BC sandbox (dev container) in a series.

## Non-negotiables

- **Plain `DiagnosticAnalyzer`, `[DiagnosticAnalyzer]`, `sealed`.** Never derive from the `ALCopsDiagnosticAnalyzer` / `{Cop}Analyzer` harness (`analyzer-exception-harness.md`).
- **`IsObsolete()` first** in every callback (available on all four analysis contexts; it checks the symbol, its object, and a field, control or action that contains it or that its `modify` block changes). Reporting on obsolete code is noise. A rule without the guard must record its reason in its rule doc (Design decisions or Deliberate non-reports); an unguarded rule whose doc records no reason is not a precedent for a new rule. Accepted reasons: it reproduces a compiler pass and follows that pass's own obsolete handling (LC0091 mirrors XLIFF generation); it is a formatting rule with a CodeFix, where the fix, including Fix All, is cheaper than the noise and only works where a diagnostic is reported (FC0002); the defect still breaks at runtime while the obsolete code exists (PC0008, PC0020/PC0021, TA0002); the published rule page documents that obsolete code is reported (PC0007, PC0012). The guard and `customTags: DiagnosticTags.SkipObsolete` on every descriptor of the analyzer are a pair: the guard is the behaviour, the tag is what the alcops.dev rule pages read, and a rule without the guard carries no tag. The convention test `SkipObsoleteTagMatchesGuard` fails when one is present without the other, but one guard anywhere in the file counts the whole analyzer as guarded: an unguarded callback next to a guarded one passes, so check every callback by eye. It finds the guard by its receiver, so call it on the context variable and name that `ctx`, `context`, or something ending in either (`symbolContext`). A rule that skips obsolete code only through a symbol check still carries the tag and is listed, with its reason, in that test's exception list.
- **`EnumProvider` for every SDK enum value** (`ALCops.Common.Reflection`). Direct `SymbolKind.X` / `PropertyKind.X` references break on other SDK versions. A member missing from the loaded SDK resolves to an inert fallback: `default(T)` for most enums, an out-of-range sentinel for `SymbolKind`, `ActionKind`, `ControlKind` and `PageTypeKind`, whose zero member is a real value (`Module`, `Area`, `Area`, `Card`) that an unresolved member would otherwise impersonate; the driver ignores kinds above the enum's maximum. Guard with `!= default` only for enums whose zero member is `None`; never for those four.
- **Typed property access.** `GetEnumPropertyValue<T>(EnumProvider.PropertyKind.X)`, `GetBooleanPropertyValue()`, `GetProperty()`. Never compare `ValueText` strings for property values.
- **`GetSymbolSafe()`, never `GetSymbol()`**, on operations. `symbol-resolution.md` explains the SDK bug.
- **Symbols, not text, identify things.** Resolve via the operation tree or `SemanticModel`, then compare symbols or `ISymbol.Name` (`symbol-resolution.md`).
- **`SemanticFacts` for AL identifier comparison** (`IsSameName`, `NameEqualityComparer`, `NameEqualityComparison`, `NameComparer`); raw `OrdinalIgnoreCase` only for non-AL text. Table in `symbol-resolution.md`.
- **No mutable instance fields.** Analyzer instances are shared across passes and projects; per-compilation state lives in `CompilationStart` closures or parameters (`sdk-analysis-scope.md`).
- **Analyze and report inside one callback.** No accumulate-here, report-there patterns (`sdk-analysis-scope.md`).
- **Extension coverage is an explicit decision.** An object-kind gate either lists the extension kinds it includes or the rule doc says why they are excluded; the SDK property tables in `ObjectParser` (extension and customization modifiability) and `IApplicationObjectExtensionTypeSymbol.Target` decide what an extension can carry.
- **Report at the most specific location**: the offending property, node, or symbol, not the whole object.
- **One analyzer class per rule or tightly coupled group** (`AnalyzeCountMethod` serves LC0081 and LC0082 because the analysis is shared). `SupportedDiagnostics` lists every descriptor the class can report.
- **`ctx.CancellationToken.ThrowIfCancellationRequested()`** inside loops over large collections.

## Choosing a registration

| Method | Context | Use when |
|---|---|---|
| `RegisterSymbolAction` | `SymbolAnalysisContext` | Declared symbols (objects, fields, methods). Most rules. |
| `RegisterOperationAction` | `OperationAnalysisContext` | One operation kind in bodies, when the rule needs no per-body state and the kind is not ubiquitous. Fires once per matching operation in the compilation (`analyzer-performance.md`). |
| `RegisterSyntaxNodeAction` | `SyntaxNodeAnalysisContext` | Raw syntax (literals, identifiers, trivia). Gives `SemanticModel` directly. |
| `RegisterCodeBlockAction` | `CodeBlockAnalysisContext` | Whole method or trigger bodies: metrics, flow analysis, any per-body state. |
| `RegisterCompilationAction` | `CompilationAnalysisContext` | Manifest and compilation-level checks only. |
| `RegisterCompilationStartAction` | `CompilationStartAnalysisContext` | Load expensive resources once (XLIFF, settings, indexes), then register self-contained inner actions that read them. Exit without registering when the resource is absent. |

`RegisterOperationBlockStartAction` exists in the SDK but its callback never runs; do not use it (`sdk-analysis-scope.md`).

## Reading the manifest

`ManifestHelper.GetManifest` (Common) returns null when the compilation has no file system, or its `app.json` is missing or malformed; decide what null means for the rule and do not wrap the call in a `try`/`catch`. Never call the SDK's helper of the same name, or any other type of `Microsoft.Dynamics.Nav.Analyzers.Common`, from a cop: the AL hosts make that assembly resolvable only when one of Microsoft's own cops is configured, so in a project that runs ALCops alone the call throws `FileNotFoundException` (`common-library.md`, Microsoft.Dynamics.Nav.Analyzers.Common).

## Version gating

A rule that only applies from a BC runtime onwards overrides `SupportedVersions`:

```csharp
public override VersionCompatibility SupportedVersions =>
    VersionProvider.VersionCompatibility.Fall2024OrGreater;
```

SDK members absent at the netstandard2.1 floor need a guard or an operation-tree alternative: `netstandard21-compatibility.md`.

## Test-context gotchas

- `Compilation.FileSystem` is null in some test and IDE contexts; bail out, do not throw.
- The SDK swallows analyzer exceptions, and `HasDiagnostic`/`NoDiagnostic` fixtures still pass when the analyzer throws. A throwing analyzer looks like one that reports nothing (`testing.md`).

## Shared helpers

Browse `src/ALCops.Common/Extensions|Helpers|Reflection|Permissions` before writing a helper (`common-library.md`). Frequently needed: `GetSymbolSafe`, `GetReceiverTableType`, `IsTemporary()`, `GetContainingApplicationObjectTypeSymbol()`, `RecordMethodClassification`, `TableHelper.IsSetupTable`, `MandatoryAffixes`.
