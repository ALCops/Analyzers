using System.Collections.Immutable;
using ALCops.Common;
using ALCops.Common.Extensions;
using ALCops.Common.Helpers;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.PlatformCop.Analyzers;

/// <summary>
/// Reports a load-fields call on a setup or reference table that a read on the same variable follows.
/// The server data cache already serves these tables after one full read, so the partial read gains nothing.
/// </summary>
[DiagnosticAnalyzer]
public sealed class PartialRecordsOnSetupTables : DiagnosticAnalyzer
{
    private const string GetRecordOnceMethodName = "GetRecordOnce";

    private static readonly ImmutableHashSet<string> ReadMethods =
        RecordMethodClassification.SingleRecordReadMethods.Add("FindSet");

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.PartialRecordsOnSetupTables);

    // SetLoadFields was introduced in runtime 6.0 (BC17, Fall 2020); Spring2021OrGreater (BC18)
    // is the closest version guard available.
    public override VersionCompatibility SupportedVersions =>
        VersionProvider.VersionCompatibility.Spring2021OrGreater;

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCodeBlockAction(AnalyzeCodeBlock);

    private static void AnalyzeCodeBlock(CodeBlockAnalysisContext context)
    {
        if (context.IsObsolete() ||
            context.CodeBlock is not MethodOrTriggerDeclarationSyntax { Body: { } body } ||
            !ContainsLoadFieldsIdentifier(body))
        {
            return;
        }

        var operation = context.SemanticModel.GetOperation(body, context.CancellationToken);
        if (operation is null)
            return;

        var walker = new LoadFieldsWalker(context.OwningSymbol, context.CancellationToken);
        walker.Visit(operation);

        foreach (var call in walker.GetFindings())
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.PartialRecordsOnSetupTables,
                call.Operation.Syntax.GetLocation(),
                call.Operation.TargetMethod.Name,
                call.Table.Name,
                call.IsSingleton
                    ? PlatformCopAnalyzers.PartialRecordsOnSetupTablesSingletonReason
                    : PlatformCopAnalyzers.PartialRecordsOnSetupTablesReferenceReason));
        }
    }

    private static bool ContainsLoadFieldsIdentifier(SyntaxNode body)
    {
        foreach (var token in body.DescendantTokens())
        {
            if (token.Kind == EnumProvider.SyntaxKind.IdentifierToken &&
                token.ValueText is { } name &&
                RecordMethodClassification.LoadFieldsMethods.Contains(name.UnquoteIdentifier()))
            {
                return true;
            }
        }

        return false;
    }

    private sealed class LoadFieldsCall(IInvocationExpression operation, ISymbol receiver, ITableTypeSymbol table, bool isSingleton)
    {
        public IInvocationExpression Operation { get; } = operation;
        public ISymbol Receiver { get; } = receiver;
        public ITableTypeSymbol Table { get; } = table;
        public bool IsSingleton { get; } = isSingleton;
    }

    private sealed class LoadFieldsWalker(ISymbol owner, CancellationToken cancellationToken) : OperationWalker
    {
        /// <summary>Load-fields calls that a later read on the current path would use.</summary>
        private ImmutableHashSet<LoadFieldsCall> _pending = ImmutableHashSet<LoadFieldsCall>.Empty;

        private readonly HashSet<LoadFieldsCall> _confirmed = new();

        /// <summary>Variables with a Next call or passed as an argument, anywhere in the body.</summary>
        private readonly HashSet<ISymbol> _iteratedOrPassed = new();

        /// <summary>Names used inside expressions the SDK walker does not descend into.</summary>
        private readonly HashSet<string> _unvisitedNames = new(SemanticFacts.NameEqualityComparer);

        public IEnumerable<LoadFieldsCall> GetFindings() =>
            _confirmed.Where(call => call.IsSingleton ||
                (!_iteratedOrPassed.Contains(call.Receiver) && !_unvisitedNames.Contains(call.Receiver.Name)));

        public override void VisitInvocationExpression(IInvocationExpression operation)
        {
            cancellationToken.ThrowIfCancellationRequested();
            base.VisitInvocationExpression(operation);

            var methodName = operation.TargetMethod.Name;
            var isBuiltIn = operation.TargetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod;

            if (isBuiltIn && SemanticFacts.IsSameName(methodName, "Clear"))
            {
                if (operation.Arguments.Length > 0 && GetVariable(operation.Arguments[0].Value) is { } cleared)
                    CancelPending(cleared);
                return;
            }

            // Error and FieldError end the path like exit; ClearAll starts every variable over.
            if (FlowTerminatingBuiltIns.IsFlowTerminatingCall(operation) ||
                (isBuiltIn && SemanticFacts.IsSameName(methodName, "ClearAll")))
            {
                _pending = ImmutableHashSet<LoadFieldsCall>.Empty;
            }

            foreach (var argument in operation.Arguments)
            {
                if (GetVariable(argument.Value) is { } passed)
                    _iteratedOrPassed.Add(passed);
            }

            if (GetReceiver(operation, out var table) is { } receiver)
                ClassifyRecordMethodCall(operation, methodName, isBuiltIn, receiver, table!);
        }

        private void ClassifyRecordMethodCall(IInvocationExpression operation, string methodName, bool isBuiltIn,
            ISymbol receiver, ITableTypeSymbol table)
        {
            if (!isBuiltIn)
            {
                if (SemanticFacts.IsSameName(methodName, GetRecordOnceMethodName))
                    ConfirmPending(receiver);
            }
            else if (ReadMethods.Contains(methodName))
            {
                ConfirmPending(receiver);
            }
            else if (RecordMethodClassification.LoadFieldsMethods.Contains(methodName))
            {
                HandleLoadFields(operation, methodName, receiver, table);
            }
            else if (SemanticFacts.IsSameName(methodName, "Next"))
            {
                _iteratedOrPassed.Add(receiver);
            }
            else if (SemanticFacts.IsSameName(methodName, "Reset"))
            {
                CancelPending(receiver);
            }
        }

        private void HandleLoadFields(IInvocationExpression operation, string methodName, ISymbol receiver, ITableTypeSymbol table)
        {
            // SetBaseLoadFields never takes arguments and still selects a subset; without arguments
            // SetLoadFields goes back to loading every field and AddLoadFields adds nothing.
            if (operation.Arguments.IsEmpty && !SemanticFacts.IsSameName(methodName, "SetBaseLoadFields"))
            {
                if (SemanticFacts.IsSameName(methodName, "SetLoadFields"))
                    CancelPending(receiver);
                return;
            }

            if (table.TableType != EnumProvider.TableTypeKind.Normal)
                return;

            // The synthesized local is the Rec of a TableNo codeunit's OnRun: the caller's own record,
            // which the caller may iterate.
            var isSingleton = TableHelper.IsSingletonSetupTable(table);
            if (isSingleton ||
                (receiver.Kind == EnumProvider.SymbolKind.LocalVariable && !receiver.IsSynthesized && TableHelper.IsReferenceTable(table)))
            {
                _pending = _pending.Add(new LoadFieldsCall(operation, receiver, table, isSingleton));
            }
        }

        private void ConfirmPending(ISymbol receiver) =>
            _confirmed.UnionWith(_pending.Where(call => call.Receiver.Equals(receiver)));

        private void CancelPending(ISymbol receiver) =>
            _pending = _pending.Except(_pending.Where(call => call.Receiver.Equals(receiver)));

        private ISymbol? GetReceiver(IInvocationExpression operation, out ITableTypeSymbol? table)
        {
            table = operation.GetReceiverTableType(owner, out var recordType);
            if (table is null || recordType?.Temporary == true)
                return null;

            return operation.Instance is null ? table : GetVariable(operation.Instance);
        }

        /// <summary>
        /// The local or global variable or the xmlport table element an expression names. <c>Rec</c>, <c>this</c>
        /// and the bare form inside a table bind to different symbols for one instance, so all three yield the
        /// table symbol. A report data item yields null: the platform reads it with a partial selection of its
        /// own, which the load-fields call extends, so removing the call would not give a full read.
        /// </summary>
        private static ISymbol? GetVariable(IOperation operation)
        {
            var symbol = operation.GetRecordSymbol();
            return symbol is ITableTypeSymbol or IXmlPortNodeSymbol ||
                symbol?.Kind == EnumProvider.SymbolKind.LocalVariable ||
                symbol?.Kind == EnumProvider.SymbolKind.GlobalVariable
                    ? symbol
                    : null;
        }

        #region Control flow

        // Branches are walked from the same state, so a call in one branch is not paired with a read in another.

        public override void VisitIfStatement(IIfStatement operation)
        {
            Visit(operation.Condition);

            var before = _pending;
            Visit(operation.IfTrueStatement);
            var afterTrue = _pending;

            _pending = before;
            Visit(operation.IfFalseStatement);
            _pending = _pending.Union(afterTrue);
        }

        public override void VisitCaseStatement(ICaseStatement operation)
        {
            Visit(operation.Value);

            var before = _pending;
            var after = ImmutableHashSet<LoadFieldsCall>.Empty;
            foreach (var caseLine in operation.CaseLines)
            {
                _pending = before;
                Visit(caseLine);
                after = after.Union(_pending);
            }

            _pending = before;
            if (operation.ElseStatement is not null)
                Visit(operation.ElseStatement);
            _pending = _pending.Union(after);
        }

        public override void VisitWhileRepeatLoopStatement(IWhileRepeatLoopStatement operation)
        {
            if (operation.LoopKind != EnumProvider.LoopKind.Repeat)
            {
                base.VisitWhileRepeatLoopStatement(operation);
                return;
            }

            // The SDK walker visits the condition first; a repeat runs its body first.
            Visit(operation.Body);
            Visit(operation.Condition);
        }

        public override void VisitExitStatement(IExitStatement operation)
        {
            base.VisitExitStatement(operation);
            _pending = ImmutableHashSet<LoadFieldsCall>.Empty;
        }

        #endregion

        /// <summary>
        /// The SDK walker does not descend into is, as and conditional expressions, and the netstandard SDK cannot
        /// name their interfaces; code that does not compile yet exposes no operands. A Next call or argument in
        /// there would go unseen, so every name inside counts as one. Every other operation that ends up here is a reference: its name is not a use of a variable, but the
        /// receiver it hangs on can hold a call.
        /// </summary>
        public override void DefaultVisit(IOperation operation)
        {
            if (!IsSkippedExpression(operation.Kind))
            {
                if (GetReceiverOfAccess(operation) is { } receiver)
                    Visit(receiver);

                return;
            }

            if (operation.Syntax is null)
                return;

            foreach (var identifier in operation.Syntax.DescendantNodes().OfType<IdentifierNameSyntax>())
            {
                if (identifier.Identifier.ValueText is { } name)
                    _unvisitedNames.Add(name.UnquoteIdentifier());
            }
        }

        /// <summary>
        /// The is, as and conditional kinds resolve to <c>None</c> on an SDK without them, and some operations do have
        /// that kind.
        /// </summary>
        private static bool IsSkippedExpression(OperationKind kind) =>
            kind != default &&
            (kind == EnumProvider.OperationKind.IsExpression ||
             kind == EnumProvider.OperationKind.AsExpression ||
             kind == EnumProvider.OperationKind.ConditionalExpression ||
             kind == EnumProvider.OperationKind.InvalidExpression ||
             kind == EnumProvider.OperationKind.InvalidStatement);

        private static IOperation? GetReceiverOfAccess(IOperation operation) =>
            operation switch
            {
                IQueryElementAccess access => access.Instance,
                ITestPartAccess access => access.Instance,
                ITestFilterAccess access => access.Instance,
                ITestFilterFieldAccess access => access.Instance,
                _ => null
            };
    }
}
