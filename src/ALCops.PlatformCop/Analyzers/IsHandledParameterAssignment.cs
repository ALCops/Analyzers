using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class IsHandledParameterAssignment : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.IsHandledParameterAssignment);

    public override void Initialize(AnalysisContext context)
    {
        context.RegisterOperationAction(
            CheckIsHandledAssignments,
            EnumProvider.OperationKind.AssignmentStatement);

        context.RegisterOperationAction(
            CheckIsHandledInvocations,
            EnumProvider.OperationKind.InvocationExpression);
    }

    private void CheckIsHandledInvocations(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Operation is not IInvocationExpression invocation)
            return;

        // Ensure TargetMethod has valid parameters
        if (invocation.TargetMethod.Parameters.Length != invocation.Arguments.Length)
            return;

        for (int i = 0; i < invocation.Arguments.Length; i++)
        {
            var argument = invocation.Arguments[i];
            var parameter = invocation.TargetMethod.Parameters[i];

            // Check if argument is a reference to IsHandled passed as a var parameter
            if (argument.Value is not IParameterReferenceExpression parameterRef)
                continue;

            if (!parameter.IsVar)
                continue;

            if (!IsIsHandledEventSubscriberParameter(parameterRef.Parameter))
                continue;

            if (HasPrecedingExitStatement(ctx.Operation, parameterRef.Parameter))
                continue;

            // Report the diagnostic
            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.IsHandledParameterAssignment,
                argument.Value.Syntax.GetLocation()));
        }
    }

    private void CheckIsHandledAssignments(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete())
            return;

        if (ctx.Operation is not IAssignmentStatement assignment)
            return;

        if (assignment.Target.Kind != EnumProvider.OperationKind.ParameterReferenceExpression)
            return; // check the parameter is assigned a value

        IParameterSymbol parameter = ((IParameterReferenceExpression)assignment.Target).Parameter;

        if (!IsIsHandledEventSubscriberParameter(parameter))
            return;

        if (assignment.Value.ConstantValue.HasValue && (bool)assignment.Value.ConstantValue.Value)
            return; // check for true assignment

        if (HasPrecedingExitStatement(ctx.Operation, parameter))
            return;

        if (IsSelfGuardedOrAssignment(assignment.Value))
            return;

        // any other not true assignment should not be done
        ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.IsHandledParameterAssignment,
                assignment.Syntax.GetLocation()));
    }

    private static bool IsIsHandledEventSubscriberParameter(IParameterSymbol parameter)
    {
        if (parameter.ContainingSymbol is null)
            return false;

        // check for event subscriber method
        if (parameter.ContainingSymbol.Kind != EnumProvider.SymbolKind.Method)
            return false;

        if (!((IMethodSymbol)parameter.ContainingSymbol).IsEventSubscriber())
            return false;

        // check for "var IsHandled: Boolean" parameter
        if (!CheckIsHandledName(parameter.Name) || (parameter.ParameterType.NavTypeKind != EnumProvider.NavTypeKind.Boolean) || !parameter.IsVar)
            return false;

        return true;
    }

    private static bool CheckIsHandledName(string name)
    {
        // checks for name(s) used with the "IsHandled Pattern"
        // "Handled" is also used in the Base / System App, see: https://github.com/search?q=repo%3AStefanMaron%2FMSDyn365BC.Code.History+%22var+Handled%3A+Boolean%22&type=code
        return SemanticFacts.IsSameName(name, "ishandled") || SemanticFacts.IsSameName(name, "handled");
    }

    // Whether "if IsHandled then exit;" runs on every path to the operation: it precedes the operation, or a
    // statement around it, in the same statement list, or the operation is in the guard's own else arm.
    private static bool HasPrecedingExitStatement(IOperation operation, IParameterSymbol parameter)
    {
        foreach (var statement in operation.Syntax.AncestorsAndSelf().OfType<StatementSyntax>())
        {
            if (statement.Parent is IfStatementSyntax enclosingIf &&
                enclosingIf.ElseStatement == statement &&
                IsExitGuard(enclosingIf, parameter))
            {
                return true;
            }

            if (statement.IsInStatementList() &&
                statement.GetSiblings()
                    .TakeWhile(sibling => sibling.SpanStart < statement.SpanStart)
                    .Any(sibling => AlwaysRunsExitGuard(sibling, parameter)))
            {
                return true;
            }
        }

        return false;
    }

    // The statements of a nested "begin..end" and of a "with" body always run; those of a branch or a loop may not.
    // What follows "if ... then exit else ..." is reached through the else arm alone.
    private static bool AlwaysRunsExitGuard(StatementSyntax statement, IParameterSymbol parameter) => statement switch
    {
        IfStatementSyntax ifStatement => IsExitGuard(ifStatement, parameter) ||
            (ifStatement.Statement is ExitStatementSyntax &&
             ifStatement.ElseStatement is { } elseStatement &&
             AlwaysRunsExitGuard(elseStatement, parameter)),
        BlockSyntax or WithStatementSyntax => statement.ChildNodes()
            .OfType<StatementSyntax>()
            .Any(child => AlwaysRunsExitGuard(child, parameter)),
        _ => false
    };

    // AL identifiers are case-insensitive and may be quoted
    private static bool IsExitGuard(IfStatementSyntax ifStatement, IParameterSymbol parameter) =>
        ifStatement.Condition is IdentifierNameSyntax condition &&
        condition.Identifier.ValueText?.UnquoteIdentifier().IsSameName(parameter.Name) == true &&
        ifStatement.Statement is ExitStatementSyntax;

    private static bool IsSelfGuardedOrAssignment(IOperation operation)
    {
        // checks for the pattern: IsHandled := IsHandled or SomeOtherCondition;

        if (operation.Kind != EnumProvider.OperationKind.BinaryOperatorExpression)
            return false;
        IBinaryOperatorExpression operatorExpression = (IBinaryOperatorExpression)operation;

        var kind = operatorExpression.BinaryOperationKind;
        if (kind != EnumProvider.BinaryOperationKind.BooleanOr &&
            kind != EnumProvider.BinaryOperationKind.BooleanConditionalOr)
        {
            return false;
        }

        // check left side of or statement
        if (operatorExpression.LeftOperand.Kind == EnumProvider.OperationKind.ParameterReferenceExpression)
        {
            IParameterSymbol parameter = ((IParameterReferenceExpression)operatorExpression.LeftOperand).Parameter;
            if (IsIsHandledEventSubscriberParameter(parameter))
                return true;
        }
        // check right side of or statement
        if (operatorExpression.RightOperand.Kind == EnumProvider.OperationKind.ParameterReferenceExpression)
        {
            IParameterSymbol parameter = ((IParameterReferenceExpression)operatorExpression.RightOperand).Parameter;
            if (IsIsHandledEventSubscriberParameter(parameter))
                return true;
        }

        return false;
    }
}