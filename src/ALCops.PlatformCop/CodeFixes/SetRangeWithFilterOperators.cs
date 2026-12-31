using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(SetRangeWithFilterOperatorsCodeFix))]
public sealed class SetRangeWithFilterOperatorsCodeFix : CodeFixProvider
{
    private sealed class SetRangeWithFilterOperatorsCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public SetRangeWithFilterOperatorsCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.SetRangeWithFilterOperators.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
         WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;
        TextSpan span = context.Span;
        CancellationToken cancellationToken = context.CancellationToken;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        RegisterInstanceCodeFix(context, syntaxRoot, span, document);
    }

    private static void RegisterInstanceCodeFix(CodeFixContext ctx, SyntaxNode syntaxRoot, TextSpan span, Document document)
    {
        // A call without a semicolon has the same span as its statement, so ask for the innermost node.
        if (syntaxRoot.FindNode(span, getInnermostNodeForTie: true) is not InvocationExpressionSyntax invocation)
            return;

        if (!IsValidAsSetFilter(invocation))
            return;

        IdentifierNameSyntax? methodName = invocation.Expression switch
        {
            MemberAccessExpressionSyntax memberAccess => memberAccess.Name,
            IdentifierNameSyntax identifierName => identifierName,
            _ => null
        };

        if (methodName is null)
            return;

        ctx.RegisterCodeFix(CreateCodeAction(methodName, document, generateFixAll: true), ctx.Diagnostics[0]);
    }

    /// <summary>
    /// SetFilter reads every argument after the filter as the value of a placeholder. The rename is only safe when the
    /// highest placeholder in the filter literal matches the number of those arguments: with fewer placeholders the upper
    /// bound of a from/to call would be dropped without an error, with more a placeholder would have no value.
    /// </summary>
    private static bool IsValidAsSetFilter(InvocationExpressionSyntax invocation)
    {
        var arguments = invocation.ArgumentList.Arguments;

        return arguments.Count >= 2 && GetHighestPlaceholder(arguments[1]) == arguments.Count - 2;
    }

    private static int GetHighestPlaceholder(CodeExpressionSyntax filter)
    {
        if (filter is not LiteralExpressionSyntax)
            return 0;

        int highest = 0;
        foreach (Match match in Regex.Matches(filter.ToString(), "%([0-9]+)"))
        {
            int number = int.TryParse(match.Groups[1].Value, out int parsed) ? parsed : int.MaxValue;
            highest = Math.Max(highest, number);
        }

        return highest;
    }

    private static SetRangeWithFilterOperatorsCodeAction CreateCodeAction(IdentifierNameSyntax methodName, Document document, bool generateFixAll)
    {
        return new SetRangeWithFilterOperatorsCodeAction(
            PlatformCopAnalyzers.SetRangeWithFilterOperatorsCodeAction,
            ct => ReplaceSetRangeWithSetFilter(document, methodName, ct),
            nameof(SetRangeWithFilterOperatorsCodeFix),
            generateFixAll);
    }

    private static async Task<Document> ReplaceSetRangeWithSetFilter(Document document, IdentifierNameSyntax methodName, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
            return document;

        // Replacing only the name keeps the receiver as written; for a bare call the name also carries the leading trivia.
        var newMethodName = SyntaxFactory.IdentifierName("SetFilter").WithTriviaFrom(methodName);

        return document.WithSyntaxRoot(root.ReplaceNode(methodName, newMethodName));
    }
}
