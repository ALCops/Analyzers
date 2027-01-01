using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(OperatorAndPlaceholderInFilterExpressionCodeFix))]
public sealed class OperatorAndPlaceholderInFilterExpressionCodeFix : CodeFixProvider
{
    private const string StrSubstNoMethodName = "StrSubstNo";

    private sealed class OperatorAndPlaceholderInFilterExpressionCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public OperatorAndPlaceholderInFilterExpressionCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.OperatorAndPlaceholderInFilterExpression.Id);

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
        if (syntaxRoot.FindNode(span) is not LiteralExpressionSyntax filterLiteral
            || !TryGetArgumentList(filterLiteral, out var argumentList))
        {
            return;
        }

        ctx.RegisterCodeFix(CreateCodeAction(syntaxRoot, argumentList, filterLiteral, document, generateFixAll: true), ctx.Diagnostics[0]);
    }

    private static OperatorAndPlaceholderInFilterExpressionCodeAction CreateCodeAction(SyntaxNode syntaxRoot, ArgumentListSyntax argumentList, LiteralExpressionSyntax filterLiteral, Document document, bool generateFixAll)
    {
        return new OperatorAndPlaceholderInFilterExpressionCodeAction(
            PlatformCopAnalyzers.OperatorAndPlaceholderInFilterExpressionCodeAction,
            _ => Task.FromResult(document.WithSyntaxRoot(
                syntaxRoot.ReplaceNode(argumentList, WrapFilterExpressionInStrSubstNo(argumentList, filterLiteral)))),
            nameof(OperatorAndPlaceholderInFilterExpressionCodeFix),
            generateFixAll);
    }

    /// <summary>
    /// Finds the argument list of <c>SetFilter(Field, FilterLiteral, Value1 [, Value2...])</c>. Only the arguments are
    /// inspected: the analyzer already bound the method, and its receiver can take any form.
    /// </summary>
    private static bool TryGetArgumentList(LiteralExpressionSyntax filterLiteral, [NotNullWhen(true)] out ArgumentListSyntax? argumentList)
    {
        SyntaxNode filterExpression = filterLiteral;
        while (filterExpression.Parent is ParenthesizedExpressionSyntax parenthesized)
            filterExpression = parenthesized;

        argumentList = filterExpression.Parent as ArgumentListSyntax;

        // Without a value there is nothing for StrSubstNo to substitute.
        if (argumentList is null || argumentList.Arguments.Count < 3 || argumentList.Arguments[1] != filterExpression)
            return false;

        // The closing parenthesis of StrSubstNo could end up in one branch of a conditional directive.
        TextSpan span = argumentList.Span;
        return !argumentList.DescendantTrivia().Any(trivia => trivia.IsDirective && span.Contains(trivia.Span));
    }

    // SetFilter(Field, FilterLiteral, Value1, ...) becomes SetFilter(Field, StrSubstNo(FilterLiteral, Value1, ...)).
    // The original separators move along with the arguments, so comments and line breaks stay where they are.
    // Parentheses around the literal end up around the StrSubstNo call.
    private static ArgumentListSyntax WrapFilterExpressionInStrSubstNo(ArgumentListSyntax argumentList, LiteralExpressionSyntax filterLiteral)
    {
        var arguments = argumentList.Arguments;
        var filterExpression = arguments[1];
        var lastArgument = arguments[arguments.Count - 1];

        var strSubstNoArguments = arguments.RemoveAt(0);
        strSubstNoArguments = strSubstNoArguments.Replace(
            strSubstNoArguments[0],
            filterLiteral.WithLeadingTrivia(SyntaxFactory.TriviaList()));
        strSubstNoArguments = strSubstNoArguments.Replace(
            strSubstNoArguments[strSubstNoArguments.Count - 1],
            strSubstNoArguments[strSubstNoArguments.Count - 1].WithTrailingTrivia(SyntaxFactory.TriviaList()));

        var strSubstNoInvocation = SyntaxFactory.InvocationExpression(
                SyntaxFactory.IdentifierName(StrSubstNoMethodName),
                SyntaxFactory.ArgumentList(strSubstNoArguments))
            .WithLeadingTrivia(filterLiteral.GetLeadingTrivia())
            .WithTrailingTrivia(SyntaxFactory.TriviaList());

        var newFilterExpression = filterExpression.ReplaceNode(filterLiteral, strSubstNoInvocation);
        newFilterExpression = newFilterExpression.WithTrailingTrivia(
            newFilterExpression.GetTrailingTrivia().AddRange(lastArgument.GetTrailingTrivia()));

        var setFilterArguments = arguments;
        while (setFilterArguments.Count > 2)
            setFilterArguments = setFilterArguments.RemoveAt(setFilterArguments.Count - 1);

        return argumentList.WithArguments(
            setFilterArguments.Replace(setFilterArguments[1], newFilterExpression));
    }
}