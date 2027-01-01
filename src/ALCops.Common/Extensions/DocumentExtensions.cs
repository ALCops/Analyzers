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
    /// Removes statements for which <see cref="StatementSyntaxExtensions.CanBeRemoved"/> holds, with their
    /// lines and the comments behind them (<see cref="StatementSyntaxExtensions.GetRemovalSpans"/>). A text
    /// edit, so for a single fix the changes sent to the editor are exactly these deletions. Fix All keeps only
    /// the new syntax root, so there the host compares the syntax trees.
    /// </summary>
    public static async Task<Document> RemoveStatementsAsync(
        this Document document, IEnumerable<StatementSyntax> statements, CancellationToken cancellationToken)
    {
        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        return document.WithText(text.WithChanges(
            statements.GetRemovalSpans(text).Select(span => new TextChange(span, string.Empty))));
    }
}
