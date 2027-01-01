using System.Text.RegularExpressions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.Common.Extensions;

public static class ControlSymbolInterfaceExtensions
{
    // Whitespace, comments and directive lines: the trivia the compiler serializes around a source expression
    private const string TriviaPattern = @"(?>(\s|//[^\n]*|/\*([^*]|\*(?!/))*\*/|#[^\n]*)*)";

    // "Field", Rec."Field" or this.Rec."Field", with every identifier quoted or not and any whitespace around the dots
    private static readonly Regex SourceRecordFieldPattern = new(
        "^" + TriviaPattern + """((this\s*\.\s*)?(Rec|"Rec")\s*\.\s*)?(?<field>"([^"]|"")+"|\w+)""" + TriviaPattern + "$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture);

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

    /// <summary>
    /// The name of the table field that a page field control shows from the page's own source record, or null when the
    /// control shows something else. Unlike <see cref="IsSourceRecordField"/> it also reads the controls of other apps,
    /// from a project reference as well as from an .app package.
    /// </summary>
    /// <param name="control">The control to test.</param>
    /// <param name="compilation">The compilation being analyzed.</param>
    /// <param name="semanticModel">See <see cref="IsSourceRecordField"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    public static string? GetSourceRecordFieldName(
        this IControlSymbol control, Compilation compilation, ref SemanticModel? semanticModel, CancellationToken cancellationToken)
    {
        if (control.DeclaringSyntaxReference is not { } syntaxReference)
            return GetPackagedSourceRecordFieldName(control);

        if (control.RelatedFieldSymbol is not { } field)
            return null;

        bool isSourceRecord = compilation.ContainsSyntaxTree(syntaxReference.SyntaxTree)
            ? control.IsSourceRecordField(compilation, ref semanticModel, cancellationToken)
            : HasSourceRecordReceiver(syntaxReference.GetSyntax(cancellationToken));

        return isSourceRecord ? field.Name : null;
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
}
