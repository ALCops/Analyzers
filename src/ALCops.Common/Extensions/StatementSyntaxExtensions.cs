using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;

namespace ALCops.Common.Extensions;

public static class StatementSyntaxExtensions
{
    /// <summary>
    /// Whether the statement is a member of a statement list (<c>begin..end</c>, the body of
    /// <c>repeat..until</c>, the else part of <c>case</c>), so another statement can be inserted before it.
    /// </summary>
    public static bool IsInStatementList(this StatementSyntax statement) =>
        statement.Parent is BlockSyntax or RepeatStatementSyntax or CaseElseSyntax;

    /// <summary>
    /// The statement list that holds the statement, or an empty list when it is not in one
    /// (<see cref="IsInStatementList"/>).
    /// </summary>
    public static SyntaxList<StatementSyntax> GetSiblings(this StatementSyntax statement) => statement.Parent switch
    {
        BlockSyntax block => block.Statements,
        RepeatStatementSyntax repeatStatement => repeatStatement.Statements,
        CaseElseSyntax caseElse => caseElse.ElseStatements,
        _ => default
    };

    /// <summary>
    /// Whether a fix can remove the statement as a whole. An embedded statement is a required child, and a
    /// directive between its first and last token would be deleted with it. Directives on the lines above or
    /// below do not matter: <see cref="GetRemovalSpans"/> leaves them alone.
    /// </summary>
    public static bool CanBeRemoved(this StatementSyntax statement) =>
        statement.IsInStatementList()
        && !(statement.ContainsDirectives
            && statement.DescendantTrivia().Any(trivia => trivia.IsDirective && statement.Span.Contains(trivia.Span)));

    /// <summary>
    /// The statement whose whole expression is <paramref name="span"/>, when a fix can remove it. Null when the
    /// expression is a condition, an argument or another value, because its result matters there.
    /// </summary>
    public static ExpressionStatementSyntax? FindRemovableExpressionStatement(this SyntaxNode root, TextSpan span) =>
        root.FindNode(span, getInnermostNodeForTie: true).FirstAncestorOrSelf<ExpressionStatementSyntax>() is { } statement
        && statement.Expression.Span == span
        && statement.CanBeRemoved()
            ? statement
            : null;

    /// <summary>
    /// The text to delete when the statements are removed: each one with its line and the comment behind it.
    /// Comments, blank lines and directives above stay, because nothing proves that they describe the
    /// statement, and so does a comment in front of it. A line goes only when nothing else is on it, so the
    /// statements are judged together: two of them can share a line. The spans are ordered and do not overlap.
    /// A space between other code on the line and the statement stays: without it, the token before the
    /// statement gets a line break where the space was, and the syntax tree differ of SDK 14.0 to 15.x throws
    /// on such a change.
    /// </summary>
    public static IReadOnlyList<TextSpan> GetRemovalSpans(this IEnumerable<StatementSyntax> statements, SourceText text)
    {
        var spans = new List<TextSpan>();
        foreach (TextSpan statement in statements.Select(statement => statement.Span).Distinct().OrderBy(span => span.Start))
        {
            int start = statement.Start;
            int lineStart = text.Lines.GetLineFromPosition(start).Start;
            if (spans.Count > 0 && spans[spans.Count - 1] is var previous
                && previous.End > lineStart && SkipWhiteSpace(text, previous.End, start) == start)
            {
                start = previous.Start;
                lineStart = text.Lines.GetLineFromPosition(start).Start;
                spans.RemoveAt(spans.Count - 1);
            }

            TextLine lastLine = text.Lines.GetLineFromPosition(statement.End);
            int end = SkipWhiteSpace(text, statement.End, lastLine.End);
            if (SkipComments(text, end, lastLine.End) == lastLine.End)
            {
                end = lastLine.End;
                if (SkipWhiteSpace(text, lineStart, start) == start)
                {
                    start = lineStart;
                    end = lastLine.EndIncludingLineBreak;
                }
            }

            spans.Add(TextSpan.FromBounds(start, end));
        }

        return spans;
    }

    private static int SkipWhiteSpace(SourceText text, int position, int end)
    {
        while (position < end && char.IsWhiteSpace(text[position]))
            position++;

        return position;
    }

    /// <summary>
    /// The position behind the comments at <paramref name="position"/> that end on the line. Reads the text,
    /// because a documentation comment behind a statement is leading trivia of the next token and can
    /// include the lines below it.
    /// </summary>
    private static int SkipComments(SourceText text, int position, int lineEnd)
    {
        while (position + 1 < lineEnd && text[position] == '/')
        {
            if (text[position + 1] == '/')
                return lineEnd;

            if (text[position + 1] != '*')
                return position;

            int close = position + 2;
            while (close + 1 < lineEnd && (text[close] != '*' || text[close + 1] != '/'))
                close++;

            if (close + 1 >= lineEnd)
                return position;

            position = SkipWhiteSpace(text, close + 2, lineEnd);
        }

        return position;
    }

    /// <summary>
    /// Whether the statement is the single statement of an if/else branch, a case line or a
    /// <c>while</c>/<c>for</c>/<c>foreach</c>/<c>with</c> body, so inserting before it needs a <c>begin..end</c> wrap.
    /// <c>asserterror</c> is deliberately not an embedding parent: a single embedded body is never wrapped
    /// (the new statement would run under <c>asserterror</c>), so the climb continues to the
    /// <c>asserterror</c> statement. A body that is already a block takes an insert inside it like any block.
    /// </summary>
    public static bool IsEmbeddedStatement(this StatementSyntax statement) =>
        statement.Parent is IfStatementSyntax or CaseLineSyntax or WhileStatementSyntax
            or ForStatementSyntax or ForEachStatementSyntax or WithStatementSyntax;

    /// <summary>
    /// The nearest statement around <paramref name="node"/> before which a statement can be inserted:
    /// one in a statement list (insert) or embedded in a branch or loop body (wrap). A node in a loop or if
    /// condition yields the loop or if statement itself. Null when the node is not inside a statement.
    /// </summary>
    public static StatementSyntax? FindStatementInsertionTarget(this SyntaxNode node)
    {
        foreach (StatementSyntax statement in node.Ancestors().OfType<StatementSyntax>())
        {
            if (statement.IsInStatementList() || statement.IsEmbeddedStatement())
                return statement;
        }

        return null;
    }

    /// <summary>
    /// Whether a compiler directive makes inserting before <paramref name="target"/> unsafe, so the fix
    /// should not be offered (preserve-or-bail directive policy). Any directive (<c>#if</c>, <c>#pragma</c>,
    /// <c>#region</c>, ...) in the leading trivia of the target's first token blocks insertion, and so does
    /// any directive inside a target that would be wrapped.
    /// </summary>
    public static bool BlocksStatementInsertion(this StatementSyntax target)
    {
        // Wrapping rebuilds the statement and moves its trivia, which could unbalance or misplace
        // a directive. Outside the statement, a wrap only replaces the line break before a following
        // else, and only when plain whitespace separates them, so a directive there stays in place.
        if (!target.IsInStatementList() && target.ContainsDirectives)
            return true;

        // An insert lands before the statement's leading trivia, so a directive there (an #if that
        // guards the statement, the #endif of a preceding block) would leave the new statement on the
        // wrong side of it.
        return target.GetFirstToken().ContainsDirectives;
    }
}
