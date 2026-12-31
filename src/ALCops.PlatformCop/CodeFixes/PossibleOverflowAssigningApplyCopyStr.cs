using System.Collections.Immutable;
using ALCops.Common.Reflection;
using ALCops.PlatformCop.Analyzers;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(PossibleOverflowAssigningApplyCopyStrCodeFixProvider))]
public sealed class PossibleOverflowAssigningApplyCopyStrCodeFixProvider : CodeFixProvider
{
    private const string TextClassName = "Text";
    private const string CopyStrMethodName = "CopyStr";
    private const string MaxStrLenMethodName = "MaxStrLen";
    private const int StartPositionForCopyStr = 1;

    private sealed class PossibleOverflowAssigningApplyCopyStrCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.Refactor;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public PossibleOverflowAssigningApplyCopyStrCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.PossibleOverflowAssigning.Id);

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
        // CopyStr truncates text; AL has no counterpart that narrows a number
        if (ctx.Diagnostics[0].Properties.ContainsKey(PossibleOverflowAssigning.NumericNarrowingProperty))
            return;

        // The arguments of Get are key values: none of them names the field whose length CopyStr would need,
        // and a truncated key silently looks up another record
        if (ctx.Diagnostics[0].Properties.ContainsKey(PossibleOverflowAssigning.KeyValueProperty))
            return;

        SyntaxNode node = syntaxRoot.FindNode(span);
        ctx.RegisterCodeFix(CreateCodeAction(node, document, generateFixAll: true), ctx.Diagnostics[0]);
    }

    private static PossibleOverflowAssigningApplyCopyStrCodeAction CreateCodeAction(SyntaxNode node, Document document, bool generateFixAll)
    {
        return new PossibleOverflowAssigningApplyCopyStrCodeAction(
            PlatformCopAnalyzers.PossibleOverflowAssigningApplyCopyStrCodeAction,
            ct => ApplyCopyStr(document, node, ct),
            nameof(PossibleOverflowAssigningApplyCopyStrCodeAction),
            generateFixAll);
    }

    private static async Task<Document> ApplyCopyStr(Document document, SyntaxNode node, CancellationToken cancellationToken)
    {
        if (node is not ExpressionSyntax sourceExpression)
            return document;

        return GetValueContainer(node) switch
        {
            AssignmentStatementSyntax assignmentStatement =>
                await HandleAssignmentStatement(document, sourceExpression, assignmentStatement, cancellationToken).ConfigureAwait(false),
            ExitStatementSyntax exitStatement =>
                await HandleExitStatement(document, sourceExpression, exitStatement, cancellationToken).ConfigureAwait(false),
            ArgumentListSyntax { Parent: InvocationExpressionSyntax invocation } =>
                await HandleFieldMethodInvocation(document, sourceExpression, invocation, cancellationToken).ConfigureAwait(false),
            _ => document
        };
    }

    // The node that holds the reported value directly: the assignment, the exit statement or the argument list.
    // Searching all ancestors instead would find the assignment around 'Found := MyTable.Get(Value)'.
    private static SyntaxNode? GetValueContainer(SyntaxNode node)
    {
        SyntaxNode? container = node.Parent;
        while (container is ParenthesizedExpressionSyntax)
            container = container.Parent;

        return container;
    }

    private static async Task<Document> HandleAssignmentStatement(Document document, ExpressionSyntax sourceExpression,
        AssignmentStatementSyntax assignmentStatement, CancellationToken cancellationToken)
    {
        // Get the target variable name (left side of assignment)
        if (assignmentStatement.Target is not { } targetExpression)
            return document;

        // Create Text.CopyStr(source, 1, Text.MaxStrLen(target)) expression
        var copyStrExpression = CreateCopyStrExpressionWithMaxStrLen(sourceExpression, targetExpression);

        // Replace the source expression with the CopyStr call in the assignment
        var newAssignmentStatement = assignmentStatement.ReplaceNode(sourceExpression, copyStrExpression);

        return await ReplaceNodeInDocument(document, assignmentStatement, newAssignmentStatement, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<Document> HandleExitStatement(Document document, ExpressionSyntax sourceExpression,
        ExitStatementSyntax exitStatement, CancellationToken cancellationToken)
    {
        // Get the method declaration to extract return type length
        if (exitStatement.GetFirstParent(EnumProvider.SyntaxKind.MethodDeclaration) is not MethodDeclarationSyntax methodDeclaration ||
            methodDeclaration.ReturnValue?.DataType.DataType is not LengthDataTypeSyntax lengthDataType ||
            lengthDataType.Length.Value is not int returnTypeLength)
        {
            return document;
        }

        // Create Text.CopyStr(source, 1, returnTypeLength) expression
        var copyStrExpression = CreateCopyStrExpressionWithLength(sourceExpression, returnTypeLength);

        // Replace the source expression with the CopyStr call in the exit statement
        var newExitStatement = exitStatement.ReplaceNode(sourceExpression, copyStrExpression);

        return await ReplaceNodeInDocument(document, exitStatement, newExitStatement, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<Document> HandleFieldMethodInvocation(Document document, ExpressionSyntax sourceExpression,
        InvocationExpressionSyntax invocationExpression, CancellationToken cancellationToken)
    {
        // Validate(Field, Value) and SetFilter(Field, Filter, Value, ...)
        if (invocationExpression.ArgumentList?.Arguments.Count < 2)
            return document;

        var targetFieldExpression = GetTargetFieldExpression(invocationExpression);
        if (targetFieldExpression == null)
            return document;

        // Create Text.CopyStr(source, 1, Text.MaxStrLen(targetFieldExpression)) expression
        var copyStrExpression = CreateCopyStrExpressionWithMaxStrLen(sourceExpression, targetFieldExpression);

        // Replace the source expression with the CopyStr call in the invocation
        var newInvocationExpression = invocationExpression.ReplaceNode(sourceExpression, copyStrExpression);

        return await ReplaceNodeInDocument(document, invocationExpression, newInvocationExpression, cancellationToken).ConfigureAwait(false);
    }

    private static ExpressionSyntax? GetTargetFieldExpression(InvocationExpressionSyntax invocationExpression)
    {
        var firstArgument = invocationExpression.ArgumentList?.Arguments[0];
        if (firstArgument is not CodeExpressionSyntax fieldExpression)
            return null;

        // MyTable.Validate(MyField, ...) names the field without its record; MyTable.Validate(MyTable.MyField, ...) already has it
        if (fieldExpression is IdentifierNameSyntax fieldName &&
            invocationExpression.Expression is MemberAccessExpressionSyntax memberAccess)
        {
            var tableExpression = memberAccess.Expression;
            // Create MyTable.MyField expression for MaxStrLen
            return SyntaxFactory.MemberAccessExpression(tableExpression, fieldName);
        }

        // Fallback: use the first argument as is
        return fieldExpression;
    }

    private static InvocationExpressionSyntax CreateCopyStrExpressionWithMaxStrLen(ExpressionSyntax sourceExpression, ExpressionSyntax targetExpression)
    {
        // Create: Text.CopyStr(sourceExpression, 1, Text.MaxStrLen(targetExpression))
        var maxStrLenExpression = CreateMaxStrLenExpression(targetExpression);
        return CreateCopyStrExpression(sourceExpression, maxStrLenExpression);
    }

    private static InvocationExpressionSyntax CreateCopyStrExpressionWithLength(ExpressionSyntax sourceExpression, int length)
    {
        // Create: Text.CopyStr(sourceExpression, 1, length)
        var lengthLiteral = CreateIntegerLiteral(length);
        return CreateCopyStrExpression(sourceExpression, lengthLiteral);
    }

    private static InvocationExpressionSyntax CreateCopyStrExpression(ExpressionSyntax sourceExpression, ExpressionSyntax lengthExpression)
    {
        // Create: Text.CopyStr(sourceExpression, 1, lengthExpression)
        var textIdentifier = CreateTextIdentifier();
        var copyStrMemberAccess = SyntaxFactory.MemberAccessExpression(textIdentifier, CreateCopyStringIdentifier());
        var startPositionLiteral = CreateIntegerLiteral(StartPositionForCopyStr);

        var copyStrArguments = default(SeparatedSyntaxList<CodeExpressionSyntax>)
            .Add((CodeExpressionSyntax)sourceExpression.WithoutTrivia())
            .Add(startPositionLiteral)
            .Add((CodeExpressionSyntax)lengthExpression);
        var copyStrArgumentList = SyntaxFactory.ArgumentList(copyStrArguments);
        var copyStrInvocation = SyntaxFactory.InvocationExpression(copyStrMemberAccess, copyStrArgumentList);

        return copyStrInvocation.WithTriviaFrom(sourceExpression);
    }

    private static InvocationExpressionSyntax CreateMaxStrLenExpression(ExpressionSyntax targetExpression)
    {
        // Create: Text.MaxStrLen(targetExpression)
        var textIdentifier = CreateTextIdentifier();
        var maxStrLenMemberAccess = SyntaxFactory.MemberAccessExpression(textIdentifier, CreateMaxStringLengthIdentifier());
        var maxStrLenArguments = default(SeparatedSyntaxList<CodeExpressionSyntax>).Add((CodeExpressionSyntax)CopyWithoutComments(targetExpression));
        var maxStrLenArgumentList = SyntaxFactory.ArgumentList(maxStrLenArguments);
        return SyntaxFactory.InvocationExpression(maxStrLenMemberAccess, maxStrLenArgumentList);
    }

    // Comments, directives and line breaks around and inside the original stay there and must not be duplicated,
    // so a gap between two tokens of the copy is at most one space
    private static ExpressionSyntax CopyWithoutComments(ExpressionSyntax expression)
    {
        List<SyntaxToken> tokens = expression.DescendantTokens().ToList();

        return expression.ReplaceTokens(tokens, (original, _) =>
        {
            int next = tokens.IndexOf(original) + 1;
            bool keepSpace = next < tokens.Count &&
                (original.TrailingTrivia.Count > 0 || tokens[next].LeadingTrivia.Count > 0) &&
                !original.IsKind(EnumProvider.SyntaxKind.DotToken) &&
                !tokens[next].IsKind(EnumProvider.SyntaxKind.DotToken);

            var withoutLeading = original.WithLeadingTrivia(SyntaxFactory.TriviaList());
            return keepSpace
                ? withoutLeading.WithTrailingTrivia(SyntaxFactory.Space)
                : withoutLeading.WithTrailingTrivia(SyntaxFactory.TriviaList());
        });
    }

    private static IdentifierNameSyntax CreateCopyStringIdentifier()
        => SyntaxFactory.IdentifierName(CopyStrMethodName);

    private static IdentifierNameSyntax CreateTextIdentifier()
        => SyntaxFactory.IdentifierName(TextClassName);

    private static IdentifierNameSyntax CreateMaxStringLengthIdentifier()
            => SyntaxFactory.IdentifierName(MaxStrLenMethodName);

    private static LiteralExpressionSyntax CreateIntegerLiteral(int value)
    {
        return SyntaxFactory.LiteralExpression(SyntaxFactory.Int32SignedLiteralValue(SyntaxFactory.Literal(value)));
    }

    private static async Task<Document> ReplaceNodeInDocument<T>(Document document, T oldNode, T newNode, CancellationToken cancellationToken)
      where T : SyntaxNode
    {
        var syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        var newRoot = syntaxRoot?.ReplaceNode(oldNode, newNode);
        return newRoot != null ? document.WithSyntaxRoot(newRoot) : document;
    }
}