using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Text;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class UseSetAutoCalcFieldsForLoops : DiagnosticAnalyzer
{
    private static readonly ImmutableHashSet<string> FindSetMethods =
        ImmutableHashSet.Create(SemanticFacts.NameEqualityComparer, "FindSet", "Find");

    private static readonly ImmutableHashSet<string> NextMethods =
        ImmutableHashSet.Create(SemanticFacts.NameEqualityComparer, "Next");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCodeBlockAction(AnalyzeCodeBlock);

    private static void AnalyzeCodeBlock(CodeBlockAnalysisContext context)
    {
        if (context.IsObsolete() ||
            context.CodeBlock is not MethodOrTriggerDeclarationSyntax methodOrTrigger)
        {
            return;
        }

        if (context.OwningSymbol is not IMethodSymbol methodSymbol)
            return;

        var body = methodOrTrigger.Body;
        if (body is null)
            return;

        var operation = context.SemanticModel.GetOperation(body, context.CancellationToken);
        if (operation is null)
            return;

        var walker = new CalcFieldsInLoopWalker(
            methodSymbol, GetImplicitLoopRecord(methodSymbol), context.CancellationToken);
        walker.Visit(operation);

        foreach (var diagnostic in walker.Diagnostics)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops,
                diagnostic.Location,
                diagnostic.VariableName));
        }
    }

    /// <summary>
    /// For report DataItem OnAfterGetRecord triggers, the entire body is implicitly a loop
    /// on the DataItem's record variable.
    /// </summary>
    private static IReportDataItemSymbol? GetImplicitLoopRecord(IMethodSymbol methodSymbol)
    {
        if (methodSymbol.MethodKind != EnumProvider.MethodKind.Trigger)
            return null;

        if (!SemanticFacts.IsSameName(methodSymbol.Name, "OnAfterGetRecord"))
            return null;

        return methodSymbol.ContainingSymbol as IReportDataItemSymbol;
    }

    private sealed class CalcFieldsDiagnosticInfo(Location location, string variableName)
    {
        public Location Location { get; } = location;
        public string VariableName { get; } = variableName;
    }

    private sealed class CalcFieldsInLoopWalker : OperationWalker
    {
        private readonly CancellationToken _cancellationToken;
        private readonly IMethodSymbol _containingMethod;
        private readonly List<CalcFieldsDiagnosticInfo> _diagnostics = new();

        // One entry per enclosing loop: the records that drive it, empty when no record does.
        private readonly Stack<ImmutableArray<ISymbol>> _loopRecords = new();

        // Tracks nesting depth inside conditional branches (if/case) relative to
        // the current loop. Reset to 0 when entering a new loop body.
        private int _conditionalDepth;
        private readonly Stack<int> _savedConditionalDepths = new();

        public IReadOnlyList<CalcFieldsDiagnosticInfo> Diagnostics => _diagnostics;

        public CalcFieldsInLoopWalker(
            IMethodSymbol containingMethod, IReportDataItemSymbol? implicitLoopRecord, CancellationToken cancellationToken)
        {
            _containingMethod = containingMethod;
            _cancellationToken = cancellationToken;

            // If this is an OnAfterGetRecord trigger, the entire body is an implicit loop
            if (implicitLoopRecord is not null)
                _loopRecords.Push(ImmutableArray.Create<ISymbol>(implicitLoopRecord));
        }

        public override void VisitInvocationExpression(IInvocationExpression operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (IsInLoop() && _conditionalDepth == 0 && IsCalcFieldsCall(operation))
            {
                var record = operation.GetReceiverRecordSymbol(_containingMethod);
                if (record is not null &&
                    IsLoopRecord(record) &&
                    !IsTemporaryRecord(operation))
                {
                    // The current record is identified by its table; the message calls it Rec.
                    _diagnostics.Add(new CalcFieldsDiagnosticInfo(
                        operation.Syntax.GetLocation(),
                        record is ITableTypeSymbol ? "Rec" : record.Name));
                }
            }

            base.VisitInvocationExpression(operation);
        }

        public override void VisitWhileRepeatLoopStatement(IWhileRepeatLoopStatement operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (operation.LoopKind == EnumProvider.LoopKind.Repeat)
            {
                // repeat-until: every record that calls Next() in the condition drives the loop
                PushLoop(FindCalledRecords(operation.Condition, NextMethods));
                Visit(operation.Body);
                Visit(operation.Condition);
                PopLoop();
            }
            else
            {
                // while-do: loop variable could be in the condition (FindSet/Find)
                PushLoop(FindCalledRecords(operation.Condition, FindSetMethods));
                Visit(operation.Condition);
                Visit(operation.Body);
                PopLoop();
            }
        }

        public override void VisitForEachLoopStatement(IForEachLoopStatement operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            PushLoop(operation.IterationVariable?.GetRecordSymbol() is { } record
                ? ImmutableArray.Create(record)
                : ImmutableArray<ISymbol>.Empty);
            Visit(operation.Expression);
            Visit(operation.Body);
            PopLoop();
        }

        public override void VisitForLoopStatement(IForLoopStatement operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            // For loops don't typically loop over records, but we still walk the body
            // without a loop record (CalcFields won't match this loop)
            PushLoop(ImmutableArray<ISymbol>.Empty);
            Visit(operation.InitialValue);
            Visit(operation.EndValue);
            Visit(operation.Body);
            PopLoop();
        }

        public override void VisitIfStatement(IIfStatement operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (!IsInLoop())
            {
                base.VisitIfStatement(operation);
                return;
            }

            // Inside a loop: walk branches with incremented conditional depth.
            // This suppresses direct CalcFields detection but still discovers nested loops.
            _conditionalDepth++;
            Visit(operation.Condition);
            Visit(operation.IfTrueStatement);
            Visit(operation.IfFalseStatement);
            _conditionalDepth--;
        }

        public override void VisitCaseStatement(ICaseStatement operation)
        {
            _cancellationToken.ThrowIfCancellationRequested();

            if (!IsInLoop())
            {
                base.VisitCaseStatement(operation);
                return;
            }

            // Inside a loop: walk case lines with incremented conditional depth.
            _conditionalDepth++;
            Visit(operation.Value);
            foreach (var caseLine in operation.CaseLines)
                Visit(caseLine);
            if (operation.ElseStatement is not null)
                Visit(operation.ElseStatement);
            _conditionalDepth--;
        }

        private bool IsInLoop() => _loopRecords.Count > 0;

        private void PushLoop(ImmutableArray<ISymbol> loopRecords)
        {
            // Save current conditional depth on the stack (encoded with the loop records)
            // and reset to 0: inside a new loop, code is unconditional relative to that loop.
            _savedConditionalDepths.Push(_conditionalDepth);
            _conditionalDepth = 0;
            _loopRecords.Push(loopRecords);
        }

        private void PopLoop()
        {
            _loopRecords.Pop();
            _conditionalDepth = _savedConditionalDepths.Pop();
        }

        private bool IsLoopRecord(ISymbol record) =>
            _loopRecords.Any(loopRecords => loopRecords.Any(loopRecord => loopRecord.Equals(record)));

        private static bool IsCalcFieldsCall(IInvocationExpression invocation)
        {
            var targetMethod = invocation.TargetMethod;
            if (targetMethod is null)
                return false;

            return targetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod &&
                   SemanticFacts.IsSameName(targetMethod.Name, "CalcFields");
        }

        /// <summary>
        /// Returns true when the record the CalcFields call targets is temporary by any means:
        /// the <c>temporary</c> keyword on the variable, or a backing table declared with
        /// <c>TableType = Temporary</c>. SetAutoCalcFields rewrites the SQL SELECT and is a no-op
        /// on in-memory temporary records, so the suggestion would be wrong there.
        /// </summary>
        private bool IsTemporaryRecord(IInvocationExpression invocation)
        {
            var table = invocation.GetReceiverTableType(_containingMethod, out var recordType);
            return recordType?.IsTemporary() ?? table?.IsTemporary() == true;
        }

        /// <summary>
        /// The records that one of the built-in <paramref name="methodNames"/> is called on in a loop condition,
        /// such as <c>Rec.Next() = 0</c> or <c>Rec.FindSet()</c>.
        /// </summary>
        private ImmutableArray<ISymbol> FindCalledRecords(IOperation? condition, ImmutableHashSet<string> methodNames)
        {
            if (condition is null)
                return ImmutableArray<ISymbol>.Empty;

            var finder = new MethodCallFinder(methodNames, _containingMethod);
            finder.Visit(condition);
            return finder.FoundRecords.ToImmutableArray();
        }
    }

    /// <summary>
    /// Finds the built-in method calls (from a set of method names) in an operation tree
    /// and identifies the records they are called on.
    /// </summary>
    private sealed class MethodCallFinder : OperationWalker
    {
        private readonly ImmutableHashSet<string> _methodNames;
        private readonly IMethodSymbol _containingMethod;
        public List<ISymbol> FoundRecords { get; } = new();

        public MethodCallFinder(ImmutableHashSet<string> methodNames, IMethodSymbol containingMethod)
        {
            _methodNames = methodNames;
            _containingMethod = containingMethod;
        }

        public override void VisitInvocationExpression(IInvocationExpression operation)
        {
            var targetMethod = operation.TargetMethod;
            if (targetMethod is not null &&
                targetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod &&
                _methodNames.Contains(targetMethod.Name) &&
                operation.GetReceiverRecordSymbol(_containingMethod) is { } record)
            {
                FoundRecords.Add(record);
            }

            base.VisitInvocationExpression(operation);
        }
    }
}
