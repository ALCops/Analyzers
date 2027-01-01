using System.Collections.Immutable;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(PartialRecordsCauseJitLoadCodeFixProvider))]
public sealed class PartialRecordsCauseJitLoadCodeFixProvider : CodeFixProvider
{
    private sealed class PartialRecordsCauseJitLoadCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public PartialRecordsCauseJitLoadCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument,
            string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.PartialRecordsCauseJitLoad.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
        WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;
        TextSpan span = context.Span;
        CancellationToken cancellationToken = context.CancellationToken;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken)
            .ConfigureAwait(false);

        RegisterInstanceCodeFix(context, syntaxRoot, span, document);
    }

    private static void RegisterInstanceCodeFix(
        CodeFixContext ctx, SyntaxNode syntaxRoot, TextSpan span, Document document)
    {
        // The call must be the whole statement: used as a condition or argument, its result matters.
        if (syntaxRoot.FindNode(span, getInnermostNodeForTie: true)
                .FirstAncestorOrSelf<ExpressionStatementSyntax>() is not { } statement ||
            statement.Expression.Span != span)
        {
            return;
        }

        // An embedded single statement cannot be removed without rewriting its parent, and a
        // directive in the statement's trivia would be deleted with it.
        if (!statement.IsInStatementList() || statement.ContainsDirectives)
            return;

        ctx.RegisterCodeFix(
            CreateCodeAction(statement, document, generateFixAll: true),
            ctx.Diagnostics[0]);
    }

    private static PartialRecordsCauseJitLoadCodeAction CreateCodeAction(
        ExpressionStatementSyntax statement, Document document, bool generateFixAll)
    {
        return new PartialRecordsCauseJitLoadCodeAction(
            PlatformCopAnalyzers.PartialRecordsCauseJitLoadCodeAction,
            ct => RemoveStatement(document, statement, ct),
            nameof(PartialRecordsCauseJitLoadCodeFixProvider),
            generateFixAll);
    }

    private static async Task<Document> RemoveStatement(
        Document document, ExpressionStatementSyntax statement,
        CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken)
            .ConfigureAwait(false);
        if (root is null)
            return document;

        var newRoot = root.RemoveNode(statement, SyntaxRemoveOptions.KeepNoTrivia);
        if (newRoot is null)
            return document;

        return document.WithSyntaxRoot(newRoot);
    }
}
