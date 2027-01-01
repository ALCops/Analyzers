using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Helpers;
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
        RemoveStatementsFixAllProvider.Instance;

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
        if (syntaxRoot.FindRemovableExpressionStatement(span) is not { } statement)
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
            ct => document.RemoveStatementsAsync(new[] { statement }, ct),
            nameof(PartialRecordsCauseJitLoadCodeFixProvider),
            generateFixAll);
    }
}
