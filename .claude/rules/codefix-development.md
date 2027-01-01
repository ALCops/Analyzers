---
paths:
  - "src/ALCops.*/CodeFixes/**"
  - "src/ALCops.Common/Extensions/StatementSyntaxExtensions.cs"
  - "src/ALCops.Common/Extensions/DocumentExtensions.cs"
  - "src/ALCops.Common/Extensions/SyntaxNodeExtensions.cs"
  - "src/ALCops.Common/Helpers/RemoveStatementsFixAllProvider.cs"
---

# CodeFix Development Guide

How to implement `CodeFixProvider` classes in ALCops Analyzers. A CodeFix offers an automatic quick-fix for a diagnostic reported by an analyzer.

## Finding reference implementations

Find reference implementations with `grep -rl CodeFixProvider src/*/CodeFixes/`.

## Base class and registration

Every CodeFix provider:

1. Inherits from `Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes.CodeFixProvider`
2. Is decorated with `[CodeFixProvider(name)]` from `Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef`
3. Is discovered automatically via MEF (`System.Composition.AttributedModel`). No explicit registration needed.

Required overrides:

- `FixableDiagnosticIds` (property, `ImmutableArray<string>`) - the diagnostic IDs this provider handles
- `GetFixAllProvider()` (method) - normally returns `WellKnownFixAllProviders.BatchFixer`. Use a custom `FixAllProvider.Create(FixAllAsync)` when multiple diagnostics in the same document may resolve to edits on a **shared ancestor node** (e.g. removing multiple entries from the same `ParameterListSyntax` or any `SeparatedSyntaxList`), or when one fix's edit depends on what the other fixes remove. See "Custom FixAllProvider" below.
- `RegisterCodeFixesAsync(CodeFixContext ctx)` (method) - entry point that registers fix actions

## Diagnostic ID linkage

A CodeFix is paired with its analyzer through the diagnostic ID string:

```
DiagnosticIds.cs          →  public static readonly string MyRule = "XX0001";
DiagnosticDescriptors.cs  →  public static readonly DiagnosticDescriptor MyRule = new(id: DiagnosticIds.MyRule, ...);
Analyzers/MyRule.cs       →  ctx.ReportDiagnostic(Diagnostic.Create(DiagnosticDescriptors.MyRule, location));
CodeFixes/MyRule.cs       →  FixableDiagnosticIds => ImmutableArray.Create(DiagnosticDescriptors.MyRule.Id);
```

The analyzer must already exist and report the diagnostic before a CodeFix can act on it.

## Naming conventions

- **Class name**: `{RuleName}CodeFix` or `{RuleName}CodeFixProvider` (both exist; the `CodeFixProvider` suffix is more common in newer code)
- **File name**: `{RuleName}.cs`, in `CodeFixes/`
- **Namespace**: `ALCops.{CopName}.CodeFixes`
- **Inner CodeAction class**: `{RuleName}CodeAction` (private, nested)
- **CodeFixProvider attribute**: `[CodeFixProvider(nameof(ClassName))]` or `[CodeFixProvider("ClassName")]`
- **Resx key for the fix title**: `{RuleName}CodeAction` (e.g. `EditableFlowFieldCodeAction`)

## Standard CodeFix structure

Canonical provider template (class layout, inner `CodeAction`, `RegisterCodeFixesAsync`, `ApplyFix`, required `using`s): `.claude/skills/new-codefix/references/codefix-template.md` (used by `/new-codefix`). When editing an existing provider, the provider itself is the template.

## Custom FixAllProvider

Default to `WellKnownFixAllProviders.BatchFixer`. It runs the single-diagnostic fix path once per diagnostic and merges the resulting document edits.

**Exception — use a custom `FixAllProvider` when multiple diagnostics may produce edits on a shared ancestor node.** BatchFixer merges the produced `Document`s using a diff strategy that assumes independent edits. When two or more diagnostics translate into `ReplaceNode(sameAncestor, …)` calls (e.g. removing multiple `ParameterSyntax` entries from the same `ParameterListSyntax`), only one edit survives the merge and the rest are silently dropped. Symptom: FixAll actions that fix "1 of N" occurrences.

Trigger conditions:

- The fix removes or replaces a node inside a `SeparatedSyntaxList` (parameters, arguments, variables in a `var` section, permission entries) and multiple diagnostics from the same rule can point at siblings in the same list within one document.
- One fix's result depends on what the other fixes remove: a parent that must go when its last child goes (`DuplicatePropertyBetweenActionAndRunObject` removes an emptied `modify` block). Each batch-fixer run sees only its own diagnostic, so every single fix keeps the parent.
- The same statement can occur several times in a row (`Rec.Amount := 0;` copied three times). The batch fixer's document is right, but the text edits the editor applies leave the last one unchanged; a single `ReplaceNodes` pass does not have this (`UseValidateForFieldAssignmentCodeFixProvider`).
- One diagnostic's node can contain another's (`Date2DMY(DT2Date(x), 1)`). The batch fixer merges the two text edits into broken code; `root.ReplaceNodes(nodes, (original, rewritten) => ...)` hands the outer rewrite the already rewritten inner node (`BuiltInDateTimeMethodCodeFixProvider`).

A replacement whose text starts or ends with a line break (moved leading or trailing trivia) crashes the host's `SyntaxDiffer.GetCommonEdgeLengths` on SDK 14.0 to 15.x with an `IndexOutOfRangeException` when it computes the text changes (fixed in 16.0). Keep moved trivia so the new text begins at a token or a comment and ends before the line break (`BuiltInDateTimeMethodCodeFixProvider`). RoslynTestKit replays host edits only in `TestFixAll` and skips that replay on those versions, so a green test run does not prove an edit is free of it; emulate the 14.0 loop over the change records when in doubt.

Not a trigger: removing siblings from a plain `SyntaxList`, such as `PropertyListSyntax.Properties`. The tree diff records one deletion per removed sibling, and `TextChangeMerger` keeps touching deletions (it only rejects overlapping overwrites and pure insertions that touch another change), so `BatchFixer` removes two adjacent properties correctly.

Pattern — one syntax rewrite per document, executed in `FixAllAsync`:

```csharp
public sealed override FixAllProvider GetFixAllProvider() =>
    FixAllProvider.Create(FixAllAsync);

private static async Task<Document?> FixAllAsync(FixAllContext fixAllContext, Document document,
    Optional<ImmutableArray<TextSpan>> fixAllSpans)
{
    var cancellationToken = fixAllContext.CancellationToken;

    SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
    if (root is null)
        return document;

    // Resolve the spans to fix. See "Optional<ImmutableArray<TextSpan>> quirk" below.
    ImmutableArray<TextSpan> spans;
    if (fixAllSpans.HasValue && !fixAllSpans.Value.IsDefaultOrEmpty)
    {
        spans = fixAllSpans.Value;
    }
    else
    {
        var diagnostics = await fixAllContext.GetDocumentDiagnosticsAsync(document).ConfigureAwait(false);
        spans = diagnostics.Select(d => d.Location.SourceSpan).ToImmutableArray();
    }

    if (spans.IsDefaultOrEmpty)
        return document;

    // Collect all target nodes in one pass, then rewrite the tree once.
    var nodesToRemove = new HashSet<SyntaxNode>();
    foreach (var span in spans)
    {
        var node = root.FindNode(span, getInnermostNodeForTie: true);
        // Optional: apply scope filter (e.g. based on fixAllContext.CodeActionEquivalenceKey).
        if (node is not null)
            nodesToRemove.Add(node);
    }

    if (nodesToRemove.Count == 0)
        return document;

    var newRoot = root.RemoveNodes(nodesToRemove, SyntaxRemoveOptions.KeepNoTrivia);
    return newRoot is null ? document : document.WithSyntaxRoot(newRoot);
}
```

Key details:

- **Delegate signature.** `FixAllProvider.Create(...)` requires `Task<Document?>` (nullable). Returning `Task<Document>` compiles but binds to a different overload path and can misbehave.
- **`Optional<ImmutableArray<TextSpan>>` quirk.** In the AL SDK, `fixAllSpans.HasValue` is `true` while `fixAllSpans.Value.IsDefaultOrEmpty` is also `true`: `FixAllState.GetFixAllSpansAsync` (`Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces/.../Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes/FixAllState.cs`) maps every document of the Document, Project or Workspace scope to an empty span array, so the spans are never a selection range or the diagnostic spans. Always guard with `!IsDefaultOrEmpty` and fall back to `fixAllContext.GetDocumentDiagnosticsAsync(document)`; that fallback is the path that runs in VS Code and in tests.
- **One-pass rewrite for `SeparatedSyntaxList`.** Use `root.RemoveNodes(collection, SyntaxRemoveOptions.KeepNoTrivia)` (plural). It handles separator removal correctly across siblings in the same list, whereas per-diagnostic `ReplaceNode` calls conflict.
- **Trivia handling.** For list elements (parameters, permission entries), prefer `SyntaxRemoveOptions.KeepNoTrivia` so multi-line signatures do not leave dangling comments or blank continuation lines. A whole statement follows "Removing a statement" below instead. `KeepNoTrivia` also removes directives attached to the node; if a directive can be paired outside the removed node, explicitly preserve, transfer, or remove its matching directive before the node rewrite. See `ParameterNotReferencedCodeFixProvider` for a parameter-list implementation and "Compiler directives and disabled text" below for the policy.
- **Scope filter via `CodeActionEquivalenceKey`.** Register multiple `CodeAction`s with distinct `EquivalenceKey`s if a rule needs "Fix all of kind X" variants. Read `fixAllContext.CodeActionEquivalenceKey` inside `FixAllAsync` to know which action the user invoked.
- **Single-fix path stays consistent.** For a list element, use `root.RemoveNode(node, SyntaxRemoveOptions.KeepNoTrivia)` (singular) for the individual quick-fix so single and Fix-All behave identically.
- **Project scope.** `TestFixAll(..., scope: FixAllScope.Project)` exercises `BatchFixer` and custom providers alike with the diagnostics of the whole test project. The editor host does not apply a FixAll result to its workspace: it diffs every changed document against the workspace snapshot with `Document.GetTextChangesAsync` and sends those text edits to the editor, so a fix must produce edits that survive that diff (`TestFixAll` replays it by default).

Reference implementation: `ParameterNotReferencedCodeFixProvider` in `ALCops.LinterCop`. See `.claude/rules/diagnostics/lc0095-lc0099-parameter-not-referenced.md` for its scope-split CodeActions.

## Where to find each fix shape

Copy the nearest existing provider rather than inventing a transformation:

| Transformation | Reference provider |
|---|---|
| Add, update or remove a property in a property list | `EditableFlowField`, `AllowInCustomizationsRedundancy`, `InstallAndUpgradeCodeunitsShouldBeInternal` (insert at a position) |
| Replace or wrap an invocation, preserving the receiver and trivia | `RecordInstanceIsolationLevel`, `UseParenthesisForFunctionCall`, `GuidEmptyStringComparison` |
| Remove a whole statement | Common `GetRemovalSpans` and the methods that apply it (see "Removing a statement"); callers `PartialRecordsCauseJitLoad`, `PartialRecordsOnSetupTables` and `UseSetAutoCalcFieldsForLoops` |
| Plain text edit (`SourceText.WithChanges`) | `CasingMismatchKeyword` and Common `RemoveStatementsAsync` (the only ones; prefer syntax rewrites) |
| Add `Locked = true` to a label | `EmptyCaptionLocked`, `LabelWithTokSuffixMustBeLocked` |
| Remove siblings from a `SeparatedSyntaxList` with FixAll | `ParameterNotReferencedCodeFixProvider` |
| Insert a statement before another, wrapping an embedded statement (if/else branch, case line, loop body) in `begin..end`, with Fix All over nested edits | Common `SyntaxEditorExtensions.InsertStatementsBefore` with `FindStatementInsertionTarget` and `BlocksStatementInsertion` (`StatementSyntaxExtensions`); callers `UsePartialRecordsForLoops` and `UseSetAutoCalcFieldsForLoops` (also removes a statement and appends arguments to an existing call) |
| Declare a codeunit variable and add its namespace `using` | `GlobalLanguageImplementTranslationHelper`, `RunPageImplementPageManagement` (Common: `FindCodeunitVariableName`, `AddLocalVariable`, `CodeunitVariableFactory`, `GetApplicationObjectNamespaceWithReflection`, `AddUsingDirectiveIfNeeded`) |
| Move or remove nodes that may carry `#if` / `#pragma` / `#region` trivia | `PermissionDeclarationOrderCodeFixProvider`, `ParameterNotReferencedCodeFixProvider` |

Always build the replacement from the existing nodes and tokens (`WithTriviaFrom`, keep the receiver expression) and guard every navigation step: a missing optional node returns the unchanged document instead of throwing.

**SDK facts for statement edits.** `Microsoft.Dynamics.Nav.CodeAnalysis.Editing.SyntaxEditor` (Workspaces, public from the SDK 12 floor) composes nested edits: `GetChangedRoot` tracks every edited node and passes each `ReplaceNode` callback the already rewritten node, so an outer wrap and an inner insert need no index matching. `InsertBefore`/`InsertNodesBefore` only work on list members and throw for an embedded statement, which is why embedded targets are wrapped. `SyntaxFactory.Token(kind)` carries elastic trivia on both sides, and the elastic formatting rule turns an elastic gap before `end` into a blank line, so give `end` a real line break. The formatter never removes a line break: `end else` must come from the edit (the formatter gives `else` `PreserveLines(0)`), and the SDK's `SyntaxNormalizer` always breaks before `else`, so it cannot be used. A formatted span reaches from the token before an elastic trivia's token to the token after it.

## Removing a statement

Leading trivia belongs to the next token, as in Roslyn's own fixers. Every fix that removes a whole statement follows one convention:

- A comment behind the statement on its own line goes with the statement. It does not when it runs over later lines or when code follows it on the line.
- Comments and blank lines above the statement stay, whatever the spacing: nothing proves that a comment above describes the line below it. A comment in front of the statement on the same line stays too.
- Directives follow Roslyn's default for removing a node (`SyntaxGenerator.DefaultRemoveOptions`, which is `KeepUnbalancedDirectives | AddElasticMarker`):
  - A directive whose partner lies outside the removed statement is kept, so an empty `#if`/`#endif` or `#region`/`#endregion` may remain.
  - A balanced pair entirely inside the removed text goes with it. In practice the fix declines first, see the last point.
  - A standalone `#pragma` line stays.
  - The fix declines only when a directive sits inside the statement, between its first and last token.
- The statement's own line and indentation go, so no empty line is left behind. A line that holds other code stays, with the space in front of the statement (see the differ note below).

**Mechanism.** Register only when Common `StatementSyntaxExtensions.CanBeRemoved` holds (a member of a statement list, no directive inside); `FindRemovableExpressionStatement` combines that with the lookup of a reported call. Common `GetRemovalSpans` is the one place that decides what goes. Two methods apply it:

- `DocumentExtensions.RemoveStatementsAsync` for a fix that only removes statements. It deletes the text, so for a single fix the editor gets exactly those deletions. Fix All does go through `SyntaxDiffer`: `DocumentBasedFixAllProviderBase` keeps only the new syntax root, and the host compares the trees.
- `SyntaxNodeExtensions.RemoveStatements` for a fix that also edits the tree, on statements marked with an annotation.

The line break behind a trailing comment, and a trailing `///` or `/** */` comment itself, are leading trivia of the next token. No `SyntaxRemoveOptions` value reaches them, so `RemoveNode` alone leaves an empty line or an orphan comment. `KeepNoTrivia` also drops the comments, blank lines and directives above: it is only for list elements such as parameters or permission entries.

**The space stays because of the differ.** Removing `A(); Rec.SetLoadFields(F);` down to `A();` turns the trailing trivia of the first `;` from a space into a line break. With the next statement at column 0 the tree diff can report that token on its own, and `GetCommonEdgeLengths` of SDK 14.0 to 15.x then throws (see "Custom FixAllProvider"). When the space stays, the new text starts with the old text and the loop ends before that edge.

Fix All uses Common `RemoveStatementsFixAllProvider`, or another provider that passes all statements at once. Whether a line goes depends on the other statements on it, which the separate fixes of `BatchFixer` cannot see.

A fix that moves the statement's work has its own directive constraints on top: the call may not leave or enter an `#if` branch, and may not pass an inactive one, because its disabled text is code the fix cannot check (`UseSetAutoCalcFieldsForLoops`).

## Compiler directives and disabled text

**Policy: preserve, else bail out.** A fix keeps every directive (`#if`/`#elif`/`#else`/`#endif`, `#pragma`, `#region`/`#endregion`, `#define`/`#undef`) and any disabled text inside the span it rewrites, removes or moves. When it cannot, it does not register: check in `RegisterCodeFixesAsync` so no lightbulb appears (LC0095's `HasConditionalDirective`), or return the unchanged document. Deleting a directive is a correctness bug. `#if` decides what compiles, `#pragma warning` decides which warnings are suppressed, and AppSource apps use both to guard obsoleted objects (`#if not CLEAN25` plus `#pragma warning disable AL0432`). Record a per-fix deviation in the rule doc's CodeFix table.

**Where directives live.** A directive takes its own line and is *leading trivia of the next token*. So a directive after the last element of a list sits on the closing token (`;`, `)`, `}`) or on the next sibling, outside the node being edited, and one before the first element belongs to that element. An inactive `#if` branch is a single `DisabledTextTrivia`: the "nodes" in it do not exist in the tree, so counts, `SeparatedSyntaxList` indexes and "is this the last entry" checks see fewer elements than the source shows. Tests define no preprocessor symbols, which is why `#if CLEAN25` yields disabled text and `#if not CLEAN25` yields real nodes.

**What silently drops them:**

- `WithoutTrivia()`, `WithLeadingTrivia(SyntaxFactory.TriviaList())`, or `WithTriviaFrom(other)` on a node that carried directives.
- Rebuilding a list or node from `SyntaxFactory` (FC0004's `BuildMultiLinePermissionValue` strips every entry's trivia; it is safe there only because the analyzer never reports lists with directives).
- `RemoveNode(s)` with `KeepNoTrivia`, which drops every directive in the removed node's trivia. `KeepUnbalancedDirectives` keeps `#define`/`#undef` and those `#if`/`#region` directives whose partners (`GetRelatedDirectives`) are not all inside the removed span, and still drops `#pragma`. `KeepDirectives` keeps all of them. Source: `SyntaxNodeRemover.AddDirectives` in `Microsoft.Dynamics.Nav.CodeAnalysis.Syntax/SyntaxNodeRemover.cs` (same logic at 12.0 and 18.x).
- A `SourceText.WithChanges` edit, or `SyntaxFactory.Parse*` output, over a span that contains directive lines.

**Detection.** `node.ContainsDirectives` / `token.ContainsDirectives` is the cheap gate. `trivia.IsDirective`, `trivia.GetStructure() is ConditionalDirectiveTriviaSyntax` (`#if`/`#elif`) or `is PragmaWarningDirectiveTriviaSyntax`, `node.GetDirectives(filter)` / `GetFirstDirective` and `DirectiveTriviaSyntax.IsActive` identify them. All of these, and `SyntaxRemoveOptions.KeepDirectives` / `KeepUnbalancedDirectives`, exist from SDK 12.0 on (`../nav-sdk-source`), so they need no guard. The `SyntaxKind` values (`DisabledTextTrivia`, `IfDirectiveTrivia`, ...) exist at every version but their ordinals move, so compare them through `EnumProvider.SyntaxKind`. `EnumProvider` exposes `PragmaWarningDirectiveTrivia`, `RegionDirectiveTrivia` and `EndRegionDirectiveTrivia`; add any other kind you need there.

**Preserving.** Move trivia explicitly and keep the directives in order. FC0004 lifts `#region` runs into a group tree and re-emits them where each group now starts and ends. LC0095 pairs `#pragma warning disable`/`restore`, deletes a balanced pair that only wrapped removed parameters, and transfers the others to the next remaining parameter or to the `)`.

**Fixtures.** A fix that removes, moves or rebuilds nodes ships the directive fixture set in `testing.md` (Testing Code Fixes).

## Passing data from analyzer to CodeFix via diagnostic properties

When the CodeFix needs information computed by the analyzer (e.g. a replacement name), the analyzer passes it through `ImmutableDictionary<string, string>` properties on the diagnostic. **Always use the `CodeFixProperties` record pattern** below. Do not use raw dictionary lookups, `out` parameters, or magic strings.

### CodeFixProperties pattern (required)

Every CodeFix that receives diagnostic properties defines a **private `CodeFixProperties` type** with a static `TryParse` method. Use `nameof()` on the record/class properties as dictionary keys for compile-time safety between the `TryParse` reader and the analyzer writer.

The type must be dual-defined with `#if` guards because C# 9 records require `System.Runtime.CompilerServices.IsExternalInit`, which does not exist in `netstandard2.1`:

```csharp
#if NETSTANDARD2_1
    // C# 9 records require IsExternalInit which doesn't exist in netstandard2.1.
    // We use a regular class for netstandard2.1 and a record for .NET 8+ to maintain compatibility with both targets.
    private sealed class CodeFixProperties
    {
        public string TableName { get; }
        public string PermissionChar { get; }

        private CodeFixProperties(string tableName, string permissionChar)
        {
            TableName = tableName;
            PermissionChar = permissionChar;
        }

        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(TableName), out var tableName) || string.IsNullOrEmpty(tableName))
                return null;

            if (!properties.TryGetValue(nameof(PermissionChar), out var permissionChar) || string.IsNullOrEmpty(permissionChar))
                return null;

            return new CodeFixProperties(tableName, permissionChar);
        }
    }
#endif

#if NET8_0_OR_GREATER
    private sealed record CodeFixProperties(string TableName, string PermissionChar)
    {
        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(TableName), out var tableName) || string.IsNullOrEmpty(tableName))
                return null;

            if (!properties.TryGetValue(nameof(PermissionChar), out var permissionChar) || string.IsNullOrEmpty(permissionChar))
                return null;

            return new CodeFixProperties(tableName, permissionChar);
        }
    }
#endif
```

### Rules for this pattern

1. **Both `#if` blocks must have identical `TryParse` logic.** The only difference is `sealed class` (netstandard2.1) vs `sealed record` (net8.0+).
2. **Use `nameof()` for all dictionary keys** in `TryParse`. This links the key string to the property name at compile time.
3. **The analyzer side uses the same key strings** (e.g. `"TableName"`, `"PermissionChar"`). Since the record is `private` to the CodeFix, the analyzer cannot use `nameof()` across the boundary. Keeping property names identical to the dictionary keys makes mismatches easy to spot in review.
4. **Return `null` from `TryParse` on any missing required property.** Early returns, not exceptions.
5. **Optional properties** use `TryGetValue` without a null-return guard, defaulting to `string.Empty` or a sensible fallback.
6. **Place the `CodeFixProperties` type at the top** of the CodeFix class, before the inner `CodeAction` class.

### Consuming the properties in RegisterInstanceCodeFix

```csharp
private static void RegisterInstanceCodeFix(CodeFixContext ctx, SyntaxNode syntaxRoot,
    TextSpan span, Document document)
{
    var diagnostic = ctx.Diagnostics[0];
    var props = CodeFixProperties.TryParse(diagnostic.Properties);
    if (props is null)
        return;

    // Use props.TableName, props.PermissionChar, etc.
}
```

### Setting properties in the analyzer

```csharp
var properties = ImmutableDictionary<string, string>.Empty
    .Add("TableName", tableName)
    .Add("PermissionChar", permissionChar.ToString());

ctx.ReportDiagnostic(Diagnostic.Create(
    DiagnosticDescriptors.MyRule,
    location,
    properties,
    messageArg1, messageArg2));
```

Only use this pattern when the CodeFix needs computed data from the analyzer. Most CodeFixes reconstruct what they need directly from the syntax tree.

## SyntaxFactory reference

Common `SyntaxFactory` methods used in CodeFixes:

```csharp
// Properties
SyntaxFactory.Property(EnumProvider.PropertyKind.Editable, propertyValue)
SyntaxFactory.BooleanPropertyValue(SyntaxFactory.BooleanLiteralValue(token))
SyntaxFactory.EnumPropertyValue(value)

// Tokens
SyntaxFactory.Token(EnumProvider.SyntaxKind.FalseKeyword)
SyntaxFactory.Token(EnumProvider.SyntaxKind.TrueKeyword)

// Identifiers and names
SyntaxFactory.IdentifierName(name)
SyntaxFactory.Identifier(name)
SyntaxFactory.QualifiedName(left, right)

// Expressions
SyntaxFactory.InvocationExpression(expression)
SyntaxFactory.InvocationExpression(expression, argumentList)
SyntaxFactory.MemberAccessExpression(expression, memberName)
SyntaxFactory.OptionAccessExpression(enumName, memberName)

// Parameters
SyntaxFactory.Parameter(varKeyword, name, colonToken, type)

// Lists
SyntaxFactory.List(items)
```

Syntax tree navigation:

```csharp
node.Parent                                    // direct parent
node.FirstAncestorOrSelf<FieldSyntax>()        // walk up to specific type
syntaxRoot.FindNode(span)                      // find node at diagnostic span
syntaxRoot.FindNode(span, getInnermostNodeForTie: true)  // prefer innermost

// Modifying nodes
root.ReplaceNode(oldNode, newNode)             // swap one node
node.WithPropertyList(newPropertyList)         // replace property list
node.AddPropertyListProperties(property)       // add to property list
newNode.WithTriviaFrom(oldNode)                // preserve whitespace/comments
```

## Adding a new CodeFix

Use `/new-codefix`.

## Test infrastructure

See `.claude/rules/testing.md`.

## AL name comparisons and symbol resolution in CodeFixes

Compare AL identifiers with the `SemanticFacts` family and resolve symbols through the semantic model, never through text; `Document.GetSemanticModelAsync()` is available in a fix. The reference table and the SDK pitfalls are in `.claude/rules/symbol-resolution.md`, which also loads for `CodeFixes/` files.
