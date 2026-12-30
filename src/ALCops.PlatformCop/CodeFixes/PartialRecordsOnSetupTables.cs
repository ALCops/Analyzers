using System.Collections.Immutable;
using System.Globalization;
using ALCops.Common;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;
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
        public override string? FixAllTitle => PlatformCopAnalyzers.PartialRecordsOnSetupTablesFixAllCodeAction;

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
                string.Format(CultureInfo.InvariantCulture, PlatformCopAnalyzers.PartialRecordsOnSetupTablesCodeAction,
                    GetMethodName(statement)),
                ct => RemoveStatement(document, statement, ct),
                nameof(PartialRecordsOnSetupTablesCodeFixProvider),
                generateFixAll: true),
            context.Diagnostics[0]);
    }

    /// <summary>Canonical name of the load-fields method, whatever the receiver form or source casing.</summary>
    private static string GetMethodName(ExpressionStatementSyntax statement)
    {
        foreach (var identifier in statement.Expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>())
        {
            if (identifier.Identifier.ValueText is { } name &&
                RecordMethodClassification.LoadFieldsMethods.TryGetValue(name.UnquoteIdentifier(), out var methodName))
            {
                return methodName;
            }
        }

        return "SetLoadFields";
    }

    private static async Task<Document> RemoveStatement(
        Document document, ExpressionStatementSyntax statement, CancellationToken cancellationToken)
    {
        var root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var newRoot = root?.RemoveNode(statement, SyntaxRemoveOptions.KeepNoTrivia);
        return newRoot is null ? document : document.WithSyntaxRoot(newRoot);
    }
}
