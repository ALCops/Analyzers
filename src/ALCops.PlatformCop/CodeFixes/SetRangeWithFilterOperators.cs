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

        if (IsFromToCall(invocation))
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
    /// A third argument is the upper bound of the range, but SetFilter reads it as the value for %1. Unless the second
    /// argument is a literal that contains %1, renaming the method would drop the upper bound without an error.
    /// </summary>
    private static bool IsFromToCall(InvocationExpressionSyntax invocation)
    {
        var arguments = invocation.ArgumentList.Arguments;

        return arguments.Count > 2 &&
            !(arguments[1] is LiteralExpressionSyntax literal && Regex.IsMatch(literal.ToString(), @"%1(?!\d)"));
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
