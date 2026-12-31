using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class MandatoryFieldMissingOnApiPage : DiagnosticAnalyzer
{
    private static readonly ImmutableDictionary<string, string> MandatoryFields =
        new Dictionary<string, string>(SemanticFacts.NameEqualityComparer)
        {
            ["SystemId"] = "id",
            ["SystemModifiedAt"] = "lastModifiedDateTime",
        }.ToImmutableDictionary(SemanticFacts.NameEqualityComparer);

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.MandatoryFieldMissingOnApiPage);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSymbolAction(
            AnalyzeRule0062MandatoryFieldOnApiPage,
            EnumProvider.SymbolKind.Page);

    private void AnalyzeRule0062MandatoryFieldOnApiPage(SymbolAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Symbol is not IPageTypeSymbol pageTypeSymbol)
            return;

        if (pageTypeSymbol.PageType != EnumProvider.PageTypeKind.API)
            return;

        if (pageTypeSymbol.GetBooleanPropertyValue(EnumProvider.PropertyKind.SourceTableTemporary).GetValueOrDefault())
            return;

        // Without a source table there is no record whose system fields the page could expose.
        if (pageTypeSymbol.RelatedTable is null)
            return;

        var fieldControls = pageTypeSymbol.FlattenedControls
            .Where(c => c.ControlKind == EnumProvider.ControlKind.Field && c.RelatedFieldSymbol is not null)
            .ToArray();

        if (fieldControls.Length == 0)
            return;

        SemanticModel? semanticModel = null;

        foreach (var mf in MandatoryFields)
        {
            // A field of another record variable does not expose the entity of the page, whatever its name.
            if (fieldControls.Any(c =>
                    c.RelatedFieldSymbol!.Name == mf.Key &&
                    c.Name == mf.Value &&
                    c.IsSourceRecordField(ctx.Compilation, ref semanticModel, ctx.CancellationToken)))
            {
                continue;
            }

            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.MandatoryFieldMissingOnApiPage,
                pageTypeSymbol.GetLocation(),
                ImmutableDictionary<string, string>.Empty.Add("ControlName", mf.Value),
                mf.Key,
                mf.Value));
        }
    }
}
