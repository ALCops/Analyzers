using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.Common.Extensions;

/// <summary>
/// CodeFix edits on a whole document. Needs the Workspaces assembly, like <see cref="SyntaxEditorExtensions"/>,
/// and is kept apart for the same reason: analyzer code paths never load it.
/// </summary>
public static class DocumentExtensions
{
    /// <summary>
    /// Removes a statement for which <see cref="StatementSyntaxExtensions.CanBeRemoved"/> holds, with its
    /// line and the comment on it (<see cref="StatementSyntaxExtensions.GetRemovalSpan"/>). A text edit,
    /// because the line break behind a trailing comment belongs to the next token, out of reach of a node
    /// removal, and because exact deletions of adjacent statements can be merged by the batch fixer.
    /// </summary>
    public static async Task<Document> RemoveStatementAsync(
        this Document document, StatementSyntax statement, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.WithChanges(new TextChange(statement.GetRemovalSpan(text), string.Empty)));
    }
}
