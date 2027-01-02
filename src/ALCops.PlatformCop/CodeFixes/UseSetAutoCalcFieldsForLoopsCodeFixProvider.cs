using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Helpers;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeActions.Mef;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Editing;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(UseSetAutoCalcFieldsForLoopsCodeFixProvider))]
public sealed class UseSetAutoCalcFieldsForLoopsCodeFixProvider : CodeFixProvider
{
    private const string SetAutoCalcFieldsMethodName = "SetAutoCalcFields";

    private static readonly HashSet<string> SetAutoCalcFieldsMethods =
        new(SemanticFacts.NameEqualityComparer) { SetAutoCalcFieldsMethodName };

    /// <summary>The built-in methods that can fetch the first record of a loop.</summary>
    private static readonly HashSet<string> FetchMethods = new(SemanticFacts.NameEqualityComparer)
    {
        "Find", "FindSet", "FindFirst", "FindLast", "Get", "GetBySystemId"
    };

    /// <summary>The built-in methods that position the record they are called on without fetching it.</summary>
    private static readonly HashSet<string> PositionMethods =
        new(SemanticFacts.NameEqualityComparer) { "Copy", "SetPosition", "TransferFields" };

    private static readonly HashSet<string> NextMethods = new(SemanticFacts.NameEqualityComparer) { "Next" };

    private sealed class UseSetAutoCalcFieldsForLoopsCodeAction : CodeAction.DocumentChangeAction
    {
        public override CodeActionKind Kind => CodeActionKind.QuickFix;
        public override bool SupportsFixAll { get; }
        public override string? FixAllSingleInstanceTitle => string.Empty;
        public override string? FixAllTitle => Title;

        public UseSetAutoCalcFieldsForLoopsCodeAction(string title,
            Func<CancellationToken, Task<Document>> createChangedDocument,
            string equivalenceKey, bool generateFixAll)
            : base(title, createChangedDocument, equivalenceKey)
        {
            SupportsFixAll = generateFixAll;
        }
    }

    public sealed override ImmutableArray<string> FixableDiagnosticIds =>
        ImmutableArray.Create(DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops.Id);

    public sealed override FixAllProvider GetFixAllProvider() =>
        FixAllProvider.Create(FixAllAsync);

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        Document document = context.Document;
        TextSpan span = context.Span;
        CancellationToken cancellationToken = context.CancellationToken;

        SyntaxNode syntaxRoot = await document.GetSyntaxRootAsync(cancellationToken)
            .ConfigureAwait(false);

        SemanticModel semanticModel = await document.GetSemanticModelAsync(cancellationToken)
            .ConfigureAwait(false);
        if (semanticModel is null)
            return;

        if (TryResolveCalcFields(syntaxRoot.FindNode(span, getInnermostNodeForTie: true), semanticModel, cancellationToken) is null)
            return;

        context.RegisterCodeFix(
            CreateCodeAction(span, document, generateFixAll: true),
            context.Diagnostics[0]);
    }

    private static UseSetAutoCalcFieldsForLoopsCodeAction CreateCodeAction(
        TextSpan span, Document document, bool generateFixAll)
    {
        return new UseSetAutoCalcFieldsForLoopsCodeAction(
            PlatformCopAnalyzers.UseSetAutoCalcFieldsForLoopsCodeAction,
            ct => ApplyEditsAsync(document, ImmutableArray.Create(span), ct),
            nameof(UseSetAutoCalcFieldsForLoopsCodeFixProvider),
            generateFixAll);
    }

    private static async Task<Document?> FixAllAsync(FixAllContext fixAllContext, Document document,
        Optional<ImmutableArray<TextSpan>> fixAllSpans)
    {
        // The SDK passes empty spans for every Fix All scope. Non-empty spans would restrict the fix
        // to a region rather than name the diagnostics, so they only filter the document's diagnostics.
        var diagnostics = await fixAllContext.GetDocumentDiagnosticsAsync(document).ConfigureAwait(false);
        ImmutableArray<TextSpan> regions = fixAllSpans.HasValue ? fixAllSpans.Value : default;
        ImmutableArray<TextSpan> spans = diagnostics
            .Select(diagnostic => diagnostic.Location.SourceSpan)
            .Where(span => regions.IsDefaultOrEmpty || regions.Any(region => region.IntersectsWith(span)))
            .ToImmutableArray();

        return await ApplyEditsAsync(document, spans, fixAllContext.CancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Resolves every CalcFields call against the original tree, then applies all edits through one
    /// <see cref="SyntaxEditor"/>. Calls that share a destination are merged into one SetAutoCalcFields
    /// call, which independent per-diagnostic fixes cannot do; single fixes take the same path.
    /// </summary>
    private static async Task<Document> ApplyEditsAsync(
        Document document, ImmutableArray<TextSpan> spans, CancellationToken cancellationToken)
    {
        if (spans.IsDefaultOrEmpty)
            return document;

        SyntaxNode? root = await document.GetSyntaxRootAsync(cancellationToken).ConfigureAwait(false);
        SemanticModel? semanticModel = await document.GetSemanticModelAsync(cancellationToken).ConfigureAwait(false);
        if (root is null || semanticModel is null)
            return document;

        SyntaxTrivia lineBreak = root.GetLineBreak();
        var removals = new List<(ExpressionStatementSyntax Statement, List<SyntaxTrivia> Comments)>();
        var edits = new List<SetAutoCalcFieldsEdit>();
        foreach (TextSpan span in spans.OrderBy(span => span.Start))
        {
            CalcFieldsCall? call = TryResolveCalcFields(
                root.FindNode(span, getInnermostNodeForTie: true), semanticModel, cancellationToken);
            if (call is null)
                continue;

            // Two loops can share an existing call, so the destination is looked up before grouping.
            ExpressionStatementSyntax? existingCall = FindExistingCall(call, semanticModel, cancellationToken);
            StatementSyntax destination = existingCall ?? call.Target;
            SetAutoCalcFieldsEdit? edit = edits.FirstOrDefault(
                other => other.Destination == destination && other.Variable.Equals(call.Variable));
            if (edit is null)
            {
                edit = new SetAutoCalcFieldsEdit(call, existingCall);
                edits.Add(edit);
            }

            List<TextSpan> movedSpans = edit.Add(call.Arguments, lineBreak,
                (field, other) => IsSameField(field, other, semanticModel, cancellationToken));
            removals.Add((call.Statement, GetRemainingComments(call.Statement, movedSpans)));
        }

        if (removals.Count == 0)
            return document;

        var editor = new SyntaxEditor(root);
        var removedStatement = new SyntaxAnnotation();

        foreach (var editsAtDestination in edits.GroupBy(edit => edit.Destination).OrderBy(group => group.Key.SpanStart))
        {
            List<StatementSyntax> insertions = new();
            foreach (SetAutoCalcFieldsEdit edit in editsAtDestination)
            {
                if (edit.ExistingArguments is null)
                    insertions.Add(BuildSetAutoCalcFieldsStatement(edit));
                else if (edit.Arguments != edit.ExistingArguments)
                    editor.ReplaceNode(edit.Destination, current => WithArguments((ExpressionStatementSyntax)current, edit));
            }

            if (insertions.Count > 0)
                editor.InsertStatementsBefore(editsAtDestination.Key, insertions, lineBreak);
        }

        SourceText text = await document.GetTextAsync(cancellationToken).ConfigureAwait(false);
        foreach (var (statement, comments) in removals)
        {
            int lineStart = text.Lines.GetLineFromPosition(statement.SpanStart).Start;
            bool startsLine = statement.FullSpan.Start <= lineStart;
            SyntaxTriviaList indentation = SyntaxFactory.ParseLeadingTrivia(GetWhiteSpaceAt(text, lineStart));
            editor.ReplaceNode(statement, current => current
                .WithLeadingTrivia(AppendCommentLines(current.GetLeadingTrivia(), comments, lineBreak, startsLine, indentation))
                .WithAdditionalAnnotations(removedStatement));
        }

        return document.WithSyntaxRoot(editor.GetChangedRoot().RemoveStatements(removedStatement));
    }

    /// <summary>
    /// The CalcFields call at <paramref name="node"/> with its insertion target, or null when no fix applies.
    /// </summary>
    private static CalcFieldsCall? TryResolveCalcFields(
        SyntaxNode node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (node is not InvocationExpressionSyntax invocation
            || invocation.ArgumentList is not { Arguments.Count: > 0 } argumentList)
        {
            return null;
        }

        // The single statement of a loop body (while X do Rec.CalcFields(F);) is a required child, and a call
        // whose result is used is no statement.
        if (invocation.Parent is not ExpressionStatementSyntax statement || !statement.CanBeRemoved())
        {
            return null;
        }

        ISymbol? variable = GetCall(invocation, semanticModel, cancellationToken) is { } call
            ? GetCalledRecord(call, semanticModel, cancellationToken)
            : null;
        if (variable is null || MayBeTemporaryAtRuntime(variable, statement))
            return null;

        StatementSyntax? target = FindInsertionTarget(invocation, variable, semanticModel, cancellationToken);
        if (target is null || target.BlocksStatementInsertion())
            return null;

        if (CrossesConditionalCode(target, statement.SpanStart))
            return null;

        // A bare call in a with block only means this record inside that block.
        CodeExpressionSyntax? receiver = (invocation.Expression as MemberAccessExpressionSyntax)?.Expression;
        if (receiver is null && GetEnclosingWith(statement) != GetEnclosingWith(target))
            return null;

        return new CalcFieldsCall(statement, receiver, argumentList, variable, target);
    }

    /// <summary>
    /// Whether the record is a current record (identified by its table) that can be temporary without its type
    /// saying so: in a table or table extension the caller decides, and the <c>Rec</c> of a page extension, a
    /// request page, and a report or xmlport body is typed as a regular record even when its source table is
    /// temporary. SetAutoCalcFields does nothing on a temporary record, so the fix would leave the fields
    /// uncalculated. Only the <c>Rec</c> of a page itself carries the flag, which the analyzer checks.
    /// </summary>
    private static bool MayBeTemporaryAtRuntime(ISymbol variable, StatementSyntax statement) =>
        variable is ITableTypeSymbol && statement.FirstAncestorOrSelf<PageSyntax>() is null;

    private static bool HasDirectiveBetween(StatementSyntax first, int end) =>
        first.SyntaxTree.GetRoot().DescendantTrivia(TextSpan.FromBounds(first.SpanStart, end))
            .Any(trivia => trivia.IsDirective);

    /// <summary>
    /// Whether a call moved from <paramref name="end"/> to the front of <paramref name="first"/> leaves or enters
    /// an <c>#if</c> branch, which would change when it is compiled, or passes an inactive branch. The code in
    /// such a branch is plain text here, but it can reset or reposition the record when it is compiled. A
    /// complete <c>#if..#endif</c> without one, a <c>#pragma</c> or a <c>#region</c> in between does not matter.
    /// </summary>
    private static bool CrossesConditionalCode(StatementSyntax first, int end)
    {
        int depth = 0;
        foreach (SyntaxTrivia trivia in first.SyntaxTree.GetRoot().DescendantTrivia(TextSpan.FromBounds(first.SpanStart, end)))
        {
            if (trivia.Kind == EnumProvider.SyntaxKind.DisabledTextTrivia)
                return true;

            switch (trivia.IsDirective ? trivia.GetStructure() : null)
            {
                case IfDirectiveTriviaSyntax:
                    depth++;
                    break;
                case EndIfDirectiveTriviaSyntax when --depth < 0:
                case ElifDirectiveTriviaSyntax or ElseDirectiveTriviaSyntax when depth == 0:
                    return true;
            }
        }

        return depth != 0;
    }

    private static WithStatementSyntax? GetEnclosingWith(StatementSyntax statement) =>
        statement.Parent?.FirstAncestorOrSelf<WithStatementSyntax>();

    /// <summary>
    /// The call at <paramref name="node"/> in any receiver form (<c>Rec.Next()</c>, <c>this.Next()</c>, <c>Next()</c>),
    /// with or without parentheses, or a setter call (<c>Load := Value</c>). Null for the callee inside a call, so that
    /// each call is found once. The callee of a setter call also binds as a call, but one without the argument.
    /// </summary>
    private static IInvocationExpression? GetCall(
        SyntaxNode node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        bool isCall = node switch
        {
            InvocationExpressionSyntax or AssignmentStatementSyntax => true,
            MemberAccessExpressionSyntax or IdentifierNameSyntax =>
                (node.Parent as InvocationExpressionSyntax)?.Expression != node
                && (node.Parent as AssignmentStatementSyntax)?.Target != node
                && (node.Parent as MemberAccessExpressionSyntax)?.Name != node,
            _ => false
        };

        return isCall ? semanticModel.GetOperation(node, cancellationToken) as IInvocationExpression : null;
    }

    /// <summary>
    /// The record the call runs on. Inside a table the binder leaves the receiver of a bare call empty,
    /// so the containing method supplies the table.
    /// </summary>
    private static ISymbol? GetCalledRecord(
        IInvocationExpression call, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        ISymbol? containingMethod = call.Instance is null
            && call.Syntax.FirstAncestorOrSelf<MethodOrTriggerDeclarationSyntax>() is { } declaration
                ? semanticModel.GetDeclaredSymbol(declaration, cancellationToken)
                : null;

        return call.GetReceiverRecordSymbol(containingMethod);
    }

    private static bool IsCalledOn(IInvocationExpression call, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        GetCalledRecord(call, semanticModel, cancellationToken) is { } record && variable.Equals(record);

    private static bool IsBuiltIn(IInvocationExpression call) =>
        call.TargetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod;

    /// <summary>
    /// Finds the SetAutoCalcFields call on the same variable that always runs before the insertion target:
    /// the nearest one among the preceding siblings of the target and of each statement around it. A call
    /// inside a branch is not a sibling, so it is not found. Null when a statement in between or a loop around
    /// the target may reset the list, or when a directive might make the call conditional; a new call is
    /// then inserted, which is always correct because repeated calls add to the list.
    /// </summary>
    private static ExpressionStatementSyntax? FindExistingCall(
        CalcFieldsCall call, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        for (StatementSyntax? current = call.Target; current is not null;
            current = current.Parent?.FirstAncestorOrSelf<StatementSyntax>())
        {
            // A reset after the target in an enclosing loop runs before the target's next iteration.
            if (IsLoop(current)
                && MayResetAutoCalcFields(current, call.Variable, semanticModel, cancellationToken))
            {
                return null;
            }

            SyntaxList<StatementSyntax> siblings = GetSiblings(current);
            for (int i = siblings.IndexOf(current) - 1; i >= 0; i--)
            {
                if (MayResetAutoCalcFields(siblings[i], call.Variable, semanticModel, cancellationToken))
                    return null;

                if (siblings[i] is ExpressionStatementSyntax { Expression: InvocationExpressionSyntax invocation } statement
                    && IsMethodOnVariable(invocation, SetAutoCalcFieldsMethods, call.Variable, semanticModel, cancellationToken))
                {
                    return statement.ContainsDirectives || HasDirectiveBetween(statement, call.Target.SpanStart)
                        ? null
                        : statement;
                }
            }
        }

        return null;
    }

    private static bool MayResetAutoCalcFields(StatementSyntax statement, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        statement.DescendantNodesAndSelf().Any(
            node => ResetsAutoCalcFields(node, variable, semanticModel, cancellationToken));

    /// <summary>
    /// Whether <paramref name="node"/> may reset the variable's list of automatically calculated fields:
    /// <c>Clear(Rec)</c>, <c>Rec := Other</c>, or SetAutoCalcFields without arguments (with or without
    /// parentheses). Reset and the filter methods are deliberately not included.
    /// </summary>
    private static bool ResetsAutoCalcFields(
        SyntaxNode node, ISymbol variable, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (node is AssignmentStatementSyntax assignment)
            return IsVariable(semanticModel.GetOperation(assignment.Target, cancellationToken), variable);

        if (GetCall(node, semanticModel, cancellationToken) is not { } call || !IsBuiltIn(call))
            return false;

        if (SemanticFacts.IsSameName(call.TargetMethod.Name, "Clear"))
            return call.Arguments.Length == 1 && IsVariable(call.Arguments[0].Value, variable);

        return call.Arguments.Length == 0
            && IsMethodOnVariable(node, SetAutoCalcFieldsMethods, variable, semanticModel, cancellationToken);
    }

    private static bool IsVariable(IOperation? operation, ISymbol variable) =>
        operation?.GetRecordSymbol() is { } symbol && variable.Equals(symbol);

    private static bool IsSameField(CodeExpressionSyntax left, CodeExpressionSyntax right,
        SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        ISymbol? leftSymbol = semanticModel.GetSymbolInfo(left, cancellationToken).Symbol;
        ISymbol? rightSymbol = semanticModel.GetSymbolInfo(right, cancellationToken).Symbol;
        if (leftSymbol is not null && rightSymbol is not null)
            return leftSymbol.Equals(rightSymbol);

        return left is IdentifierNameSyntax { Identifier.ValueText: { } leftName }
            && right is IdentifierNameSyntax { Identifier.ValueText: { } rightName }
            && SemanticFacts.IsSameName(leftName.UnquoteIdentifier(), rightName.UnquoteIdentifier());
    }

    private static ExpressionStatementSyntax BuildSetAutoCalcFieldsStatement(SetAutoCalcFieldsEdit edit) =>
        // Reuse the receiver expression, so qualified receivers like 'this.Job' keep their spelling and a
        // bare call stays bare.
        // The elastic marker makes the CodeAction formatter indent the inserted statement; source
        // nodes lack the elastic trivia that factory tokens carry.
        WithArguments(
            SyntaxFactoryHelper.MemberInvocationStatement(
                edit.Receiver?.WithoutTrivia().WithLeadingTrivia(SyntaxFactory.ElasticMarker),
                SetAutoCalcFieldsMethodName,
                Enumerable.Empty<CodeExpressionSyntax>()),
            edit);

    private static ExpressionStatementSyntax WithArguments(ExpressionStatementSyntax statement, SetAutoCalcFieldsEdit edit) =>
        edit.Arguments is null
            ? statement
            : statement.WithExpression(((InvocationExpressionSyntax)statement.Expression).WithArgumentList(edit.Arguments));

    /// <summary>
    /// The argument at <paramref name="index"/> with only its comments, including one behind its comma.
    /// </summary>
    private static CodeExpressionSyntax GetArgumentWithComments(ArgumentListSyntax list, int index)
    {
        CodeExpressionSyntax argument = list.Arguments[index];
        SyntaxTriviaList leading = argument.GetLeadingTrivia();
        SyntaxTriviaList trailing = argument.GetTrailingTrivia();
        if (index < list.Arguments.SeparatorCount)
        {
            SyntaxToken comma = list.Arguments.GetSeparator(index);
            trailing = trailing.AddRange(comma.LeadingTrivia).AddRange(comma.TrailingTrivia);
        }

        return argument
            .WithLeadingTrivia(ContainsComment(leading) ? leading : default)
            .WithTrailingTrivia(ContainsComment(trailing) ? trailing : default);
    }

    /// <summary>
    /// Appends an argument in the layout of the list. The comma goes before the trailing trivia of the
    /// last argument, because behind a line comment it would be part of the comment.
    /// </summary>
    private static ArgumentListSyntax AppendArgument(ArgumentListSyntax list, CodeExpressionSyntax argument, SyntaxTrivia lineBreak)
    {
        CodeExpressionSyntax last = list.Arguments.Last();
        SyntaxTriviaList afterComma = last.GetTrailingTrivia();
        if (EndsWithLineComment(afterComma))
            afterComma = afterComma.Add(lineBreak);

        if (ContainsLineBreak(afterComma))
        {
            if (argument.GetLeadingTrivia().Count == 0)
                argument = argument.WithLeadingTrivia(last.GetLeadingTrivia().Where(IsWhiteSpace).TakeLast(1));
            if (ContainsLineBreak(last.GetTrailingTrivia()) && argument.GetTrailingTrivia().Count == 0)
                argument = argument.WithTrailingTrivia(lineBreak);
        }

        list = list.WithArguments(list.Arguments.Replace(last, last.WithoutTrailingTrivia()).Add(argument));
        if (afterComma.Count > 0)
        {
            SyntaxToken comma = list.Arguments.GetSeparator(list.Arguments.SeparatorCount - 1);
            list = list.ReplaceToken(comma, comma.WithTrailingTrivia(afterComma));
        }

        SyntaxToken closeParenthesis = list.CloseParenthesisToken;
        return EndsWithLineComment(argument.GetTrailingTrivia()) && !ContainsLineBreak(closeParenthesis.LeadingTrivia)
            ? list.WithCloseParenthesisToken(closeParenthesis.WithLeadingTrivia(closeParenthesis.LeadingTrivia.Insert(0, lineBreak)))
            : list;
    }

    private static bool IsWhiteSpace(SyntaxTrivia trivia) =>
        trivia.Kind == EnumProvider.SyntaxKind.WhiteSpaceTrivia;

    private static bool ContainsComment(SyntaxTriviaList triviaList) =>
        triviaList.Any(IsComment);

    private static bool EndsWithLineComment(SyntaxTriviaList triviaList) =>
        triviaList.Count > 0 && triviaList[triviaList.Count - 1].Kind == EnumProvider.SyntaxKind.LineCommentTrivia;

    /// <summary>
    /// The comments inside the statement that did not move to the SetAutoCalcFields call with an argument.
    /// </summary>
    private static List<SyntaxTrivia> GetRemainingComments(ExpressionStatementSyntax statement, List<TextSpan> movedSpans) =>
        statement.DescendantTrivia()
            .Where(trivia => IsComment(trivia)
                && statement.Span.Contains(trivia.Span)
                && !movedSpans.Any(span => span.Contains(trivia.Span)))
            .ToList();

    /// <summary>
    /// Puts each comment on its own line above the statement, so that it stays when the statement is removed.
    /// Behind another statement they start a new line, because on that line a comment belongs to the other
    /// statement, which can be removed too.
    /// </summary>
    private static List<SyntaxTrivia> AppendCommentLines(
        SyntaxTriviaList leading, List<SyntaxTrivia> comments, SyntaxTrivia lineBreak, bool startsLine, SyntaxTriviaList indentation)
    {
        List<SyntaxTrivia> result = leading.ToList();
        if (comments.Count == 0)
            return result;

        foreach (SyntaxTrivia comment in comments)
        {
            TrimEnd(result);
            if (result.Count > 0 ? !EndsLine(result[result.Count - 1]) : !startsLine)
                result.Add(lineBreak);
            result.AddRange(indentation);
            result.Add(comment);
        }

        if (!EndsLine(result[result.Count - 1]))
            result.Add(lineBreak);
        result.AddRange(indentation);
        return result;
    }

    // The line break behind a directive or a documentation comment is part of it.
    private static bool EndsLine(SyntaxTrivia trivia) =>
        trivia.IsDirective || trivia.ToFullString().TrimEnd(' ', '\t').EndsWith('\n');

    private static string GetWhiteSpaceAt(SourceText text, int position)
    {
        int end = position;
        while (end < text.Length && text[end] is ' ' or '\t')
            end++;

        return text.ToString(TextSpan.FromBounds(position, end));
    }

    private static void TrimEnd(List<SyntaxTrivia> triviaList)
    {
        while (triviaList.Count > 0 && IsWhiteSpace(triviaList[triviaList.Count - 1]))
            triviaList.RemoveAt(triviaList.Count - 1);
    }

    private static bool IsLineBreak(SyntaxTrivia trivia) =>
        trivia.Kind == EnumProvider.SyntaxKind.EndOfLineTrivia;

    private static bool IsComment(SyntaxTrivia trivia) =>
        !IsWhiteSpace(trivia) && !IsLineBreak(trivia);

    private static bool ContainsLineBreak(SyntaxTriviaList triviaList) =>
        triviaList.Any(IsLineBreak);

    /// <summary>
    /// Finds the statement that fetches the first record of the loop, because SetAutoCalcFields must run
    /// before it to take effect. Walks outward from the loop: back over the preceding siblings, then the
    /// statement around them, up to the method body. Null when no built-in method fetches the record on every path,
    /// as in a report's OnAfterGetRecord (SetAutoCalcFields belongs in OnPreDataItem), or when the list may be reset
    /// or the record positioned by other means between the fetch and the loop. Without a certain fetch, the caller
    /// may have positioned the record before any call inserted here. A local has no such caller: when nothing else
    /// positions it, a fetch that may not run (in a branch, or in a procedure that can fetch it) is enough, and the
    /// earliest one is used.
    /// </summary>
    private static StatementSyntax? FindInsertionTarget(InvocationExpressionSyntax calcFieldsInvocation,
        ISymbol variable, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        StatementSyntax? possibleTarget = null;
        bool isLocal = variable.Kind == EnumProvider.SymbolKind.LocalVariable && !variable.IsSynthesized;
        StatementSyntax? current = calcFieldsInvocation.Ancestors().OfType<StatementSyntax>()
            .FirstOrDefault(statement => IteratesRecord(statement, variable, semanticModel, cancellationToken));

        // The condition of a while loop is the fetch itself, so a reset in its body precedes the next fetch.
        if (current is WhileStatementSyntax)
        {
            return MayResetAutoCalcFields(current, variable, semanticModel, cancellationToken)
                ? null
                : InsertableOrNull(current);
        }

        while (current is not null)
        {
            SyntaxList<StatementSyntax> siblings = GetSiblings(current);
            for (int i = siblings.IndexOf(current) - 1; i >= 0; i--)
            {
                List<SyntaxNode> fetches = siblings[i].DescendantNodesAndSelf()
                    .Where(node => MayFetch(node, variable, semanticModel, cancellationToken)).ToList();

                if (MayPosition(siblings[i], variable, semanticModel, cancellationToken))
                    return null;

                if (MayResetAutoCalcFields(siblings[i], variable, semanticModel, cancellationToken))
                    return fetches.Count > 0 ? null : possibleTarget;

                if (fetches.Any(node => IsCertainFetch(node, siblings[i], semanticModel, cancellationToken)))
                    return siblings[i];

                if (isLocal && fetches.Count > 0)
                    possibleTarget = siblings[i];
            }

            StatementSyntax? enclosing = current.Parent?.FirstAncestorOrSelf<StatementSyntax>();

            // What comes later in an enclosing loop runs before the next iteration.
            if (enclosing is not null && IsLoop(enclosing))
            {
                if (MayPosition(enclosing, variable, semanticModel, cancellationToken))
                    return null;

                if (MayResetAutoCalcFields(enclosing, variable, semanticModel, cancellationToken))
                    return possibleTarget;
            }

            if (enclosing is IfStatementSyntax or WhileStatementSyntax)
            {
                CodeExpressionSyntax condition = enclosing is IfStatementSyntax ifStatement
                    ? ifStatement.Condition
                    : ((WhileStatementSyntax)enclosing).Condition;
                List<SyntaxNode> fetches = condition.DescendantNodesAndSelf()
                    .Where(node => MayFetch(node, variable, semanticModel, cancellationToken)).ToList();

                if (fetches.Any(node => IsCertainFetch(node, enclosing, semanticModel, cancellationToken)))
                    return InsertableOrNull(enclosing);

                if (isLocal && fetches.Count > 0)
                    possibleTarget = InsertableOrNull(enclosing);
            }

            current = enclosing;
        }

        return possibleTarget;
    }

    /// <summary>
    /// Whether the statement may put the record on a row without a fetch: an assignment to it, one of the
    /// <see cref="PositionMethods"/> on it, <c>RecordRef.SetTable(Rec)</c>, or <c>GetRecord(Rec)</c> on a page.
    /// A SetAutoCalcFields call in front of a later procedure call is then too late for that row.
    /// </summary>
    private static bool MayPosition(StatementSyntax statement, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        statement.DescendantNodesAndSelf().Any(node =>
        {
            if (node is AssignmentStatementSyntax assignment
                && IsVariable(semanticModel.GetOperation(assignment.Target, cancellationToken), variable))
            {
                return true;
            }

            if (GetCall(node, semanticModel, cancellationToken) is not { } call || !IsBuiltIn(call))
                return false;

            if (PositionMethods.Contains(call.TargetMethod.Name))
                return IsCalledOn(call, variable, semanticModel, cancellationToken);

            // The only built-in GetRecord that takes a record is the one of a page (variable, CurrPage or subpage).
            bool fillsArgument = SemanticFacts.IsSameName(call.TargetMethod.Name, "GetRecord")
                || (SemanticFacts.IsSameName(call.TargetMethod.Name, "SetTable")
                    && call.Instance?.Type?.NavTypeKind == EnumProvider.NavTypeKind.RecordRef);

            return fillsArgument
                && call.Arguments.Length > 0
                && IsVariable(call.Arguments[0].Value, variable);
        });

    /// <summary>
    /// Returns the statement when a call can be inserted before it, directly or by wrapping it in begin..end.
    /// </summary>
    private static StatementSyntax? InsertableOrNull(StatementSyntax statement) =>
        statement.IsInStatementList() || statement.IsEmbeddedStatement() ? statement : null;

    private static bool IsLoop(StatementSyntax statement) =>
        statement is RepeatStatementSyntax or WhileStatementSyntax or ForStatementSyntax or ForEachStatementSyntax;

    /// <summary>
    /// Whether the statement is a loop over the variable's records: <c>repeat..until</c> with a Next call in
    /// its condition, or <c>while</c> with a fetch in its condition. A loop over another record can lie
    /// between this loop and the CalcFields call.
    /// </summary>
    private static bool IteratesRecord(StatementSyntax statement, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) => statement switch
        {
            RepeatStatementSyntax repeatStatement => repeatStatement.Condition.DescendantNodesAndSelf().Any(node =>
                IsMethodOnVariable(node, NextMethods, variable, semanticModel, cancellationToken)),
            WhileStatementSyntax whileStatement => whileStatement.Condition.DescendantNodesAndSelf().Any(node =>
                IsMethodOnVariable(node, FetchMethods, variable, semanticModel, cancellationToken)),
            _ => false
        };

    /// <summary>
    /// Whether the node fetches the record, or calls a procedure that can: one of its table, or one that
    /// receives the record as <c>var</c>.
    /// </summary>
    private static bool MayFetch(
        SyntaxNode node, ISymbol variable, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (IsMethodOnVariable(node, FetchMethods, variable, semanticModel, cancellationToken))
            return true;

        if (GetCall(node, semanticModel, cancellationToken) is not { } call || IsBuiltIn(call))
            return false;

        return IsCalledOn(call, variable, semanticModel, cancellationToken)
            || call.TargetMethod.Parameters.Where((parameter, index) => parameter.IsVar
                && index < call.Arguments.Length
                && IsVariable(call.Arguments[index].Value, variable)).Any();
    }

    // A built-in method that is not in a nested statement or a conditional expression always runs with the statement.
    private static bool IsCertainFetch(SyntaxNode fetch, StatementSyntax statement,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        fetch.FirstAncestorOrSelf<StatementSyntax>() == statement
            && !fetch.Ancestors().TakeWhile(node => node != statement)
                .Any(node => node.Kind == EnumProvider.SyntaxKind.ConditionalExpression)
            && GetCall(fetch, semanticModel, cancellationToken) is { } call
            && IsBuiltIn(call);

    private static bool IsMethodOnVariable(SyntaxNode node, HashSet<string> methodNames, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        GetCall(node, semanticModel, cancellationToken) is { } call
            && IsBuiltIn(call)
            && methodNames.Contains(call.TargetMethod.Name)
            && IsCalledOn(call, variable, semanticModel, cancellationToken);

    private static SyntaxList<StatementSyntax> GetSiblings(StatementSyntax statement) => statement.Parent switch
    {
        BlockSyntax block => block.Statements,
        RepeatStatementSyntax repeatStatement => repeatStatement.Statements,
        CaseElseSyntax caseElse => caseElse.ElseStatements,
        _ => default
    };

    private sealed class CalcFieldsCall
    {
        public ExpressionStatementSyntax Statement { get; }
        /// <summary>The receiver as written, or null for a bare call.</summary>
        public CodeExpressionSyntax? Receiver { get; }
        public ArgumentListSyntax Arguments { get; }
        public ISymbol Variable { get; }
        public StatementSyntax Target { get; }

        public CalcFieldsCall(ExpressionStatementSyntax statement, CodeExpressionSyntax? receiver,
            ArgumentListSyntax arguments, ISymbol variable, StatementSyntax target)
        {
            Statement = statement;
            Receiver = receiver;
            Arguments = arguments;
            Variable = variable;
            Target = target;
        }
    }

    /// <summary>
    /// One SetAutoCalcFields call: inserted before <see cref="Destination"/>, or the existing call at it
    /// that gets the extra fields when <see cref="ExistingArguments"/> is not null.
    /// </summary>
    private sealed class SetAutoCalcFieldsEdit
    {
        // Nodes of the original tree, which the semantic model can resolve.
        private readonly List<CodeExpressionSyntax> _fields = new();

        public StatementSyntax Destination { get; }
        public ISymbol Variable { get; }
        /// <summary>The receiver as written, or null for a bare call.</summary>
        public CodeExpressionSyntax? Receiver { get; }
        public ArgumentListSyntax? ExistingArguments { get; }
        public ArgumentListSyntax? Arguments { get; private set; }

        public SetAutoCalcFieldsEdit(CalcFieldsCall call, ExpressionStatementSyntax? existingCall)
        {
            Destination = existingCall ?? call.Target;
            Variable = call.Variable;
            Receiver = call.Receiver;
            ExistingArguments = (existingCall?.Expression as InvocationExpressionSyntax)?.ArgumentList;
            Arguments = ExistingArguments;
            if (ExistingArguments is not null)
                _fields.AddRange(ExistingArguments.Arguments);
        }

        /// <summary>
        /// Adds the fields that the call does not have yet. Returns the spans of <paramref name="arguments"/>
        /// that moved, comments included.
        /// </summary>
        public List<TextSpan> Add(ArgumentListSyntax arguments, SyntaxTrivia lineBreak,
            Func<CodeExpressionSyntax, CodeExpressionSyntax, bool> isSameField)
        {
            var movedSpans = new List<TextSpan>();

            // The first call supplies the whole list, with its layout and comments.
            if (Arguments is null)
            {
                Arguments = arguments.WithoutTrivia();
                _fields.AddRange(arguments.Arguments);
                movedSpans.Add(arguments.Span);
                return movedSpans;
            }

            for (int i = 0; i < arguments.Arguments.Count; i++)
            {
                CodeExpressionSyntax field = arguments.Arguments[i];
                if (_fields.Any(other => isSameField(field, other)))
                    continue;

                _fields.Add(field);
                Arguments = AppendArgument(Arguments, GetArgumentWithComments(arguments, i), lineBreak);
                movedSpans.Add(TextSpan.FromBounds(field.FullSpan.Start, i < arguments.Arguments.SeparatorCount
                    ? arguments.Arguments.GetSeparator(i).FullSpan.End
                    : field.FullSpan.End));
            }

            return movedSpans;
        }
    }
}
