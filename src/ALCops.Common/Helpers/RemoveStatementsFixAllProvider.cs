using System.Collections.Immutable;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.Common.Helpers;

/// <summary>
/// Fix All for a fix that removes the reported call statement. It removes all of them in one edit, because
/// whether a line goes depends on the other statements on it, which the batch fixer's separate fixes cannot see.
/// </summary>
public static class RemoveStatementsFixAllProvider
{
    public static FixAllProvider Instance { get; } = FixAllProvider.Create(FixAllAsync);

    private static async Task<Document?> FixAllAsync(FixAllContext fixAllContext, Document document,
        Optional<ImmutableArray<TextSpan>> fixAllSpans)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(fixAllContext.CancellationToken).ConfigureAwait(false);
        if (root is null)
            return document;

        // The SDK passes empty spans for every Fix All scope. Non-empty spans would restrict the fix
        // to a region rather than name the diagnostics, so they only filter the document's diagnostics.
        var diagnostics = await fixAllContext.GetDocumentDiagnosticsAsync(document).ConfigureAwait(false);
        ImmutableArray<TextSpan> regions = fixAllSpans.HasValue ? fixAllSpans.Value : default;
        List<StatementSyntax> statements = diagnostics
            .Select(diagnostic => diagnostic.Location.SourceSpan)
            .Where(span => regions.IsDefaultOrEmpty || regions.Any(region => region.IntersectsWith(span)))
            .Select(span => root.FindRemovableExpressionStatement(span))
            .OfType<StatementSyntax>()
            .ToList();

        return statements.Count == 0
            ? document
            : await document.RemoveStatementsAsync(statements, fixAllContext.CancellationToken).ConfigureAwait(false);
    }
}
