using System.Collections.Immutable;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.FormattingCop.CodeFixes;

[CodeFixProvider(nameof(RemoveDeclarationSemicolonCodeFix))]
public sealed class RemoveDeclarationSemicolonCodeFix : CodeFixProvider
{
    private sealed class RemoveDeclarationSemicolonCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll => true;
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public RemoveDeclarationSemicolonCodeAction(Func<CancellationToken, Task<Document>> createChangedDocument)
            : base(FormattingCopAnalyzers.SemicolonAfterMethodOrTriggerDeclarationCodeAction,
                createChangedDocument, nameof(RemoveDeclarationSemicolonCodeFix))
        {
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.SemicolonAfterMethodOrTriggerDeclaration.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
        WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var document = context.Document;
        var root = await document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
            return;

        foreach (var diagnostic in context.Diagnostics)
        {
            var span = diagnostic.Location.SourceSpan;
            if (span.Length != 1 || !root.FullSpan.Contains(span))
                continue;

            var token = root.FindToken(span.Start);
            if (token.Kind != EnumProvider.SyntaxKind.SemicolonToken ||
                token.Parent is not MethodOrTriggerDeclarationSyntax { Body: not null } declaration ||
                declaration.SemicolonToken.Span != span)
            {
                continue;
            }

            context.RegisterCodeFix(
                new RemoveDeclarationSemicolonCodeAction(ct => RemoveSemicolonAsync(document, span, ct)), diagnostic);
        }
    }

    private static async Task<Document> RemoveSemicolonAsync(
        Document document, TextSpan span, CancellationToken cancellationToken)
    {
        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);

        var line = text.Lines.GetLineFromPosition(span.Start);
        var lineEnd = line.End;
        var start = span.Start;
        var end = span.End;
        while (start > line.Start && SyntaxFacts.IsWhitespace(text[start - 1]))
            start--;
        while (end < lineEnd && SyntaxFacts.IsWhitespace(text[end]))
            end++;

        if (start == line.Start && end == lineEnd)
            return document.WithText(text.WithChanges(new TextChange(line.SpanIncludingLineBreak, string.Empty)));

        // Keep indentation and whitespace before following code or comments.
        if (start == line.Start)
            start = span.Start;
        if (end < lineEnd)
            end = span.End;

        var needsSpace = start > line.Start && end < lineEnd &&
            SyntaxFacts.IsIdentifierPartCharacter(text[start - 1]) &&
            SyntaxFacts.IsIdentifierStartCharacter(text[end]);

        return document.WithText(text.WithChanges(new TextChange(TextSpan.FromBounds(start, end), needsSpace ? " " : string.Empty)));
    }
}
