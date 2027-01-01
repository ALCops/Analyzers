using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ALCops.Common.Extensions;
using ALCops.Common.Helpers;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class DuplicateODataEntityName : DiagnosticAnalyzer
{
    private static readonly HashSet<PageTypeKind> RelevantPageTypes =
    [
        EnumProvider.PageTypeKind.Card,
        EnumProvider.PageTypeKind.Document,
        EnumProvider.PageTypeKind.List,
        EnumProvider.PageTypeKind.ListPart,
        EnumProvider.PageTypeKind.ListPlus,
        EnumProvider.PageTypeKind.Worksheet
    ];

    // Whitespace, comments and directive lines: the trivia the compiler serializes around a source expression
    private const string TriviaPattern = @"(?>(\s|//[^\n]*|/\*([^*]|\*(?!/))*\*/|#[^\n]*)*)";

    // "Field", Rec."Field" or this.Rec."Field", with every identifier quoted or not and any whitespace around the dots
    private static readonly Regex SourceRecordFieldPattern = new(
        "^" + TriviaPattern + """((this\s*\.\s*)?(Rec|"Rec")\s*\.\s*)?(?<field>"([^"]|"")+"|\w+)""" + TriviaPattern + "$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture);

    private static readonly ConditionalWeakTable<Compilation, PageExtensionsCacheEntry> PageExtensionsCache = new();
    private sealed class PageExtensionsCacheEntry(Compilation compilation)
    {
        public Lazy<ImmutableArray<IPageExtensionBaseTypeSymbol>> Value { get; } =
            new Lazy<ImmutableArray<IPageExtensionBaseTypeSymbol>>(
                () => compilation
                    .GetApplicationObjectTypeSymbolsByKindAcrossModulesWithReflection(EnumProvider.SymbolKind.PageExtension)
                    .OfType<IPageExtensionBaseTypeSymbol>()
                    .ToImmutableArray(),
                LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.DuplicateODataEntityName);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSymbolAction(
            AnalyzeSymbol,
            EnumProvider.SymbolKind.Page,
            EnumProvider.SymbolKind.PageExtension);

    private void AnalyzeSymbol(SymbolAnalysisContext ctx)
    {
        if (!ODataNameHelper.IsAvailable)
            return;

        if (ctx.IsObsolete())
            return;

        switch (ctx.Symbol)
        {
            case IPageBaseTypeSymbol page:
                AnalyzePage(ctx, page);
                break;
            case IPageExtensionBaseTypeSymbol pageExtension:
                AnalyzePageExtension(ctx, pageExtension);
                break;
        }
    }

    private static void AnalyzePageExtension(SymbolAnalysisContext ctx, IPageExtensionBaseTypeSymbol pageExtension)
    {
        var targetPage = pageExtension.Target?.OriginalDefinition as IPageBaseTypeSymbol;
        if (targetPage is null || !RelevantPageTypes.Contains(targetPage.PageType))
            return;

        var extensionControls = CollectFieldControlEntries(pageExtension.AddedControlsFlattened);
        if (extensionControls.Count == 0)
            return;

        var baseControls = CollectFieldControlEntries(targetPage.FlattenedControls);
        var siblingControls = CollectSiblingExtensionControls(ctx, pageExtension, targetPage);

        // Remove the PK fields already shown by any control on the page
        var missingKeyFields = CollectPrimaryKeyFields(targetPage.RelatedTable);
        RemoveShownFields(missingKeyFields, targetPage.FlattenedControls, ctx);
        RemoveShownFields(missingKeyFields, pageExtension.AddedControlsFlattened, ctx);
        RemoveFieldsShownBySiblings(missingKeyFields, ctx, pageExtension, targetPage);

        var pkEntries = CreatePrimaryKeyEntries(missingKeyFields);

        var allEntries = new List<ODataNameEntry>(
            extensionControls.Count + baseControls.Count + pkEntries.Count + siblingControls.Count);
        allEntries.AddRange(extensionControls);
        allEntries.AddRange(baseControls);
        allEntries.AddRange(pkEntries);
        allEntries.AddRange(siblingControls);

        // Only report diagnostics on the extension's own controls
        var extensionControlSet = new HashSet<IControlSymbol>(
            extensionControls.Where(e => e.Control is not null).Select(e => e.Control!));

        ReportDuplicates(ctx, allEntries, reportableFilter: entry => entry.Control is not null && extensionControlSet.Contains(entry.Control));
    }

    private static ImmutableArray<IPageExtensionBaseTypeSymbol> GetCachedPageExtensions(Compilation compilation)
        => PageExtensionsCache.GetValue(compilation, static c => new PageExtensionsCacheEntry(c)).Value.Value;

    private static List<ODataNameEntry> CollectSiblingExtensionControls(
        SymbolAnalysisContext ctx,
        IPageExtensionBaseTypeSymbol currentExtension,
        IPageBaseTypeSymbol targetPage)
    {
        var allPageExtensions = GetCachedPageExtensions(ctx.Compilation);
        var entries = new List<ODataNameEntry>();

        foreach (var ext in allPageExtensions)
        {
            if (ReferenceEquals(ext, currentExtension))
                continue;

            if (!ext.Target.IsSameApplicationObject(targetPage))
                continue;

            foreach (var control in ext.AddedControlsFlattened)
            {
                if (control.ControlKind != EnumProvider.ControlKind.Field)
                    continue;

                var odataName = ODataNameHelper.MangleIntoValidXmlIdentifier(control.Name);
                if (odataName is null)
                    continue;

                entries.Add(new ODataNameEntry(odataName, control.Name, control.GetLocation(), null));
            }
        }

        return entries;
    }

    private static void AnalyzePage(SymbolAnalysisContext ctx, IPageBaseTypeSymbol page)
    {
        if (!RelevantPageTypes.Contains(page.PageType))
            return;

        var controlEntries = CollectFieldControlEntries(page.FlattenedControls);
        var missingKeyFields = CollectPrimaryKeyFields(page.RelatedTable);
        RemoveShownFields(missingKeyFields, page.FlattenedControls, ctx);
        var pkEntries = CreatePrimaryKeyEntries(missingKeyFields);

        var allEntries = new List<ODataNameEntry>(controlEntries.Count + pkEntries.Count);
        allEntries.AddRange(controlEntries);
        allEntries.AddRange(pkEntries);

        // Only report on controls (not PK fields) - PK fields from external dependencies
        // have locations that crash the AL Language Extension host when reported.
        // PK entries still participate in duplicate detection.
        ReportDuplicates(ctx, allEntries, reportableFilter: entry => entry.Control is not null);
    }

    private static List<ODataNameEntry> CollectFieldControlEntries(ImmutableArray<IControlSymbol> controls)
    {
        var entries = new List<ODataNameEntry>();
        foreach (var control in controls)
        {
            if (control.ControlKind != EnumProvider.ControlKind.Field)
                continue;

            var odataName = ODataNameHelper.MangleIntoValidXmlIdentifier(control.Name);
            if (odataName is null)
                continue;

            entries.Add(new ODataNameEntry(odataName, control.Name, control.GetLocation(), control));
        }
        return entries;
    }

    private static List<IFieldSymbol> CollectPrimaryKeyFields(ITableTypeSymbol? table) =>
        table?.PrimaryKey is { } primaryKey ? [.. primaryKey.Fields] : [];

    private static List<ODataNameEntry> CreatePrimaryKeyEntries(List<IFieldSymbol> fields)
    {
        var entries = new List<ODataNameEntry>();
        foreach (var field in fields)
        {
            var odataName = ODataNameHelper.MangleIntoValidXmlIdentifier(field.Name);
            if (odataName is null)
                continue;

            entries.Add(new ODataNameEntry(odataName, field.Name, field.GetLocation(), null));
        }
        return entries;
    }

    /// <summary>
    /// Removes the key fields that a control shows from the page's own source record.
    /// </summary>
    /// <param name="keyFields">The key fields not shown so far.</param>
    /// <param name="controls">The controls of one page or page extension, which share a syntax tree.</param>
    /// <param name="ctx">The analysis context.</param>
    private static void RemoveShownFields(
        List<IFieldSymbol> keyFields,
        ImmutableArray<IControlSymbol> controls,
        SymbolAnalysisContext ctx)
    {
        SemanticModel? semanticModel = null;

        foreach (var control in controls)
        {
            if (keyFields.Count == 0)
                return;

            if (control.ControlKind != EnumProvider.ControlKind.Field)
                continue;

            if (control.DeclaringSyntaxReference is not { } syntaxReference)
            {
                if (GetPackagedSourceRecordFieldName(control) is { } fieldName)
                    keyFields.RemoveAll(field => SemanticFacts.IsSameName(field.Name, fieldName));

                continue;
            }

            // The field comparison is cheap and comes first, because IsSourceRecordField binds the expression.
            if (control.RelatedFieldSymbol?.OriginalDefinition is { } shownField &&
                keyFields.FindIndex(field => field.OriginalDefinition.Equals(shownField)) is >= 0 and var index &&
                (ctx.Compilation.ContainsSyntaxTree(syntaxReference.SyntaxTree)
                    ? control.IsSourceRecordField(ctx.Compilation, ref semanticModel, ctx.CancellationToken)
                    : HasSourceRecordReceiver(syntaxReference.GetSyntax(ctx.CancellationToken))))
            {
                keyFields.RemoveAt(index);
            }
        }
    }

    /// <summary>
    /// Tells whether a control bound to a table field reads it from <c>Rec</c>, <c>this.Rec</c> or without a receiver.
    /// </summary>
    /// <remarks>
    /// For a control of a project-referenced app: its field is bound, but its syntax belongs to another compilation,
    /// so the receiver cannot be bound here.
    /// </remarks>
    private static bool HasSourceRecordReceiver(SyntaxNode controlSyntax) =>
        (controlSyntax as PageFieldSyntax)?.Expression switch
        {
            IdentifierNameSyntax => true,
            MemberAccessExpressionSyntax { Expression: IdentifierNameSyntax receiver } => IsRec(receiver),
            // Only "this" can precede Rec: no other expression has a member of that name.
            MemberAccessExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name: IdentifierNameSyntax receiver } } => IsRec(receiver),
            _ => false
        };

    private static bool IsRec(IdentifierNameSyntax identifier) =>
        identifier.Identifier.ValueText?.UnquoteIdentifier().IsSameName("Rec") == true;

    /// <summary>
    /// Returns the name of the source record field that a control from an .app package shows, or null.
    /// </summary>
    /// <remarks>
    /// Such a control has no syntax, only the text of its source expression in a "SourceExpression" property, and its
    /// <see cref="IControlSymbol.RelatedFieldSymbol"/> is null unless that text is exactly the unquoted field name.
    /// </remarks>
    private static string? GetPackagedSourceRecordFieldName(IControlSymbol control)
    {
        var sourceExpression = (control as IContainerSymbol)?.GetMembers()
            .OfType<IPropertySymbol>()
            .FirstOrDefault(property => SemanticFacts.IsSameName(property.Name, "SourceExpression"))?.ValueText;

        if (sourceExpression is null)
            return null;

        var match = SourceRecordFieldPattern.Match(sourceExpression);
        return match.Success ? match.Groups["field"].Value.UnquoteIdentifier() : null;
    }

    private static void RemoveFieldsShownBySiblings(
        List<IFieldSymbol> keyFields,
        SymbolAnalysisContext ctx,
        IPageExtensionBaseTypeSymbol currentExtension,
        IPageBaseTypeSymbol targetPage)
    {
        var allPageExtensions = GetCachedPageExtensions(ctx.Compilation);

        foreach (var ext in allPageExtensions)
        {
            if (ReferenceEquals(ext, currentExtension))
                continue;

            if (!ext.Target.IsSameApplicationObject(targetPage))
                continue;

            RemoveShownFields(keyFields, ext.AddedControlsFlattened, ctx);
        }
    }

    private static void ReportDuplicates(
        SymbolAnalysisContext ctx,
        List<ODataNameEntry> entries,
        Func<ODataNameEntry, bool>? reportableFilter)
    {
        var groups = entries
            .GroupBy(e => e.ODataName, SemanticFacts.NameEqualityComparer)
            .Where(g => g.Count() > 1);

        foreach (var group in groups)
        {
            foreach (var entry in group)
            {
                if (reportableFilter is not null && !reportableFilter(entry))
                    continue;

                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.DuplicateODataEntityName,
                    entry.Location,
                    entry.OriginalName,
                    group.Key));
            }
        }
    }

#if NETSTANDARD2_1
    private readonly struct ODataNameEntry
    {
        public string ODataName { get; }
        public string OriginalName { get; }
        public Location Location { get; }
        public IControlSymbol? Control { get; }

        public ODataNameEntry(string odataName, string originalName, Location location, IControlSymbol? control)
        {
            ODataName = odataName;
            OriginalName = originalName;
            Location = location;
            Control = control;
        }
    }
#else
    private readonly record struct ODataNameEntry(string ODataName, string OriginalName, Location Location, IControlSymbol? Control);
#endif
}
