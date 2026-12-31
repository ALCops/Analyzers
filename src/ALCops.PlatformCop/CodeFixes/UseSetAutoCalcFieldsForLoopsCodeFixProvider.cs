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
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.PlatformCop.CodeFixes;

[CodeFixProvider(nameof(UseSetAutoCalcFieldsForLoopsCodeFixProvider))]
public sealed class UseSetAutoCalcFieldsForLoopsCodeFixProvider : CodeFixProvider
{
    private const string SetAutoCalcFieldsMethodName = "SetAutoCalcFields";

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

        var removals = new List<ExpressionStatementSyntax>();
        var edits = new List<SetAutoCalcFieldsEdit>();
        foreach (TextSpan span in spans.OrderBy(span => span.Start))
        {
            CalcFieldsCall? call = TryResolveCalcFields(
                root.FindNode(span, getInnermostNodeForTie: true), semanticModel, cancellationToken);
            if (call is null)
                continue;

            removals.Add(call.Statement);

            // Two loops can share an existing call, so the destination is looked up before grouping.
            ExpressionStatementSyntax? existingCall = FindExistingCall(call, semanticModel, cancellationToken);
            StatementSyntax destination = existingCall ?? call.Target;
            SetAutoCalcFieldsEdit? edit = edits.FirstOrDefault(
                other => other.Destination == destination && other.Variable.Equals(call.Variable));
            if (edit is null)
            {
                edit = new SetAutoCalcFieldsEdit(destination, call.Variable, call.Receiver, existingCall);
                edits.Add(edit);
            }

            foreach (CodeExpressionSyntax field in call.Fields)
            {
                if (!edit.Fields.Any(other => IsSameField(other, field, semanticModel, cancellationToken)))
                    edit.Fields.Add(field);
            }
        }

        if (removals.Count == 0)
            return document;

        var editor = new SyntaxEditor(root);
        SyntaxTrivia lineBreak = root.GetLineBreak();

        foreach (var editsAtDestination in edits.GroupBy(edit => edit.Destination).OrderBy(group => group.Key.SpanStart))
        {
            List<StatementSyntax> insertions = new();
            foreach (SetAutoCalcFieldsEdit edit in editsAtDestination)
            {
                if (edit.ExistingFieldCount == 0)
                    insertions.Add(BuildSetAutoCalcFieldsStatement(edit));
                else if (edit.Fields.Count > edit.ExistingFieldCount)
                    editor.ReplaceNode(edit.Destination, current => AppendFields((ExpressionStatementSyntax)current, edit));
            }

            if (insertions.Count > 0)
                editor.InsertStatementsBefore(editsAtDestination.Key, insertions, lineBreak);
        }

        // After the insertions: the statement before a loop can itself be a CalcFields call to remove.
        foreach (ExpressionStatementSyntax statement in removals)
            RemoveStatement(editor, statement);

        return document.WithSyntaxRoot(editor.GetChangedRoot());
    }

    /// <summary>
    /// The CalcFields call at <paramref name="node"/> with its insertion target, or null when no fix applies.
    /// </summary>
    private static CalcFieldsCall? TryResolveCalcFields(
        SyntaxNode node, SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        if (node is not InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess } invocation
            || invocation.ArgumentList is not { Arguments.Count: > 0 } argumentList)
        {
            return null;
        }

        // Only a member of a statement list can be removed: the single statement of a loop body
        // (while X do Rec.CalcFields(F);) is a required child, and a call whose result is used is no statement.
        // Removing the statement would drop a directive attached to it.
        if (invocation.Parent is not ExpressionStatementSyntax statement
            || !statement.IsInStatementList()
            || statement.ContainsDirectives)
        {
            return null;
        }

        StatementSyntax? target = FindInsertionTarget(invocation);
        if (target is null || target.BlocksStatementInsertion())
            return null;

        ISymbol? variable = GetVariableSymbol(memberAccess.Expression, semanticModel, cancellationToken);
        if (variable is null)
            return null;

        return new CalcFieldsCall(statement, memberAccess.Expression, argumentList.Arguments, variable, target);
    }

    private static ISymbol? GetVariableSymbol(
        CodeExpressionSyntax expression, SemanticModel semanticModel, CancellationToken cancellationToken) =>
        semanticModel.GetSymbolInfo(expression, cancellationToken).Symbol
            ?? semanticModel.GetOperation(expression, cancellationToken)?.GetSymbolSafe();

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
            if (current != call.Target
                && current is RepeatStatementSyntax or WhileStatementSyntax or ForStatementSyntax or ForEachStatementSyntax
                && MayResetAutoCalcFields(current, call.Variable, semanticModel, cancellationToken))
            {
                return null;
            }

            SyntaxList<StatementSyntax> siblings = current.Parent switch
            {
                BlockSyntax block => block.Statements,
                RepeatStatementSyntax repeatStatement => repeatStatement.Statements,
                CaseElseSyntax caseElse => caseElse.ElseStatements,
                _ => default
            };

            for (int i = siblings.IndexOf(current) - 1; i >= 0; i--)
            {
                // The #endif of a block that holds the call leads the statement after that block.
                if (siblings[i + 1].GetFirstToken().ContainsDirectives)
                    return null;

                if (MayResetAutoCalcFields(siblings[i], call.Variable, semanticModel, cancellationToken))
                    return null;

                if (siblings[i] is ExpressionStatementSyntax { Expression: InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax memberAccess } } statement
                    && IsSetAutoCalcFields(memberAccess, call.Variable, semanticModel, cancellationToken))
                {
                    return statement.ContainsDirectives ? null : statement;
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
        switch (node)
        {
            case InvocationExpressionSyntax { ArgumentList.Arguments: { Count: 1 } arguments } invocation:
                return semanticModel.GetSymbolInfo(invocation, cancellationToken).Symbol is IMethodSymbol method
                    && method.MethodKind == EnumProvider.MethodKind.BuiltInMethod
                    && SemanticFacts.IsSameName(method.Name, "Clear")
                    && IsVariable(arguments[0], variable, semanticModel, cancellationToken);

            case MemberAccessExpressionSyntax memberAccess:
                return memberAccess.Parent is not InvocationExpressionSyntax { ArgumentList.Arguments.Count: > 0 }
                    && IsSetAutoCalcFields(memberAccess, variable, semanticModel, cancellationToken);

            case AssignmentStatementSyntax assignment:
                return IsVariable(assignment.Target, variable, semanticModel, cancellationToken);

            default:
                return false;
        }
    }

    private static bool IsSetAutoCalcFields(MemberAccessExpressionSyntax memberAccess, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        memberAccess.Name.Identifier.ValueText is { } methodName
            && SemanticFacts.IsSameName(methodName, SetAutoCalcFieldsMethodName)
            && IsVariable(memberAccess.Expression, variable, semanticModel, cancellationToken);

    private static bool IsVariable(CodeExpressionSyntax expression, ISymbol variable,
        SemanticModel semanticModel, CancellationToken cancellationToken) =>
        GetVariableSymbol(expression, semanticModel, cancellationToken) is { } symbol && variable.Equals(symbol);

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
        // Reuse the receiver expression, so qualified receivers like 'this.Job' keep their spelling.
        // The elastic marker makes the CodeAction formatter indent the inserted statement; source
        // nodes lack the elastic trivia that factory tokens carry.
        SyntaxFactoryHelper.MemberInvocationStatement(
            edit.Receiver.WithoutTrivia().WithLeadingTrivia(SyntaxFactory.ElasticMarker),
            SetAutoCalcFieldsMethodName,
            edit.Fields.Select(field => field.WithoutTrivia()));

    private static ExpressionStatementSyntax AppendFields(ExpressionStatementSyntax statement, SetAutoCalcFieldsEdit edit)
    {
        var invocation = (InvocationExpressionSyntax)statement.Expression;
        return statement.WithExpression(invocation.AddArgumentListArguments(
            edit.Fields.Skip(edit.ExistingFieldCount).Select(field => field.WithoutTrivia()).ToArray()));
    }

    /// <summary>
    /// Removes the statement but keeps the blank lines and comments around it. The SDK's node remover
    /// prepends the kept trivia to the next token, whose own indentation follows it, so the statement's
    /// trivia is first reduced to what has to stay.
    /// </summary>
    private static void RemoveStatement(SyntaxEditor editor, ExpressionStatementSyntax statement)
    {
        editor.ReplaceNode(statement, current => current
            .WithLeadingTrivia(GetTriviaToKeep(current))
            .WithoutTrailingTrivia());
        editor.RemoveNode(statement, SyntaxRemoveOptions.KeepLeadingTrivia);
    }

    private static SyntaxTriviaList GetTriviaToKeep(SyntaxNode statement)
    {
        SyntaxTriviaList leading = statement.GetLeadingTrivia();
        SyntaxTriviaList trailing = statement.GetTrailingTrivia();
        while (trailing.Count > 0 && trailing[0].Kind == EnumProvider.SyntaxKind.WhiteSpaceTrivia)
            trailing = trailing.RemoveAt(0);

        // A trailing comment takes the statement's place on the line, indentation included. Otherwise
        // the line disappears, unless the statement shares it with another one: a following statement
        // needs the indentation, a preceding one the line break.
        bool startsLine = ContainsLineBreak(leading)
            || ContainsLineBreak(statement.GetFirstToken().GetPreviousToken().TrailingTrivia);
        if (!startsLine || trailing.Any(trivia => trivia.Kind != EnumProvider.SyntaxKind.EndOfLineTrivia))
            return leading.AddRange(trailing);

        // The line break after a statement is its trailing trivia.
        if (trailing.Count > 0 && leading.Count > 0
            && leading[leading.Count - 1].Kind == EnumProvider.SyntaxKind.WhiteSpaceTrivia)
        {
            return leading.RemoveAt(leading.Count - 1);
        }

        return leading;
    }

    private static bool ContainsLineBreak(SyntaxTriviaList triviaList) =>
        triviaList.Any(trivia => trivia.Kind == EnumProvider.SyntaxKind.EndOfLineTrivia);

    /// <summary>
    /// Finds the statement before which to insert SetAutoCalcFields.
    /// For repeat-until: walks up to find the enclosing if-FindSet or while statement.
    /// SetAutoCalcFields must be placed BEFORE the FindSet/Find call for it to take effect.
    /// For report triggers: returns null (SetAutoCalcFields belongs in OnPreDataItem).
    /// </summary>
    private static StatementSyntax? FindInsertionTarget(InvocationExpressionSyntax calcFieldsInvocation)
    {
        var current = calcFieldsInvocation.Parent;
        while (current is not null)
        {
            switch (current)
            {
                case RepeatStatementSyntax repeatStatement:
                    // Check if an ancestor if-statement contains the FindSet condition
                    var enclosingIf = FindEnclosingIfWithFind(repeatStatement);
                    if (enclosingIf is not null)
                        return InsertableOrNull(enclosingIf);

                    // Otherwise look for a standalone FindSet statement before the repeat
                    var precedingFind = FindPrecedingFindStatement(repeatStatement);
                    if (precedingFind is not null)
                        return precedingFind;

                    return InsertableOrNull(repeatStatement);

                case WhileStatementSyntax whileStatement:
                    return InsertableOrNull(whileStatement);

                case ForEachStatementSyntax forEachStatement:
                    return InsertableOrNull(forEachStatement);

                case MethodOrTriggerDeclarationSyntax:
                    // We've reached the method body without finding a loop.
                    // This is the report OnAfterGetRecord case where SetAutoCalcFields
                    // belongs in OnPreDataItem, not here. No CodeFix for this scenario.
                    return null;
            }
            current = current.Parent;
        }
        return null;
    }

    /// <summary>
    /// Returns the statement when a call can be inserted before it, directly or by wrapping it in begin..end.
    /// </summary>
    private static StatementSyntax? InsertableOrNull(StatementSyntax statement) =>
        statement.IsInStatementList() || statement.IsEmbeddedStatement() ? statement : null;

    /// <summary>
    /// Walks up from the repeat statement to find an enclosing if-statement whose condition
    /// contains a FindSet/Find call. Handles both:
    ///   if Rec.FindSet() then repeat...
    ///   if Rec.FindSet() then begin repeat... end;
    /// </summary>
    private static IfStatementSyntax? FindEnclosingIfWithFind(RepeatStatementSyntax repeatStatement)
    {
        SyntaxNode? parent = repeatStatement.Parent;

        // If repeat is inside begin...end, go one level up
        if (parent is BlockSyntax)
            parent = parent.Parent;

        if (parent is IfStatementSyntax ifStatement)
            return ifStatement;

        return null;
    }

    /// <summary>
    /// Looks for the FindSet/Find statement immediately before a repeat statement.
    /// </summary>
    private static StatementSyntax? FindPrecedingFindStatement(RepeatStatementSyntax repeatStatement)
    {
        if (repeatStatement.Parent is not BlockSyntax block)
            return null;

        var statements = block.Statements;
        for (int i = 0; i < statements.Count; i++)
        {
            if (statements[i] == repeatStatement && i > 0)
                return statements[i - 1];
        }
        return null;
    }

    private sealed class CalcFieldsCall
    {
        public ExpressionStatementSyntax Statement { get; }
        public CodeExpressionSyntax Receiver { get; }
        public SeparatedSyntaxList<CodeExpressionSyntax> Fields { get; }
        public ISymbol Variable { get; }
        public StatementSyntax Target { get; }

        public CalcFieldsCall(ExpressionStatementSyntax statement, CodeExpressionSyntax receiver,
            SeparatedSyntaxList<CodeExpressionSyntax> fields, ISymbol variable, StatementSyntax target)
        {
            Statement = statement;
            Receiver = receiver;
            Fields = fields;
            Variable = variable;
            Target = target;
        }
    }

    /// <summary>
    /// One SetAutoCalcFields call: inserted before <see cref="Destination"/>, or, when
    /// <see cref="ExistingFieldCount"/> is not zero, the existing call at it that gets the extra fields.
    /// </summary>
    private sealed class SetAutoCalcFieldsEdit
    {
        public StatementSyntax Destination { get; }
        public ISymbol Variable { get; }
        public CodeExpressionSyntax Receiver { get; }
        public List<CodeExpressionSyntax> Fields { get; } = new();
        public int ExistingFieldCount { get; }

        public SetAutoCalcFieldsEdit(StatementSyntax destination, ISymbol variable,
            CodeExpressionSyntax receiver, ExpressionStatementSyntax? existingCall)
        {
            Destination = destination;
            Variable = variable;
            Receiver = receiver;
            if (existingCall?.Expression is InvocationExpressionSyntax invocation)
                Fields.AddRange(invocation.ArgumentList.Arguments);
            ExistingFieldCount = Fields.Count;
        }
    }
}
