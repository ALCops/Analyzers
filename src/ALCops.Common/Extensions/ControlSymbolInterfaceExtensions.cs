using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.Common.Extensions;

public static class ControlSymbolInterfaceExtensions
{
    /// <summary>
    /// Tells whether the source expression of a page field control reads a field of the page's own source record,
    /// written as <c>Rec."Field"</c>, <c>this.Rec."Field"</c> or a bare <c>"Field"</c>.
    /// <see cref="IControlSymbol.RelatedFieldSymbol"/> does not tell: it is also set for a field of a record variable.
    /// </summary>
    /// <remarks>
    /// All three spellings bind to the synthesized <c>Rec</c> global; for the bare field the binder inserts that
    /// receiver. <c>xRec</c> is synthesized as well, hence the name check.
    /// A control declared in another compilation (a project reference) returns false: binding its syntax would throw.
    /// </remarks>
    /// <param name="control">The control to test.</param>
    /// <param name="compilation">The compilation being analyzed; only controls it declares can return true.</param>
    /// <param name="semanticModel">Reused between calls, because <c>GetSemanticModel</c> is uncached. Pass the same
    ///   variable, initially null, for all controls of one page: they share a syntax tree.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static bool IsSourceRecordField(
        this IControlSymbol control, Compilation compilation, ref SemanticModel? semanticModel, CancellationToken cancellationToken)
    {
        if (control.DeclaringSyntaxReference?.GetSyntax(cancellationToken) is not PageFieldSyntax { Expression: { } expression } ||
            !compilation.ContainsSyntaxTree(expression.SyntaxTree))
        {
            return false;
        }

        semanticModel ??= compilation.GetSemanticModel(expression.SyntaxTree);

        return semanticModel.GetOperation(expression, cancellationToken) is IFieldAccess { Instance: IGlobalReferenceExpression receiver } &&
            receiver.GlobalVariable is { IsSynthesized: true } variable &&
            SemanticFacts.IsSameName(variable.Name, "Rec");
    }
}
