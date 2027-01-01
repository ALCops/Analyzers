using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.Common.Extensions;

public static class AnalysisContextExtensions
{
    public static bool IsObsolete(this SymbolAnalysisContext context)
    {
        return IsObsoleteInContext(context.Symbol);
    }

    public static bool IsObsolete(this OperationAnalysisContext context)
    {
        return IsObsoleteInContext(context.ContainingSymbol);
    }

    public static bool IsDiagnosticEnabled(this SyntaxNodeAnalysisContext ctx, DiagnosticDescriptor descriptor)
    {
        if (ctx.SemanticModel.Compilation.Options.SpecificDiagnosticOptions.TryGetValue(descriptor.Id, out var report))
            return report != ReportDiagnostic.Suppress;

        return true;
    }

    public static bool IsObsolete(this SyntaxNodeAnalysisContext context)
    {
        return IsObsoleteInContext(context.ContainingSymbol);
    }

    public static bool IsObsolete(this CodeBlockAnalysisContext context)
    {
        return IsObsoleteInContext(context.OwningSymbol);
    }

    private static bool IsObsoleteInContext(ISymbol symbol)
    {
        if (symbol.IsObsolete() || symbol.GetContainingObjectTypeSymbol().IsObsolete())
            return true;

        // A trigger of an obsolete field, control or action is obsolete as well, also when an extension adds the trigger
        // in a modify block, although neither the trigger nor the object says so. The symbol can be the modify block itself.
        for (var container = symbol; container is not (null or IObjectTypeSymbol); container = container.ContainingSymbol)
        {
            var member = container is IFieldSymbol or IControlSymbol or IActionSymbol ? container : container.GetModifiedSymbol();
            if (member is not null && member.IsObsolete())
                return true;
        }

        return false;
    }
}
