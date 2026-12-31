using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(MandatoryFieldMissingOnApiPageCodeFix))]
public sealed class MandatoryFieldMissingOnApiPageCodeFix : CodeFixProvider
{
    private static readonly ImmutableArray<(string RecField, string ControlName)> MandatoryFields =
        ImmutableArray.Create(
            (RecField: "SystemId", ControlName: "id"),
            (RecField: "SystemModifiedAt", ControlName: "lastModifiedDateTime"));

    private sealed class MandatoryFieldMissingOnApiPageCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;


        public MandatoryFieldMissingOnApiPageCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument, string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.MandatoryFieldMissingOnApiPage.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
         WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;
        TextSpan span = context.Span;
        CancellationToken cancellationToken = context.CancellationToken;

        SyntaxNode? syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        if (syntaxRoot?.FindNode(span).FirstAncestorOrSelf<PageSyntax>() is not { } page)
            return;

        // Decide here whether there is anything to insert, so that no quick fix is offered that changes nothing.
        if (FindSingleRepeater(page) is not { } repeater)
            return;

        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (semanticModel?.GetDeclaredSymbol(page, cancellationToken) is not IPageTypeSymbol pageTypeSymbol)
            return;

        var insertable = GetInsertableFields(pageTypeSymbol);
        if (insertable.Count == 0)
            return;

        context.RegisterCodeFix(
            new MandatoryFieldMissingOnApiPageCodeAction(
                PlatformCopAnalyzers.MandatoryFieldMissingOnApiPageCodeAction,
                _ => Task.FromResult(document.WithSyntaxRoot(
                    syntaxRoot.ReplaceNode(repeater, InsertFields(repeater, insertable)))),
                nameof(MandatoryFieldMissingOnApiPageCodeFix),
                generateFixAll: true),
            context.Diagnostics[0]);
    }

    private static PageGroupSyntax? FindSingleRepeater(PageSyntax page)
    {
        var repeaters = page
            .DescendantNodes()
            .OfType<PageGroupSyntax>()
            .Where(g => g.ControlKeyword.ValueText.IsSameName("repeater"))
            .ToArray();

        return repeaters.Length == 1 ? repeaters[0] : null;
    }

    // The control name alone decides. A control that already carries the name either exposes the mandatory field, in
    // whatever spelling, or shows something else (another expression, a field of another record variable); inserting a
    // second control with that name would not compile in either case.
    private static List<(string RecField, string ControlName)> GetInsertableFields(IPageTypeSymbol page) =>
        MandatoryFields
            .Where(field => !page.FlattenedControls.Any(c => SemanticFacts.IsSameName(c.Name, field.ControlName)))
            .ToList();

    private static PageGroupSyntax InsertFields(PageGroupSyntax repeater, List<(string RecField, string ControlName)> fields)
    {
        var referenceField = repeater.Controls.OfType<PageFieldSyntax>().FirstOrDefault();
        var eolTrivia =
            referenceField?
                .GetLastToken()
                .TrailingTrivia
                .FirstOrDefault(t => t.IsKind(EnumProvider.SyntaxKind.EndOfLineTrivia));

        // Only the indentation: the rest of the leading trivia (comments, directives) belongs to the reference field.
        var indentation = SyntaxFactory.TriviaList(
            referenceField?.GetLeadingTrivia().Reverse().TakeWhile(t => t.IsKind(EnumProvider.SyntaxKind.WhiteSpaceTrivia))
            ?? Enumerable.Empty<SyntaxTrivia>());

        var newControls = fields
            .Select(f => (ControlBaseSyntax)CreatePageField(f.ControlName, f.RecField, eolTrivia).WithLeadingTrivia(indentation))
            .ToList();

        // A directive that closes a block around the last control (#endif, #endregion, #pragma warning restore) is
        // leading trivia of the token after the controls. Keep it before the new controls, so they stay outside the block.
        if (repeater.Controls.Any())
        {
            var nextToken = repeater.Controls.Last().GetLastToken().GetNextToken();
            var nextLeading = nextToken.LeadingTrivia.ToList();
            int directivesEnd = nextLeading.FindLastIndex(t => t.IsDirective) + 1;
            if (directivesEnd > 0)
            {
                newControls[0] = newControls[0].WithLeadingTrivia(
                    SyntaxFactory.TriviaList(nextLeading.Take(directivesEnd).Concat(indentation)));
                repeater = repeater.ReplaceToken(nextToken,
                    nextToken.WithLeadingTrivia(SyntaxFactory.TriviaList(nextLeading.Skip(directivesEnd))));
            }
        }

        return repeater.WithControls(repeater.Controls.AddRange(newControls));
    }

    private static PageFieldSyntax CreatePageField(string controlName, string fieldName, SyntaxTrivia? endOfLineTrivia)
    {
        var empty = SyntaxFactory.TriviaList();
        var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);
        var eol = endOfLineTrivia is null
            ? SyntaxFactory.TriviaList()
            : SyntaxFactory.TriviaList(endOfLineTrivia.Value);

        return SyntaxFactory.PageField(
            SyntaxFactory.Token(EnumProvider.SyntaxKind.FieldKeyword),
            SyntaxFactory.Token(EnumProvider.SyntaxKind.OpenParenToken),
            SyntaxFactory.IdentifierName(controlName),
            SyntaxFactory.Token(EnumProvider.SyntaxKind.SemicolonToken),
            CreateRecFieldExpression(fieldName),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.CloseParenToken, space),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.OpenBraceToken, space),
            SyntaxFactory.PropertyList(),
            default,
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.CloseBraceToken, eol));
    }

    private static QualifiedNameSyntax CreateRecFieldExpression(string fieldName)
    {
        // Builds: Rec.<FieldName>
        return SyntaxFactory.QualifiedName(
            SyntaxFactory.IdentifierName("Rec"),
            SyntaxFactory.IdentifierName(fieldName));
    }
}
