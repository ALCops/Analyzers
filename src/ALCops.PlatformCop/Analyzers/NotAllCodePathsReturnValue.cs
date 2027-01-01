using System.Collections;
using System.Collections.Immutable;
using ALCops.Common;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class NotAllCodePathsReturnValue : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.NotAllCodePathsReturnValue);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSyntaxNodeAction(
            AnalyzeDeclaration,
            EnumProvider.SyntaxKind.MethodDeclaration);
    // Can be extended to triggers in the future: EnumProvider.SyntaxKind.TriggerDeclaration

    private static void AnalyzeDeclaration(SyntaxNodeAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Node is not MethodDeclarationSyntax declarationSyntax)
        {
            return;
        }

        if (declarationSyntax.ReturnValue is null)
        {
            return;
        }

        if (declarationSyntax is MethodDeclarationSyntax methodSyntax && methodSyntax.IsTryFunction())
        {
            return;
        }

        if (ctx.ContainingSymbol is not IMethodSymbol methodSymbol)
        {
            return;
        }

        var returnValue = methodSymbol.ReturnValueSymbol;

        if (returnValue is null)
        {
            return;
        }

        if (declarationSyntax.Body is null)
        {
            return;
        }

        var bodyOperation = ctx.SemanticModel.GetOperation(declarationSyntax.Body, ctx.CancellationToken);

        if (bodyOperation is null)
        {
            return;
        }

        var hasNamedReturn = returnValue.IsNamed;

        var flowAnalyzer = new FlowAnalyzer(ctx.SemanticModel, ctx.CancellationToken);

        var finalStates = flowAnalyzer.AnalyzeOperation(
            bodyOperation,
            ImmutableHashSet.Create(false),
            hasNamedReturn,
            returnValue.Name,
            out var hasPathWithoutValue);

        var hasFallthroughWithoutValue = hasNamedReturn
            ? finalStates.Contains(false)
            : finalStates.Count > 0;

        if (!hasPathWithoutValue && !hasFallthroughWithoutValue)
        {
            return;
        }

        ctx.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.NotAllCodePathsReturnValue,
            declarationSyntax.Name.GetLocation(),
            methodSymbol.GetDiagnosticDisplayText(MethodSymbolDisplayFormat.MethodSignature)));
    }

    private sealed class FlowAnalyzer(SemanticModel semanticModel, CancellationToken cancellationToken)
    {
        private readonly SemanticModel _semanticModel = semanticModel;
        private readonly CancellationToken _cancellationToken = cancellationToken;
        private readonly Stack<ImmutableHashSet<bool>> _breakStates = new();

        public ImmutableHashSet<bool> AnalyzeOperation(
            IOperation? operation,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName,
            out bool hasPathWithoutValue)
        {
            hasPathWithoutValue = false;

            if (operation is null || states.Count == 0)
            {
                return states;
            }

            switch (operation)
            {
                case IBlockStatement block:
                    return AnalyzeStatements(block.Statements, states, hasNamedReturn, returnVariableName, out hasPathWithoutValue);

                case IStatementList statementList:
                    return AnalyzeStatements(statementList.Statements, states, hasNamedReturn, returnVariableName, out hasPathWithoutValue);

                case IAssignmentStatement assignment:
                    if (hasNamedReturn && IsNamedReturnOrField(assignment.Target.UnwrapConversions(), returnVariableName))
                    {
                        return ImmutableHashSet.Create(true);
                    }

                    var targetStates = AnalyzeCondition(assignment.Target, states, hasNamedReturn, returnVariableName);

                    return AnalyzeCondition(assignment.Value, targetStates, hasNamedReturn, returnVariableName);

                case IWithStatement withStatement:
                    // The value is evaluated once; the body always runs.
                    return AnalyzeOperation(
                        withStatement.Body,
                        AnalyzeCondition(withStatement.Value, states, hasNamedReturn, returnVariableName),
                        hasNamedReturn,
                        returnVariableName,
                        out hasPathWithoutValue);

                case IExitStatement exitStatement:
                    var returnsValue = exitStatement.ReturnedValue is not null;

                    if (!returnsValue)
                    {
                        if (!hasNamedReturn)
                        {
                            hasPathWithoutValue = true;
                        }
                        else
                        {
                            foreach (var assigned in states)
                            {
                                if (!assigned)
                                {
                                    hasPathWithoutValue = true;
                                    break;
                                }
                            }
                        }
                    }

                    return ImmutableHashSet<bool>.Empty;

                case IBreakStatement:
                    if (_breakStates.Count == 0)
                    {
                        return states;
                    }

                    var breakStates = _breakStates.Pop().Union(states);
                    _breakStates.Push(breakStates);

                    return ImmutableHashSet<bool>.Empty;

                case IIfStatement ifStatement:
                    var conditionStates = AnalyzeCondition(
                        ifStatement.Condition,
                        states,
                        hasNamedReturn,
                        returnVariableName);

                    var trueStates = AnalyzeOperation(
                        ifStatement.IfTrueStatement,
                        conditionStates,
                        hasNamedReturn,
                        returnVariableName,
                        out var truePathWithoutValue);

                    var falsePathWithoutValue = false;

                    var falseStates = ifStatement.IfFalseStatement is null
                        ? conditionStates
                        : AnalyzeOperation(
                            ifStatement.IfFalseStatement,
                            conditionStates,
                            hasNamedReturn,
                            returnVariableName,
                            out falsePathWithoutValue);

                    hasPathWithoutValue = truePathWithoutValue || falsePathWithoutValue;

                    return trueStates.Union(falseStates);

                case ICaseStatement caseStatement:
                    // Case selector is evaluated exactly once, no short-circuit; treat like an if condition.
                    var caseSelectorStates = AnalyzeCondition(
                        caseStatement.Value,
                        states,
                        hasNamedReturn,
                        returnVariableName);

                    // The first label is always evaluated; a later one only when the earlier ones do not match.
                    if (caseStatement.CaseLines.FirstOrDefault()?.Expressions.FirstOrDefault() is IOperation firstLabel)
                    {
                        caseSelectorStates = AnalyzeCondition(
                            firstLabel,
                            caseSelectorStates,
                            hasNamedReturn,
                            returnVariableName);
                    }

                    if (caseSelectorStates.Count == 0)
                    {
                        return caseSelectorStates;
                    }

                    var mergedStates = ImmutableHashSet<bool>.Empty;
                    var caseHasPathWithoutValue = false;

                    foreach (var caseLine in caseStatement.CaseLines)
                    {
                        var caseLineStates = AnalyzeCaseLine(
                            caseLine,
                            caseSelectorStates,
                            hasNamedReturn,
                            returnVariableName,
                            out var caseLineHasPathWithoutValue);

                        caseHasPathWithoutValue |= caseLineHasPathWithoutValue;
                        mergedStates = mergedStates.Union(caseLineStates);
                    }

                    if (caseStatement.ElseStatement is not null)
                    {
                        var elseStates = AnalyzeOperation(
                            caseStatement.ElseStatement,
                            caseSelectorStates,
                            hasNamedReturn,
                            returnVariableName,
                            out var elseHasPathWithoutValue);

                        caseHasPathWithoutValue |= elseHasPathWithoutValue;
                        mergedStates = mergedStates.Union(elseStates);
                    }
                    else if (!IsExhaustiveCase(caseStatement))
                    {
                        mergedStates = mergedStates.Union(caseSelectorStates);
                    }

                    hasPathWithoutValue = caseHasPathWithoutValue;

                    return mergedStates;

                case IWhileRepeatLoopStatement loopStatement:
                    if (loopStatement.LoopKind == EnumProvider.LoopKind.Repeat)
                    {
                        // repeat-until: body runs at least once, then the condition is evaluated at least once.
                        var repeatBodyStates = AnalyzeLoopBody(
                            loopStatement.Body,
                            states,
                            hasNamedReturn,
                            returnVariableName,
                            out var repeatHasPathWithoutValue,
                            out var repeatBreakStates);

                        hasPathWithoutValue = repeatHasPathWithoutValue;

                        if (repeatBodyStates.Count == 0)
                        {
                            return repeatBreakStates;
                        }

                        var repeatConditionStates = AnalyzeCondition(
                            loopStatement.Condition,
                            repeatBodyStates,
                            hasNamedReturn,
                            returnVariableName);

                        return repeatConditionStates.Union(repeatBreakStates);
                    }

                    // while-do: condition is evaluated at least once before the body, body may not run.
                    var whileConditionStates = AnalyzeCondition(
                        loopStatement.Condition,
                        states,
                        hasNamedReturn,
                        returnVariableName);

                    if (whileConditionStates.Count == 0)
                    {
                        return whileConditionStates;
                    }

                    var bodyStates = AnalyzeLoopBody(
                        loopStatement.Body,
                        whileConditionStates,
                        hasNamedReturn,
                        returnVariableName,
                        out var loopHasPathWithoutValue,
                        out var whileBreakStates);

                    hasPathWithoutValue = loopHasPathWithoutValue;

                    return whileConditionStates.Union(bodyStates).Union(whileBreakStates);

                case IForLoopStatement forLoop:
                    // for i := from to to do: from and to are evaluated at least once, body may not run.
                    var forFromStates = AnalyzeCondition(
                        forLoop.InitialValue,
                        states,
                        hasNamedReturn,
                        returnVariableName);

                    if (forFromStates.Count == 0)
                    {
                        return forFromStates;
                    }

                    var forRangeStates = AnalyzeCondition(
                        forLoop.EndValue,
                        forFromStates,
                        hasNamedReturn,
                        returnVariableName);

                    if (forRangeStates.Count == 0)
                    {
                        return forRangeStates;
                    }

                    // The initial value is assigned to the loop variable even when the body never runs.
                    if (hasNamedReturn && IsNamedReturnOrField(forLoop.LoopVariable, returnVariableName))
                    {
                        forRangeStates = ImmutableHashSet.Create(true);
                    }

                    var forBodyStates = AnalyzeLoopBody(
                        forLoop.Body,
                        forRangeStates,
                        hasNamedReturn,
                        returnVariableName,
                        out var forHasPathWithoutValue,
                        out var forBreakStates);

                    hasPathWithoutValue = forHasPathWithoutValue;

                    return forRangeStates.Union(forBodyStates).Union(forBreakStates);

                case IForEachLoopStatement forEachLoop:
                    // foreach x in collection: collection expression is evaluated once, body may not run.
                    var forEachExprStates = AnalyzeCondition(
                        forEachLoop.Expression,
                        states,
                        hasNamedReturn,
                        returnVariableName);

                    if (forEachExprStates.Count == 0)
                    {
                        return forEachExprStates;
                    }

                    var forEachBodyStates = AnalyzeLoopBody(
                        forEachLoop.Body,
                        forEachExprStates,
                        hasNamedReturn,
                        returnVariableName,
                        out var forEachHasPathWithoutValue,
                        out var forEachBreakStates);

                    hasPathWithoutValue = forEachHasPathWithoutValue;

                    return forEachExprStates.Union(forEachBodyStates).Union(forEachBreakStates);

                case IInvocationExpression invocation:
                    return AnalyzeInvocationWithOperands(invocation, states, hasNamedReturn, returnVariableName);

                case IExpressionStatement expressionStatement
                    when expressionStatement.Expression is IInvocationExpression wrappedInvocation:
                    return AnalyzeInvocationWithOperands(wrappedInvocation, states, hasNamedReturn, returnVariableName);

                default:
                    return states;
            }
        }

        private static ImmutableHashSet<bool> AnalyzeInvocation(
            IInvocationExpression invocation,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName)
        {
            if (FlowTerminatingBuiltIns.IsFlowTerminatingCall(invocation))
            {
                return ImmutableHashSet<bool>.Empty;
            }

            if (hasNamedReturn && InvocationAssignsNamedReturn(invocation, returnVariableName))
            {
                return ImmutableHashSet.Create(true);
            }

            return states;
        }

        // Also follows the receiver and the arguments, which are evaluated before the call itself:
        // `Message(Format(Result.Get(No)))`. Each goes through AnalyzeCondition on its own, so a
        // short-circuit operator in one argument does not hide a guaranteed write in another.
        private static ImmutableHashSet<bool> AnalyzeInvocationWithOperands(
            IInvocationExpression invocation,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName)
        {
            if (invocation.Instance is not null)
            {
                states = AnalyzeCondition(invocation.Instance, states, hasNamedReturn, returnVariableName);
            }

            foreach (var argument in invocation.Arguments)
            {
                states = AnalyzeCondition(argument.Value, states, hasNamedReturn, returnVariableName);
            }

            return AnalyzeInvocation(invocation, states, hasNamedReturn, returnVariableName);
        }

        private bool IsExhaustiveCase(ICaseStatement caseStatement)
        {
            var selectorType = GetCaseSelectorType(caseStatement.Value.UnwrapConversions());

            return selectorType switch
            {
                IEnumBaseTypeSymbol enumType => IsExhaustiveCase(
                    caseStatement,
                    _semanticModel.Compilation
                        .GetEnumValuesIncludingExtensionsWithReflection(enumType)
                        .Select(static enumValue => enumValue.Ordinal)),
                IOptionTypeSymbol optionType => IsExhaustiveCase(
                    caseStatement,
                    optionType.Values.Select(static optionValue => optionValue.Ordinal)),
                IContainerSymbol container => IsExhaustiveCase(
                    caseStatement,
                    container.GetMembers().OfType<IOptionSymbol>().Select(static optionValue => optionValue.Ordinal)),
                _ => false
            };
        }

        private ITypeSymbol? GetCaseSelectorType(IOperation selector) =>
            selector.Type ?? GetOperationSymbol(selector)?.GetTypeSymbol();

        private bool IsExhaustiveCase(ICaseStatement caseStatement, IEnumerable<int> possibleOrdinals)
        {
            var expectedOrdinals = possibleOrdinals.ToImmutableHashSet();

            if (expectedOrdinals.Count == 0)
            {
                return false;
            }

            var handledOrdinals = ImmutableHashSet<int>.Empty;

            foreach (var caseLine in caseStatement.CaseLines)
            {
                foreach (var expression in caseLine.Expressions)
                {
                    if (GetCaseLabelOrdinal(expression) is int ordinal)
                    {
                        handledOrdinals = handledOrdinals.Add(ordinal);
                    }
                }
            }

            return expectedOrdinals.IsSubsetOf(handledOrdinals);
        }

        private int? GetCaseLabelOrdinal(IOperation expression)
        {
            return GetOperationSymbol(expression) switch
            {
                IEnumValueSymbol enumValue => enumValue.Ordinal,
                IOptionSymbol optionValue => optionValue.Ordinal,
                _ => null
            };
        }

        private ISymbol? GetOperationSymbol(IOperation operation)
        {
            var unwrappedOperation = operation.UnwrapConversions();
            var operationSymbol = unwrappedOperation.GetSymbolSafe();

            if (operationSymbol is not null)
            {
                return operationSymbol;
            }

            try
            {
                return _semanticModel.GetSymbolInfo(unwrappedOperation.Syntax, _cancellationToken).Symbol;
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        // Follows the calls in any expression that is evaluated: a condition, loop bound,
        // assignment value, call receiver or call argument. Only a write to the named return can
        // change the states here, because a call that ends the path has no value to use.
        private static ImmutableHashSet<bool> AnalyzeCondition(
            IOperation condition,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName)
        {
            if (!hasNamedReturn || !states.Contains(false))
            {
                return states;
            }

            condition = condition.UnwrapConversions();

            if (condition is IBinaryOperatorExpression binaryExpression)
            {
                var leftStates = AnalyzeCondition(
                    binaryExpression.LeftOperand,
                    states,
                    hasNamedReturn,
                    returnVariableName);

                var rightStates = AnalyzeCondition(
                    binaryExpression.RightOperand,
                    leftStates,
                    hasNamedReturn,
                    returnVariableName);

                // `and`/`or` can skip the right operand. So can a range in a list: the upper bound is
                // compared only when the value is not below the lower bound.
                var isShortCircuit = condition.Syntax.IsKind(EnumProvider.SyntaxKind.LogicalAndExpression)
                    || condition.Syntax.IsKind(EnumProvider.SyntaxKind.LogicalOrExpression)
                    || condition.Syntax.IsKind(EnumProvider.SyntaxKind.RangeExpression);

                return isShortCircuit ? leftStates.Union(rightStates) : rightStates;
            }

            var conditionalExpressionKind = EnumProvider.OperationKind.ConditionalExpression;
            if (conditionalExpressionKind != default
                && condition.Kind == conditionalExpressionKind
                && condition.GetPropertyIfExists<IOperation>("Condition") is IOperation conditionalCondition
                && condition.GetPropertyIfExists<IOperation>("WhenTrue") is IOperation whenTrue
                && condition.GetPropertyIfExists<IOperation>("WhenFalse") is IOperation whenFalse)
            {
                var conditionStates = AnalyzeCondition(
                    conditionalCondition,
                    states,
                    hasNamedReturn,
                    returnVariableName);

                var trueStates = AnalyzeCondition(
                    whenTrue,
                    conditionStates,
                    hasNamedReturn,
                    returnVariableName);

                var falseStates = AnalyzeCondition(
                    whenFalse,
                    conditionStates,
                    hasNamedReturn,
                    returnVariableName);

                return trueStates.Union(falseStates);
            }

            if (condition is IUnaryOperatorExpression unaryExpression)
            {
                return AnalyzeCondition(
                    unaryExpression.Operand,
                    states,
                    hasNamedReturn,
                    returnVariableName);
            }

            if (condition is IInvocationExpression call)
            {
                return AnalyzeInvocationWithOperands(call, states, hasNamedReturn, returnVariableName);
            }

            switch (condition)
            {
                case IInListExpression inList:
                    return AnalyzeInList(inList, states, hasNamedReturn, returnVariableName);

                case IFieldAccess { Instance: IOperation instance }:
                    return AnalyzeCondition(instance, states, hasNamedReturn, returnVariableName);

                case ITextIndexAccess textIndex:
                    states = AnalyzeCondition(textIndex.TextExpression, states, hasNamedReturn, returnVariableName);

                    return AnalyzeCondition(textIndex.Index, states, hasNamedReturn, returnVariableName);

                case IArrayElementReferenceExpression arrayElement:
                    states = AnalyzeCondition(arrayElement.ArrayReference, states, hasNamedReturn, returnVariableName);

                    foreach (var index in arrayElement.Indexes)
                    {
                        states = AnalyzeCondition(index, states, hasNamedReturn, returnVariableName);
                    }

                    return states;
            }

            // Look for calls before scanning the syntax: the `Rec` receiver the binder inserts for a bare
            // call has the whole object declaration as its syntax.
            var invocations = condition.DescendantsAndSelf().OfType<IInvocationExpression>().ToList();

            if (invocations.Count == 0 || ContainsBranchingExpression(condition))
            {
                return states;
            }

            foreach (var invocation in invocations)
            {
                states = AnalyzeInvocation(invocation, states, hasNamedReturn, returnVariableName);
            }

            return states;
        }

        // `Value in [A, B]` compares like `(Value = A) or (Value = B)`: the value and the first item are
        // always evaluated, a later item only when the earlier ones do not match.
        private static ImmutableHashSet<bool> AnalyzeInList(
            IInListExpression inList,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName)
        {
            states = AnalyzeCondition(inList.Value, states, hasNamedReturn, returnVariableName);

            return inList.List.FirstOrDefault() is IOperation firstItem
                ? AnalyzeCondition(firstItem, states, hasNamedReturn, returnVariableName)
                : states;
        }

        private ImmutableHashSet<bool> AnalyzeLoopBody(
            IOperation loopBody,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName,
            out bool hasPathWithoutValue,
            out ImmutableHashSet<bool> breakStates)
        {
            _breakStates.Push(ImmutableHashSet<bool>.Empty);

            try
            {
                return AnalyzeOperation(
                    loopBody,
                    states,
                    hasNamedReturn,
                    returnVariableName,
                    out hasPathWithoutValue);
            }
            finally
            {
                breakStates = _breakStates.Pop();
            }
        }

        // Skip conditions where an operand may not execute: short-circuit `and`/`or` or a
        // conditional (ternary-like) expression. Treating them as no-op keeps PC0038 conservative.
        private static bool ContainsBranchingExpression(IOperation condition) =>
            condition.Syntax.DescendantNodesAndSelf().Any(static node =>
                node.IsKind(EnumProvider.SyntaxKind.LogicalAndExpression) ||
                node.IsKind(EnumProvider.SyntaxKind.LogicalOrExpression) ||
                node.IsKind(EnumProvider.SyntaxKind.ConditionalExpression));

        // Calls can initialize the named return or one of its fields through the receiver
        // or a `var` argument. Unwrap argument conversions inserted for differing parameter types.
        private static bool InvocationAssignsNamedReturn(IInvocationExpression invocation, string returnVariableName)
        {
            if (IsNamedReturnOrField(invocation.Instance, returnVariableName))
            {
                return true;
            }

            foreach (var argument in invocation.Arguments)
            {
                if (argument.Parameter is IParameterSymbol parameter
                    && parameter.IsVar
                    && IsNamedReturnOrField(argument.Value.UnwrapConversions(), returnVariableName))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsNamedReturnOrField(IOperation? target, string returnVariableName)
        {
            if (target is null)
            {
                return false;
            }

            target = target.UnwrapIndexers();

            if (target.IsNamedReturnTarget(returnVariableName))
            {
                return true;
            }

            return target is IFieldAccess { Instance: IOperation instance }
                && instance.UnwrapConversions().UnwrapIndexers().IsNamedReturnTarget(returnVariableName);
        }

        private ImmutableHashSet<bool> AnalyzeStatements(
            IEnumerable<IOperation> statements,
            ImmutableHashSet<bool> initialStates,
            bool hasNamedReturn,
            string returnVariableName,
            out bool hasPathWithoutValue)
        {
            var states = initialStates;
            var anyPathWithoutValue = false;

            foreach (var statement in statements)
            {
                states = AnalyzeOperation(
                    statement,
                    states,
                    hasNamedReturn,
                    returnVariableName,
                    out var statementHasPathWithoutValue);

                anyPathWithoutValue |= statementHasPathWithoutValue;

                if (states.Count == 0)
                {
                    break;
                }
            }

            hasPathWithoutValue = anyPathWithoutValue;

            return states;
        }

        private ImmutableHashSet<bool> AnalyzeCaseLine(
            object caseLine,
            ImmutableHashSet<bool> states,
            bool hasNamedReturn,
            string returnVariableName,
            out bool hasPathWithoutValue)
        {
            hasPathWithoutValue = false;

            if (caseLine is IOperation caseOperation)
            {
                var bodyOperation = caseOperation.GetPropertyIfExists<IOperation>("Body")
                    ?? caseOperation.GetPropertyIfExists<IOperation>("Statement");

                if (bodyOperation is not null)
                {
                    return AnalyzeOperation(
                        bodyOperation,
                        states,
                        hasNamedReturn,
                        returnVariableName,
                        out hasPathWithoutValue);
                }

                var statements = caseOperation.GetPropertyIfExists<IEnumerable>("Statements");

                if (statements is null)
                {
                    return states;
                }

                var result = states;

                foreach (var statement in statements)
                {
                    if (statement is not IOperation statementOperation)
                    {
                        continue;
                    }

                    result = AnalyzeOperation(
                        statementOperation,
                        result,
                        hasNamedReturn,
                        returnVariableName,
                        out var statementHasPathWithoutValue);

                    hasPathWithoutValue |= statementHasPathWithoutValue;

                    if (result.Count == 0)
                    {
                        break;
                    }
                }

                return result;
            }

            return states;
        }
    }
}
