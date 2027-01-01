using System.Collections.Immutable;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(UseValidateForFieldAssignmentCodeFixProvider))]
public sealed class UseValidateForFieldAssignmentCodeFixProvider : CodeFixProvider
{
    private sealed class UseValidateForFieldAssignmentCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public UseValidateForFieldAssignmentCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.UseValidateForFieldAssignment.Id);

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
        SyntaxNode node = syntaxRoot.FindNode(span);

        var assignment = node.FirstAncestorOrSelf<AssignmentStatementSyntax>();
        if (assignment is null || !CanRewrite(assignment))
            return;

        ctx.RegisterCodeFix(
            CreateCodeAction(assignment, document, generateFixAll: true),
            ctx.Diagnostics[0]);
    }

    private static bool CanRewrite(AssignmentStatementSyntax assignment)
    {
        // An index write (Rec."My Field"[1] := 'A') changes one character, which Validate cannot express.
        if (assignment.Target is not (MemberAccessExpressionSyntax or IdentifierNameSyntax))
            return false;

        // The rewrite drops the assignment token, which would drop or unbalance a directive around it.
        TextSpan span = assignment.Span;
        return !assignment.DescendantTrivia().Any(trivia => trivia.IsDirective && span.Contains(trivia.Span));
    }

    private static UseValidateForFieldAssignmentCodeAction CreateCodeAction(AssignmentStatementSyntax assignment, Document document, bool generateFixAll)
    {
        return new UseValidateForFieldAssignmentCodeAction(
            PlatformCopAnalyzers.UseValidateForFieldAssignmentCodeAction,
            ct => ApplyFix(document, assignment, ct),
            nameof(UseValidateForFieldAssignmentCodeFixProvider),
            generateFixAll);
    }

    private static async Task<Document> ApplyFix(Document document, AssignmentStatementSyntax assignment, CancellationToken cancellationToken)
    {
        Task<SyntaxNode> syntaxRootTask = document.GetSyntaxRootAsync(cancellationToken);

        // Rec."Field" := Value becomes Rec.Validate("Field", Value); a bare "Field" becomes a bare Validate call.
        var memberAccess = assignment.Target as MemberAccessExpressionSyntax;
        if ((memberAccess?.Name ?? assignment.Target) is not IdentifierNameSyntax fieldName)
            return document;

        // Elastic trivia on the new tokens would make the formatter re-indent the comments and directives before the
        // statement and move the ones inside it, so every new token gets explicit trivia.
        var validateName = SyntaxFactory.IdentifierName("Validate").WithoutTrivia();
        CodeExpressionSyntax validateExpression = memberAccess is null
            ? validateName
            : memberAccess.WithName(validateName.WithLeadingTrivia(fieldName.GetLeadingTrivia()));

        var arguments = default(SeparatedSyntaxList<CodeExpressionSyntax>);
        arguments = arguments.Add(fieldName.WithoutTrivia());
        arguments = arguments.Add(GetValueArgument(assignment));

        var argumentList = SyntaxFactory.ArgumentList(
            SyntaxFactory.Token(default, EnumProvider.SyntaxKind.OpenParenToken, default),
            arguments,
            SyntaxFactory.Token(default, EnumProvider.SyntaxKind.CloseParenToken, default));
        argumentList = argumentList.ReplaceToken(argumentList.Arguments.GetSeparator(0), CreateComma(assignment));

        var validateInvocation = SyntaxFactory.InvocationExpression(validateExpression, argumentList);
        // Reuse the original semicolon token: statements directly before 'else' have none,
        // and fabricating one would produce non-compiling code.
        var expressionStatement = SyntaxFactory.ExpressionStatement(validateInvocation, assignment.SemicolonToken)
            .WithTriviaFrom(assignment);

        var root = await syntaxRootTask.ConfigureAwait(false);
        if (root is null)
            return document;

        var newRoot = root.ReplaceNode(assignment, expressionStatement);
        return document.WithSyntaxRoot(newRoot);
    }

    private static CodeExpressionSyntax GetValueArgument(AssignmentStatementSyntax assignment)
    {
        // Without a semicolon the trivia after the value ends the statement and belongs after the closing parenthesis.
        return assignment.GetLastToken() == assignment.Source.GetLastToken()
            ? assignment.Source.WithTrailingTrivia(SyntaxFactory.TriviaList())
            : assignment.Source;
    }

    // The comma takes the place of the assignment token, so it takes over the comments and the line break around it.
    private static SyntaxToken CreateComma(AssignmentStatementSyntax assignment)
    {
        var before = assignment.Target.GetTrailingTrivia().Concat(assignment.AssignmentToken.LeadingTrivia).ToList();
        if (before.All(trivia => string.IsNullOrWhiteSpace(trivia.ToString())))
            before.Clear();

        // A value on the same line as the assignment token may follow it without a space.
        var after = assignment.AssignmentToken.TrailingTrivia;
        if (after.Count == 0)
            after = SyntaxFactory.TriviaList(SyntaxFactory.Space);

        return SyntaxFactory.Token(SyntaxFactory.TriviaList(before), EnumProvider.SyntaxKind.CommaToken, after);
    }
}
