using System.Collections.Immutable;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.FormattingCop.CodeFixes;

[CodeFixProvider(nameof(UseParenthesisForMethodAssignmentCodeFix))]
public sealed class UseParenthesisForMethodAssignmentCodeFix : CodeFixProvider
{
    private sealed class UseParenthesisForMethodAssignmentCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public UseParenthesisForMethodAssignmentCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.UseParenthesisForMethodAssignment.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
        WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;
        TextSpan span = context.Span;
        CancellationToken cancellationToken = context.CancellationToken;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (syntaxRoot is null)
            return;

        SyntaxNode node = syntaxRoot.FindNode(span);
        if (node is not AssignmentStatementSyntax assignment)
            return;

        // The closing parenthesis would land in one branch of an #if inside the statement.
        if (assignment.GetFirstDirective(directive => directive.SpanStart >= assignment.SpanStart) is not null ||
            CanContinueInDisabledText(assignment))
        {
            return;
        }

        context.RegisterCodeFix(CreateCodeAction(assignment, document, generateFixAll: true), context.Diagnostics[0]);
    }

    private static UseParenthesisForMethodAssignmentCodeAction CreateCodeAction(
        AssignmentStatementSyntax assignment, Document document, bool generateFixAll)
    {
        return new UseParenthesisForMethodAssignmentCodeAction(
            FormattingCopAnalyzers.UseParenthesisForMethodAssignmentCodeAction,
            ct => UseParenthesisForMethodCall(document, assignment, ct),
            nameof(UseParenthesisForMethodAssignmentCodeFix),
            generateFixAll);
    }

    private static async Task<Document> UseParenthesisForMethodCall(
        Document document, AssignmentStatementSyntax assignment, CancellationToken cancellationToken)
    {
        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (root is null)
            return document;

        CodeExpressionSyntax target = assignment.Target;
        SyntaxToken assignmentToken = assignment.AssignmentToken;
        CodeExpressionSyntax source = assignment.Source;
        SyntaxToken semicolon = assignment.SemicolonToken;
        bool hasSemicolon = semicolon.IsKind(EnumProvider.SyntaxKind.SemicolonToken);

        // The parentheses take over the comments around the assignment operator and the value.
        SyntaxToken openParenthesis = SyntaxFactory.Token(
            KeepComments(target.GetTrailingTrivia(), assignmentToken.LeadingTrivia),
            EnumProvider.SyntaxKind.OpenParenToken,
            KeepComments(assignmentToken.TrailingTrivia, source.GetLeadingTrivia()));

        // Without a semicolon (before else, end or until) the value ends the statement, so its trailing trivia,
        // including the line break, belongs behind the closing parenthesis.
        SyntaxToken closeParenthesis = hasSemicolon
            ? SyntaxFactory.Token(
                KeepComments(source.GetTrailingTrivia(), semicolon.LeadingTrivia),
                EnumProvider.SyntaxKind.CloseParenToken,
                SyntaxFactory.TriviaList())
            : SyntaxFactory.Token(
                SyntaxFactory.TriviaList(),
                EnumProvider.SyntaxKind.CloseParenToken,
                source.GetTrailingTrivia());

        InvocationExpressionSyntax invocation = SyntaxFactory.InvocationExpression(
            target.WithoutTrailingTrivia(),
            SyntaxFactory.ArgumentList()
                .WithOpenParenthesisToken(openParenthesis)
                .AddArguments(source.WithoutTrivia())
                .WithCloseParenthesisToken(closeParenthesis));

        ExpressionStatementSyntax newStatement = SyntaxFactory.ExpressionStatement(
            invocation,
            hasSemicolon ? semicolon.WithLeadingTrivia(SyntaxFactory.TriviaList()) : semicolon);

        SyntaxNode newRoot = root.ReplaceNode(assignment, newStatement);
        return document.WithSyntaxRoot(newRoot);
    }

    // Without a semicolon the value can continue in an inactive #if branch, which is trivia of the next token.
    private static bool CanContinueInDisabledText(AssignmentStatementSyntax assignment) =>
        !assignment.SemicolonToken.IsKind(EnumProvider.SyntaxKind.SemicolonToken) &&
        assignment.GetLastToken().GetNextToken().LeadingTrivia
            .Any(t => t.Kind == EnumProvider.SyntaxKind.DisabledTextTrivia);

    private static SyntaxTriviaList KeepComments(SyntaxTriviaList before, SyntaxTriviaList after)
    {
        SyntaxTriviaList trivia = before.AddRange(after);
        return trivia.All(t => t.Kind == EnumProvider.SyntaxKind.WhiteSpaceTrivia || t.Kind == EnumProvider.SyntaxKind.EndOfLineTrivia)
            ? SyntaxFactory.TriviaList()
            : trivia;
    }
}
