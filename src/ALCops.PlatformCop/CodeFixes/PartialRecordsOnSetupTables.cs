using System.Collections.Immutable;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(PartialRecordsOnSetupTablesCodeFixProvider))]
public sealed class PartialRecordsOnSetupTablesCodeFixProvider : CodeFixProvider
{
    private sealed class PartialRecordsOnSetupTablesCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public PartialRecordsOnSetupTablesCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument,
            string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.PartialRecordsOnSetupTables.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
        WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(context.CancellationToken)
            .ConfigureAwait(false);

        // The call must be the whole statement: used as a condition or value, its result matters.
        if (syntaxRoot.FindNode(context.Span, getInnermostNodeForTie: true)
                .FirstAncestorOrSelf<ExpressionStatementSyntax>() is not { } statement ||
            statement.Expression.Span != context.Span)
        {
            return;
        }

        // An embedded single statement cannot be removed without rewriting its parent, and a
        // directive in the statement's trivia would be deleted with it.
        if (!statement.IsInStatementList() || statement.ContainsDirectives)
            return;

        context.RegisterCodeFix(
            new PartialRecordsOnSetupTablesCodeAction(
                PlatformCopAnalyzers.PartialRecordsOnSetupTablesCodeAction,
                ct => RemoveStatement(document, statement, ct),
                nameof(PartialRecordsOnSetupTablesCodeFixProvider),
                generateFixAll: true),
            context.Diagnostics[0]);
    }

    private static async Task<Document> RemoveStatement(
        Document document, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var newRoot = root?.RemoveNode(statement, SyntaxRemoveOptions.KeepNoTrivia);
        return newRoot is null ? document : document.WithSyntaxRoot(newRoot);
    }
}
