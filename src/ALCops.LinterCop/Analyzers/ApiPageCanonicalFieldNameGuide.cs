using System.Collections.Immutable;
using System.Text.RegularExpressions;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.LinterCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class ApiPageCanonicalFieldNameGuide : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.ApiPageCanonicalFieldNameGuide);

    private static readonly Dictionary<string, string> DescriptiveNames =
        new Dictionary<string, string>(SemanticFacts.NameEqualityComparer)
            {
                { "SystemId", "id" },
                { "Name", "displayName" },
                { "SystemModifiedAt", "lastModifiedDateTime" }
            };

    // "No" as a word of its own in a camel-case name: at the start or after a non-letter, after a lowercase letter
    // ("itemNo", "itemNO"), or after an acronym ("customerVATNo"), and never with a lowercase letter behind it ("note").
    private static readonly Lazy<Regex> NoSegmentPattern = new Lazy<Regex>(() => new Regex(
        @"(?:(?<!\p{L})[Nn][Oo]|(?<=\p{Ll})[Nn][Oo]|(?<=\p{Lu})No)(?!\p{Ll})",
        RegexOptions.Compiled | RegexOptions.CultureInvariant));

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSymbolAction(
            AnalyzeFieldNames,
            EnumProvider.SymbolKind.Page);

    private void AnalyzeFieldNames(SymbolAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Symbol is not IPageTypeSymbol pageTypeSymbol) return;

        if (pageTypeSymbol.PageType != EnumProvider.PageTypeKind.API)
            return;

        IEnumerable<IControlSymbol> pageFields = pageTypeSymbol.FlattenedControls
                                                        .Where(e => e.ControlKind == EnumProvider.ControlKind.Field &&
                                                            e.RelatedFieldSymbol is not null);

        // All controls of a page are declared in one syntax tree, so one semantic model serves every field.
        SemanticModel? semanticModel = null;

        foreach (IControlSymbol field in pageFields)
        {
            string? descriptiveName = GetDescriptiveName(field);

            if (string.IsNullOrEmpty(descriptiveName) || field.Name == descriptiveName)
                continue;

            if (!field.IsSourceRecordField(ctx.Compilation, ref semanticModel, ctx.CancellationToken))
                continue;

            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.ApiPageCanonicalFieldNameGuide,
                field.GetLocation(),
                descriptiveName));
        }
    }

    private static string? GetDescriptiveName(IControlSymbol field)
    {
        if (field.RelatedFieldSymbol is null)
            return null;

        if (DescriptiveNames.TryGetValue(field.RelatedFieldSymbol.Name, out var value))
            return value;

        if (field.RelatedFieldSymbol.Name.Contains("No.", SemanticFacts.NameEqualityComparison)
                && !field.Name.Contains("number", SemanticFacts.NameEqualityComparison))
        {
            return ReplaceNoWithNumber(field.Name);
        }

        return null;
    }

    /// <summary>
    /// Returns the name unchanged when it has no "No" segment, which the caller does not report.
    /// </summary>
    private static string ReplaceNoWithNumber(string name) =>
        NoSegmentPattern.Value.Replace(name, match => match.Value[0] == 'N' ? "Number" : "number");
}
