using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.LinterCop.CodeFixes;

[CodeFixProvider(nameof(BuiltInDateTimeMethodCodeFixProvider))]
public sealed class BuiltInDateTimeMethodCodeFixProvider : CodeFixProvider
{
#if NETSTANDARD2_1
    // C# 9 records require 'System.Runtime.CompilerServices.IsExternalInit' which doesn't exist in netstandard2.1.
    // We use a regular class for netstandard2.1 and a record for .NET 8+ to maintain compatibility with both targets.
    private sealed class CodeFixProperties
    {
        public string ReplacementMethodName { get; }

        private CodeFixProperties(string _replacementMethodName)
        {
            ReplacementMethodName = _replacementMethodName;
        }

        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(ReplacementMethodName), out var _replacementMethodName) || string.IsNullOrEmpty(_replacementMethodName))
                return null;

            return new CodeFixProperties(_replacementMethodName);
        }
    }
#endif

#if NET8_0_OR_GREATER
    private sealed record CodeFixProperties(string ReplacementMethodName)
    {
        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(ReplacementMethodName), out var _replacementMethodName) || string.IsNullOrEmpty(_replacementMethodName))
                return null;

            return new CodeFixProperties(_replacementMethodName);
        }
    }
#endif

    private sealed class BuiltInDateTimeMethodCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public BuiltInDateTimeMethodCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.BuiltInDateTimeMethod.Id);

    // Not the batch fixer: calls can be nested ('Date2DMY(DT2Date(x), 1)'), and merging the separate
    // text edits of an outer and an inner fix leaves unbalanced parentheses.
    public sealed override FixAllProvider GetFixAllProvider() =>
        FixAllProvider.Create(FixAllAsync);

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);

        var diagnostic = context.Diagnostics
            .FirstOrDefault(d => d.Id == DiagnosticDescriptors.BuiltInDateTimeMethod.Id);

        if (diagnostic is null || !TryGetFix(syntaxRoot, diagnostic, out var invocation, out var replacementMethodName))
            return;

        context.RegisterCodeFix(
            new BuiltInDateTimeMethodCodeAction(
                LinterCopAnalyzers.BuiltInDateTimeMethodCodeAction,
                _ => Task.FromResult(document.WithSyntaxRoot(
                    syntaxRoot.ReplaceNode(invocation, Rewrite(invocation, replacementMethodName)))),
                nameof(BuiltInDateTimeMethodCodeFixProvider),
                generateFixAll: true),
            diagnostic);
    }

    private static async Task<Document?> FixAllAsync(FixAllContext fixAllContext, Document document,
        Optional<ImmutableArray<TextSpan>> fixAllSpans)
    {
        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(fixAllContext.CancellationToken).ConfigureAwait(false);
        var diagnostics = await fixAllContext.GetDocumentDiagnosticsAsync(document).ConfigureAwait(false);

        // The SDK passes empty spans for every Fix All scope; non-empty spans only filter the diagnostics.
        ImmutableArray<TextSpan> regions = fixAllSpans.HasValue ? fixAllSpans.Value : default;

        var replacements = new Dictionary<SyntaxNode, string>();
        foreach (var diagnostic in diagnostics)
        {
            if (!regions.IsDefaultOrEmpty && !regions.Any(region => region.IntersectsWith(diagnostic.Location.SourceSpan)))
                continue;

            if (TryGetFix(syntaxRoot, diagnostic, out var invocation, out var replacementMethodName))
                replacements[invocation] = replacementMethodName;
        }

        // The callback receives an outer call with its nested calls already rewritten.
        return document.WithSyntaxRoot(syntaxRoot.ReplaceNodes(
            replacements.Keys,
            (original, rewritten) => Rewrite((InvocationExpressionSyntax)rewritten, replacements[original])));
    }

    private static bool TryGetFix(SyntaxNode syntaxRoot, Diagnostic diagnostic,
        [NotNullWhen(true)] out InvocationExpressionSyntax? invocation, [NotNullWhen(true)] out string? replacementMethodName)
    {
        invocation = syntaxRoot.FindNode(diagnostic.Location.SourceSpan) as InvocationExpressionSyntax;
        replacementMethodName = CodeFixProperties.TryParse(diagnostic.Properties)?.ReplacementMethodName;

        if (invocation is null || replacementMethodName is null || invocation.ArgumentList.Arguments.Count == 0)
            return false;

        // The rewrite drops the tokens around the operand, which would drop or unbalance a directive on them.
        TextSpan span = invocation.Span;
        return !invocation.DescendantTrivia().Any(trivia => trivia.IsDirective && span.Contains(trivia.Span));
    }

    private static InvocationExpressionSyntax Rewrite(InvocationExpressionSyntax invocation, string replacementMethodName)
    {
        var operand = invocation.ArgumentList.Arguments[0];

        var memberAccess = SyntaxFactory.MemberAccessExpression(
            ParenthesizeIfNeeded(operand.WithoutTrivia()),
            replacementMethodName);

        var commentsBeforeOperand = GetComments(invocation, TextSpan.FromBounds(invocation.Span.Start, operand.Span.Start));
        var commentsAfterOperand = TrimAfterLastComment(
            GetComments(invocation, TextSpan.FromBounds(operand.Span.End, invocation.Span.End)));

        return SyntaxFactory.InvocationExpression(memberAccess)
            .WithLeadingTrivia(invocation.GetLeadingTrivia().AddRange(commentsBeforeOperand))
            .WithTrailingTrivia(commentsAfterOperand.Concat(invocation.GetTrailingTrivia()));
    }

    // Member access binds tighter than any operator: 'MyDate + 5' has to become '(MyDate + 5).Day()'.
    private static CodeExpressionSyntax ParenthesizeIfNeeded(CodeExpressionSyntax operand) =>
        operand is NameSyntax
            or MemberAccessExpressionSyntax
            or InvocationExpressionSyntax
            or ElementAccessExpressionSyntax
            or LiteralExpressionSyntax
            or ParenthesizedExpressionSyntax
            ? operand
            : SyntaxFactory.ParenthesizedExpression(operand);

    // Everything from the first comment on, because a line comment needs the line break that follows it.
    private static ImmutableArray<SyntaxTrivia> GetComments(SyntaxNode node, TextSpan span) =>
        node.DescendantTrivia()
            .Where(trivia => span.Contains(trivia.Span))
            .SkipWhile(trivia => !IsComment(trivia))
            .ToImmutableArray();

    // Drops the line breaks and indentation of the removed tokens, except the one line break a line comment needs.
    // The syntax differ of SDK 14.0 to 15.x throws when a changed text starts or ends with a line break that the
    // replaced text lacks, so the result starts with a space and ends with the indentation of the last removed token.
    private static ImmutableArray<SyntaxTrivia> TrimAfterLastComment(ImmutableArray<SyntaxTrivia> trivia)
    {
        if (trivia.IsEmpty)
            return trivia;

        var lastComment = trivia.Last(IsComment);
        var trimmed = trivia
            .Take(trivia.LastIndexOf(lastComment) + 1)
            .Prepend(SyntaxFactory.Space);

        if (lastComment.Kind == EnumProvider.SyntaxKind.LineCommentTrivia
            || lastComment.Kind == EnumProvider.SyntaxKind.SingleLineDocumentationCommentTrivia)
        {
            if (!EndsWithLineBreak(lastComment))
                trimmed = trimmed.Append(trivia.Last(EndsWithLineBreak));

            trimmed = trimmed.Append(IsComment(trivia[^1]) || EndsWithLineBreak(trivia[^1]) ? SyntaxFactory.Space : trivia[^1]);
        }

        return trimmed.ToImmutableArray();
    }

    private static bool EndsWithLineBreak(SyntaxTrivia trivia) => trivia.ToFullString().EndsWith('\n');

    private static bool IsComment(SyntaxTrivia trivia) =>
        trivia.Kind == EnumProvider.SyntaxKind.CommentTrivia
        || trivia.Kind == EnumProvider.SyntaxKind.LineCommentTrivia
        || trivia.Kind == EnumProvider.SyntaxKind.MultiLineDocumentationCommentTrivia
        || trivia.Kind == EnumProvider.SyntaxKind.SingleLineDocumentationCommentTrivia;
}
