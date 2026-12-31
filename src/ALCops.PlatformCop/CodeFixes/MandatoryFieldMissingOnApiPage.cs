using System.Collections.Immutable;
using System.Text.RegularExpressions;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(MandatoryFieldMissingOnApiPageCodeFix))]
public sealed class MandatoryFieldMissingOnApiPageCodeFix : CodeFixProvider
{
#if NETSTANDARD2_1
    // C# 9 records require 'System.Runtime.CompilerServices.IsExternalInit' which doesn't exist in netstandard2.1.
    // We use a regular class for netstandard2.1 and a record for .NET 8+ to maintain compatibility with both targets.
    private sealed class CodeFixProperties
    {
        public string ControlName { get; }

        private CodeFixProperties(string controlName)
        {
            ControlName = controlName;
        }

        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(ControlName), out var controlName) || string.IsNullOrEmpty(controlName))
                return null;

            return new CodeFixProperties(controlName);
        }
    }
#endif

#if NET8_0_OR_GREATER
    private sealed record CodeFixProperties(string ControlName)
    {
        public static CodeFixProperties? TryParse(ImmutableDictionary<string, string>? properties)
        {
            if (properties is null)
                return null;

            if (!properties.TryGetValue(nameof(ControlName), out var controlName) || string.IsNullOrEmpty(controlName))
                return null;

            return new CodeFixProperties(controlName);
        }
    }
#endif

    private static readonly ImmutableArray<(string RecField, string ControlName)> MandatoryFields =
        ImmutableArray.Create(
            (RecField: "SystemId", ControlName: "id"),
            (RecField: "SystemModifiedAt", ControlName: "lastModifiedDateTime"));

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(2);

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

        if (FindSingleRepeater(page) is not { } repeater)
            return;

        var text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        var semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (semanticModel?.GetDeclaredSymbol(page, cancellationToken) is not IPageTypeSymbol pageTypeSymbol)
            return;

        // One page can carry a diagnostic per mandatory field; only those whose control is inserted get the fix.
        var insertable = GetInsertableFields(pageTypeSymbol, page);
        var fixableDiagnostics = context.Diagnostics
            .Where(d => CodeFixProperties.TryParse(d.Properties) is { } properties &&
                insertable.Any(f => f.ControlName == properties.ControlName))
            .ToImmutableArray();
        if (fixableDiagnostics.IsEmpty)
            return;

        context.RegisterCodeFix(
            new MandatoryFieldMissingOnApiPageCodeAction(
                PlatformCopAnalyzers.MandatoryFieldMissingOnApiPageCodeAction,
                _ => Task.FromResult(document.WithSyntaxRoot(
                    syntaxRoot.ReplaceNode(repeater, InsertFields(repeater, insertable, text, syntaxRoot.GetLineBreak())))),
                nameof(MandatoryFieldMissingOnApiPageCodeFix),
                generateFixAll: true),
            fixableDiagnostics);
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

    // The name alone decides. A control that already carries it either exposes the mandatory field, in whatever spelling,
    // or shows something else, and the compiler rejects a control that shares its name with another control, an action or
    // a procedure of the page. Views share that name space too, but an API page cannot have them.
    private static List<(string RecField, string ControlName)> GetInsertableFields(IPageTypeSymbol pageTypeSymbol, PageSyntax page)
    {
        var disabledTexts = page.DescendantTrivia()
            .Where(t => t.IsKind(EnumProvider.SyntaxKind.DisabledTextTrivia))
            .Select(t => t.ToString())
            .ToArray();

        var memberNames = pageTypeSymbol.FlattenedControls.Select(c => c.Name)
            .Concat(pageTypeSymbol.FlattenedActions.Select(a => a.Name))
            .Concat(pageTypeSymbol.GetMembers().Where(m => m.Kind == EnumProvider.SymbolKind.Method).Select(m => m.Name))
            .ToArray();

        return MandatoryFields
            .Where(field =>
                !memberNames.Any(name => SemanticFacts.IsSameName(name, field.ControlName)) &&
                !disabledTexts.Any(text => DeclaresMember(text, field.ControlName)))
            .ToList();
    }

    // The members in an inactive #if branch are plain text, not nodes, but clash with an inserted control as soon as the
    // branch becomes active. This matches 'field(id;', 'group(id)' and 'procedure id(' with any spacing, casing and quoting.
    private static bool DeclaresMember(string disabledText, string name) =>
        Regex.IsMatch(
            disabledText,
            $@"\(\s*(?:{name}|""{name}"")\s*[;)]|\bprocedure\s*(?:\b{name}|""{name}"")\s*\(",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
            RegexTimeout);

    private static PageGroupSyntax InsertFields(
        PageGroupSyntax repeater, List<(string RecField, string ControlName)> fields, SourceText text, SyntaxTrivia lineBreak)
    {
        string repeaterIndentation = GetLineIndentation(text, repeater);

        // Align with the first field when it starts its own line, otherwise go one level deeper than the repeater.
        var indentation = ToTrivia(repeater.Controls.FirstOrDefault() is { } first && StartsLine(first)
            ? GetLineIndentation(text, first)
            : repeaterIndentation + GetIndentationUnit(text, repeater, repeaterIndentation));

        var newControls = fields
            .Select(f => (ControlBaseSyntax)CreatePageField(f.ControlName, f.RecField, lineBreak).WithLeadingTrivia(indentation))
            .ToList();

        var previousToken = GetTokenBeforeInsertion(repeater);
        var nextToken = previousToken.GetNextToken();
        var newPreviousToken = previousToken;
        var newNextToken = nextToken;

        if (EndsLine(previousToken))
        {
            // A directive that closes a block around the last control (#endif, #endregion, #pragma warning restore) is
            // leading trivia of the next token. Keep it before the new controls, so they stay outside the block.
            var nextLeading = nextToken.LeadingTrivia.ToList();
            int directivesEnd = nextLeading.FindLastIndex(t => t.IsDirective) + 1;
            if (directivesEnd > 0)
            {
                newControls[0] = newControls[0].WithLeadingTrivia(
                    SyntaxFactory.TriviaList(nextLeading.Take(directivesEnd).Concat(indentation)));
                newNextToken = nextToken.WithLeadingTrivia(SyntaxFactory.TriviaList(nextLeading.Skip(directivesEnd)));
            }
        }
        else
        {
            // The braces share a line: give the new controls and the token after them a line of their own.
            newPreviousToken = previousToken.WithTrailingTrivia(SyntaxFactory.TriviaList(
                previousToken.TrailingTrivia
                    .Reverse()
                    .SkipWhile(t => t.IsKind(EnumProvider.SyntaxKind.WhiteSpaceTrivia))
                    .Reverse()
                    .Append(lineBreak)));
            newNextToken = nextToken.WithLeadingTrivia(ToTrivia(repeaterIndentation).AddRange(nextToken.LeadingTrivia));
        }

        repeater = repeater.ReplaceTokens(
            new[] { previousToken, nextToken },
            (original, _) => original == previousToken ? newPreviousToken : newNextToken);

        return repeater.WithControls(repeater.Controls.AddRange(newControls));
    }

    private static SyntaxToken GetTokenBeforeInsertion(PageGroupSyntax repeater)
    {
        if (repeater.Controls.Any())
            return repeater.Controls.Last().GetLastToken();

        return repeater.PropertyList is { } propertyList && propertyList.Properties.Any()
            ? propertyList.GetLastToken()
            : repeater.OpenBraceToken;
    }

    private static bool EndsLine(SyntaxToken token) =>
        token.TrailingTrivia.Any(t => t.IsKind(EnumProvider.SyntaxKind.EndOfLineTrivia));

    // A comment before the node on the same line does not change that the node starts the line.
    private static bool StartsLine(SyntaxNode node) => EndsLine(node.GetFirstToken().GetPreviousToken());

    // The whitespace at the start of the line the node sits on, also when a comment or another element precedes the node.
    private static string GetLineIndentation(SourceText text, SyntaxNode node)
    {
        string line = text.Lines.GetLineFromPosition(node.SpanStart).ToString();
        return line.Substring(0, line.Length - line.TrimStart().Length);
    }

    // One level is what the repeater is indented deeper than the area around it, in tabs or spaces. That only says
    // something when both start their own line.
    private static string GetIndentationUnit(SourceText text, PageGroupSyntax repeater, string repeaterIndentation)
    {
        if (repeater.Parent is { } parent && StartsLine(repeater) && StartsLine(parent))
        {
            string outer = GetLineIndentation(text, parent);
            if (repeaterIndentation.Length > outer.Length && repeaterIndentation.StartsWith(outer, StringComparison.Ordinal))
                return repeaterIndentation.Substring(outer.Length);
        }

        return repeaterIndentation.Contains('\t') ? "\t" : "    ";
    }

    private static SyntaxTriviaList ToTrivia(string indentation) =>
        indentation.Length == 0
            ? SyntaxFactory.TriviaList()
            : SyntaxFactory.TriviaList(SyntaxFactory.WhiteSpace(indentation, elastic: false));

    // Builds: field(<ControlName>; Rec.<FieldName>) { }
    // Every token has explicit trivia. Elastic trivia would make the host format the control, which indents with spaces in
    // steps of four whatever the file uses.
    private static PageFieldSyntax CreatePageField(string controlName, string fieldName, SyntaxTrivia endOfLineTrivia)
    {
        var empty = SyntaxFactory.TriviaList();
        var space = SyntaxFactory.TriviaList(SyntaxFactory.Space);
        var eol = SyntaxFactory.TriviaList(endOfLineTrivia);

        return SyntaxFactory.PageField(
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.FieldKeyword, empty),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.OpenParenToken, empty),
            CreateIdentifierName(controlName),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.SemicolonToken, space),
            SyntaxFactory.QualifiedName(
                CreateIdentifierName("Rec"),
                SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.DotToken, empty),
                CreateIdentifierName(fieldName)),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.CloseParenToken, space),
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.OpenBraceToken, space),
            SyntaxFactory.PropertyList(),
            default,
            SyntaxFactory.Token(empty, EnumProvider.SyntaxKind.CloseBraceToken, eol));
    }

    private static IdentifierNameSyntax CreateIdentifierName(string name) =>
        SyntaxFactory.IdentifierName(name).WithoutTrivia();
}
