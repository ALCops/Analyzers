using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;

namespace ALCops.Common.Extensions;

public static class SyntaxNodeExtensions
{
    /// <summary>
    /// Normalizes a call node into method name plus receiver, for either syntax form:
    /// with parentheses (<c>MyTable.Find()</c>, bare <c>Find()</c>) or without (<c>MyTable.Count</c>).
    /// <paramref name="hasImplicitSelf"/> marks a bare call, where the receiver is the containing object.
    /// </summary>
    public static bool TryGetMethodCall(
        this SyntaxNode node,
        out string? methodName,
        out ExpressionSyntax? receiverExpression,
        out bool hasImplicitSelf)
    {
        methodName = null;
        receiverExpression = null;
        hasImplicitSelf = false;

        switch (node)
        {
            case InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax invocationMemberAccess }:
                methodName = invocationMemberAccess.Name.Identifier.ValueText;
                receiverExpression = invocationMemberAccess.Expression;
                return true;

            case InvocationExpressionSyntax { Expression: IdentifierNameSyntax simpleName }:
                methodName = simpleName.Identifier.ValueText;
                hasImplicitSelf = true;
                return true;

            case MemberAccessExpressionSyntax memberAccess:
                methodName = memberAccess.Name.Identifier.ValueText;
                receiverExpression = memberAccess.Expression;
                return true;

            default:
                return false;
        }
    }

    public static int? GetIntegerPropertyValue(this LabelPropertyValueSyntax? labelProperty, IdentifierProperty property) =>
        labelProperty?.Value.GetIntegerPropertyValue(property);

    public static int? GetIntegerPropertyValue(this LabelSyntax? labelProperty, IdentifierProperty property) =>
        labelProperty?.Properties.GetIntegerPropertyValue(property);

    public static int? GetIntegerPropertyValue(this SyntaxNode? node, IdentifierProperty property, bool includeChildNodes = false)
    {
        if (node is null)
            return null;

        var propertyList = node as CommaSeparatedIdentifierEqualsLiteralListSyntax;
        if (propertyList is not null)
            return GetIntegerPropertyValue(propertyList, property);

        if (!includeChildNodes)
            return null;

        var identifierEqualsLiteralList = FindIdentifierEqualsLiteralList(node);
        if (identifierEqualsLiteralList is null)
            return null;

        return GetIntegerPropertyValue(identifierEqualsLiteralList, property);
    }

    public static int? GetIntegerPropertyValue(this CommaSeparatedIdentifierEqualsLiteralListSyntax? node, IdentifierProperty property)
    {
        if (node is null)
            return null;

        // Currently only 'MaxLength' property is supported
        if (property != IdentifierProperty.MaxLength)
            return null;

        var intLiteral = node
                .FindIdentifierNode(property.ToString())?
                .ChildNodes()
                .OfType<Int32SignedLiteralValueSyntax>()
                .FirstOrDefault();

        if (intLiteral is null)
            return null;

        if (!int.TryParse(intLiteral.Number.ValueText, out int value))
            return null;

        return value;
    }

    public static bool? GetBooleanPropertyValue(this LabelPropertyValueSyntax? labelProperty, IdentifierProperty property) =>
        labelProperty?.Value.GetBooleanPropertyValue(property);

    public static bool? GetBooleanPropertyValue(this LabelSyntax? labelProperty, IdentifierProperty property) =>
        labelProperty?.Properties.GetBooleanPropertyValue(property);

    public static bool? GetBooleanPropertyValue(this SyntaxNode? node, IdentifierProperty property, bool includeChildNodes = false)
    {
        if (node is null)
            return null;

        var propertyList = node as CommaSeparatedIdentifierEqualsLiteralListSyntax;
        if (propertyList is not null)
            return GetBooleanPropertyValue(propertyList, property);

        if (!includeChildNodes)
            return null;

        var identifierEqualsLiteralList = FindIdentifierEqualsLiteralList(node);
        if (identifierEqualsLiteralList is null)
            return null;

        return GetBooleanPropertyValue(identifierEqualsLiteralList, property);
    }

    public static bool? GetBooleanPropertyValue(this CommaSeparatedIdentifierEqualsLiteralListSyntax? node, IdentifierProperty property)
    {
        if (node is null)
            return null;

        // Currently only 'Locked' property is supported
        if (property != IdentifierProperty.Locked)
            return null;

        var boolLiteral = node
                .FindIdentifierNode(property.ToString())?
                .ChildNodes()
                .OfType<BooleanLiteralValueSyntax>()
                .FirstOrDefault();

        if (boolLiteral is null)
            return null;

        if (boolLiteral.Value.IsKind(EnumProvider.SyntaxKind.TrueKeyword))
            return true;

        if (boolLiteral.Value.IsKind(EnumProvider.SyntaxKind.FalseKeyword))
            return false;

        return null;
    }

    private static CommaSeparatedIdentifierEqualsLiteralListSyntax? FindIdentifierEqualsLiteralList(SyntaxNode node)
    {
        return node
            .ChildNodes()
            .OfType<CommaSeparatedIdentifierEqualsLiteralListSyntax>()
            .FirstOrDefault();
    }

    private static IdentifierEqualsLiteralSyntax? FindIdentifierNode(this CommaSeparatedIdentifierEqualsLiteralListSyntax list, string propertyName)
    {
        foreach (var entry in list.ChildNodes().OfType<IdentifierEqualsLiteralSyntax>())
        {
            if (entry.Identifier.ValueText.IsSameName(propertyName))
                return entry;
        }

        return null;
    }

    /// <summary>
    /// The line break the document already uses (its first end-of-line trivia), so an edit does not mix
    /// line endings; CRLF when the document has none.
    /// </summary>
    public static SyntaxTrivia GetLineBreak(this SyntaxNode root)
    {
        SyntaxTrivia lineBreak = root.DescendantTrivia()
            .FirstOrDefault(trivia => trivia.Kind == EnumProvider.SyntaxKind.EndOfLineTrivia);
        return lineBreak.Kind == EnumProvider.SyntaxKind.EndOfLineTrivia
            ? lineBreak
            : SyntaxFactory.CarriageReturnLinefeed;
    }

    /// <summary>
    /// Removes the statements that carry <paramref name="annotation"/>, like
    /// <see cref="DocumentExtensions.RemoveStatementsAsync"/>, for a fix that also makes other edits to the tree
    /// and relies on the annotations in it.
    /// </summary>
    public static SyntaxNode RemoveStatements(this SyntaxNode root, SyntaxAnnotation annotation)
    {
        List<StatementSyntax> statements = root.GetAnnotatedNodes(annotation).OfType<StatementSyntax>().ToList();
        SourceText text = SourceText.From(root.ToFullString());
        IReadOnlyList<TextSpan> spans = statements.GetRemovalSpans(text);

        // The deleted text reaches into the trivia of the tokens around the statement: the line break behind
        // a trailing comment belongs to the next token.
        IEnumerable<SyntaxToken> tokens = statements
            .SelectMany(statement => new[]
            {
                statement.GetFirstToken().GetPreviousToken(), statement.GetFirstToken(),
                statement.GetLastToken(), statement.GetLastToken().GetNextToken()
            })
            .Distinct();
        root = root.ReplaceTokens(tokens, (original, _) => original
            .WithLeadingTrivia(DeleteSpans(original.LeadingTrivia, spans, text))
            .WithTrailingTrivia(DeleteSpans(original.TrailingTrivia, spans, text)));

        return root.RemoveNodes(root.GetAnnotatedNodes(annotation),
            SyntaxRemoveOptions.KeepLeadingTrivia | SyntaxRemoveOptions.KeepTrailingTrivia)!;
    }

    private static List<SyntaxTrivia> DeleteSpans(SyntaxTriviaList triviaList, IReadOnlyList<TextSpan> spans, SourceText text)
    {
        var kept = new List<SyntaxTrivia>();
        foreach (SyntaxTrivia trivia in triviaList)
        {
            TextSpan triviaSpan = trivia.FullSpan;
            if (!spans.Any(span => span.OverlapsWith(triviaSpan)))
                kept.Add(trivia);
            else if (!spans.Any(span => span.Contains(triviaSpan)))
            {
                // A documentation comment behind the statement is one trivia with the comment lines below it.
                string rest = string.Concat(Enumerable.Range(triviaSpan.Start, triviaSpan.Length)
                    .Where(position => !spans.Any(span => span.Contains(position)))
                    .Select(position => text[position]));
                kept.AddRange(SyntaxFactory.ParseLeadingTrivia(rest));
            }
        }

        return kept;
    }
}
