using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.LinterCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class ApiPageCanonicalFieldNameGuide : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.ApiPageCanonicalFieldNameGuide);

    private static readonly Dictionary<string, string> DescriptiveNames =
        new Dictionary<string, string>
            {
                { "SystemId", "id" },
                { "Name", "displayName" },
                { "SystemModifiedAt", "lastModifiedDateTime" }
            };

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

            if (!HasSourceRecordReceiver(field, ctx, ref semanticModel))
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

        if (field.RelatedFieldSymbol.Name.Contains("No.")
                && field.Name.Contains("no", SemanticFacts.NameEqualityComparison)
                && !field.Name.Contains("number", SemanticFacts.NameEqualityComparison))
        {
            return ReplaceNoWithNumber(field.Name);
        }

        return null;
    }
    private static string ReplaceNoWithNumber(string input)
    {
        input = input.Replace("No", "Number");
        input = input.Replace("no", "number");
        return input;
    }

    // Every way to reach the source record binds to the synthesized Rec global: Rec."No.", this.Rec."No." and the
    // bare "No.", for which the binder inserts the receiver. xRec is synthesized as well, hence the name check.
    private static bool HasSourceRecordReceiver(IControlSymbol controlSymbol, SymbolAnalysisContext ctx, ref SemanticModel? semanticModel)
    {
        if (controlSymbol.DeclaringSyntaxReference?.GetSyntax(ctx.CancellationToken) is not PageFieldSyntax { Expression: { } expression })
            return false;

        semanticModel ??= ctx.Compilation.GetSemanticModel(expression.SyntaxTree);

        return semanticModel.GetOperation(expression, ctx.CancellationToken) is IFieldAccess { Instance: IGlobalReferenceExpression receiver } &&
            receiver.GlobalVariable is { IsSynthesized: true } variable &&
            SemanticFacts.IsSameName(variable.Name, "Rec");
    }
}