using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;
using Microsoft.Dynamics.Nav.CodeAnalysis.Utilities;

namespace ALCops.LinterCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class OptionTypeShouldBeEnum : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.OptionTypeShouldBeEnum);

    public override void Initialize(AnalysisContext context)
    {
        context.RegisterSyntaxNodeAction(
            new Action<SyntaxNodeAnalysisContext>(this.AnalyzeSyntaxNodes),
            EnumProvider.SyntaxKind.OptionDataType);

        context.RegisterSymbolAction(
            new Action<SymbolAnalysisContext>(this.AnalyzeVariables),
            EnumProvider.SymbolKind.GlobalVariable,
            EnumProvider.SymbolKind.LocalVariable);
    }

    #region SyntaxNodeAnalysis 
    private void AnalyzeSyntaxNodes(SyntaxNodeAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Node is not OptionDataTypeSyntax optionDataType)
            return;

        bool skipDueToLocalOrGlobalVariable = optionDataType.Parent is SimpleTypeReferenceSyntax && !IsParameterOrReturnValue(optionDataType);
        if (skipDueToLocalOrGlobalVariable)
            return;

        bool skipDueToIsEventSubscriber = ctx.ContainingSymbol is IMethodSymbol method && method.IsEventSubscriber();
        if (skipDueToIsEventSubscriber)
            return;

        bool skipDueToTableIsOfTypeCDS = ctx.ContainingSymbol.GetContainingApplicationObjectTypeSymbol() is ITableTypeSymbol table && table.TableType == EnumProvider.TableTypeKind.CDS;
        if (skipDueToTableIsOfTypeCDS)
            return;

        if (optionDataType.Parent is FieldSyntax fieldSyntax &&
            IsFlowFieldWithOptionCalculation(fieldSyntax, ctx))
        {
            return;
        }

        ctx.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.OptionTypeShouldBeEnum,
            optionDataType.GetLocation()
        ));
    }

    private static bool IsParameterOrReturnValue(OptionDataTypeSyntax optionDataType)
    {
        var parent = optionDataType.Parent?.Parent;
        return parent is not null && (parent.Kind == EnumProvider.SyntaxKind.Parameter || parent.Kind == EnumProvider.SyntaxKind.ReturnValue);
    }

    private static bool IsFlowFieldWithOptionCalculation(FieldSyntax fieldSyntax, SyntaxNodeAnalysisContext ctx)
    {
        var propertyList = fieldSyntax.PropertyList?.Properties;
        if (propertyList is null)
            return false;

        foreach (var property in propertyList)
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            if (property is PropertySyntax propertySyntax &&
                propertySyntax.Value is FieldCalculationFormulaSyntax fieldCalculation &&
                fieldCalculation.Field is QualifiedNameSyntax qualifiedNameSyntax)
            {
                var fieldSymbol = ctx.SemanticModel.GetSymbolInfo(qualifiedNameSyntax, ctx.CancellationToken).Symbol;
                if (fieldSymbol?.GetTypeSymbol().GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Option)
                {
                    return true;
                }
            }
        }
        return false;
    }
    #endregion

    #region VariableAnalysis
    private void AnalyzeVariables(SymbolAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Symbol is not IVariableSymbol variable)
            return;

        if (variable.Type.GetNavTypeKindSafe() != EnumProvider.NavTypeKind.Option)
            return;

        // The body of the method, or the whole object for a global variable
        ISymbol? scope = variable.Kind == EnumProvider.SymbolKind.LocalVariable
            ? variable.ContainingSymbol
            : variable.GetContainingApplicationObjectTypeSymbol();
        if (scope is null)
            return;

        if (IsPassedToOtherModule(variable, scope, ctx))
            return;

        ctx.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.OptionTypeShouldBeEnum,
            variable.GetLocation()
        ));
    }

    /// <summary>
    /// Whether <paramref name="variable"/> is an argument of a call whose signature the developer cannot change,
    /// because the called procedure or the receiver of the called built-in method belongs to another module.
    /// </summary>
    private static bool IsPassedToOtherModule(IVariableSymbol variable, ISymbol scope, SymbolAnalysisContext ctx)
    {
        SyntaxNode? scopeSyntax = scope.DeclaringSyntaxReference?.GetSyntax(ctx.CancellationToken);
        if (scopeSyntax is null)
            return false;

        // Uncached by the compilation, and it keeps the bodies it has bound: one model for all calls of this variable.
        SemanticModel? semanticModel = null;

        foreach (var node in scopeSyntax.DescendantNodes())
        {
            ctx.CancellationToken.ThrowIfCancellationRequested();

            switch (node)
            {
                case InvocationExpressionSyntax invocation:
                    foreach (var argument in invocation.ArgumentList.Arguments)
                    {
                        if (!IsNamed(argument, variable))
                            continue;

                        semanticModel ??= ctx.Compilation.GetSemanticModel(scopeSyntax.SyntaxTree);
                        if (References(argument, variable, semanticModel, ctx.CancellationToken) &&
                            semanticModel.GetOperation(invocation, ctx.CancellationToken) is IInvocationExpression operation &&
                            IsOwnedByOtherModule(operation, variable))
                        {
                            return true;
                        }
                    }

                    break;

                // A one-parameter method called as `Proc := Value` has no invocation syntax. Its target has no symbol,
                // or the method itself when the parameter is optional, as on built-in setters.
                case AssignmentStatementSyntax assignment when IsNamed(assignment.Source, variable):
                    semanticModel ??= ctx.Compilation.GetSemanticModel(scopeSyntax.SyntaxTree);
                    if (References(assignment.Source, variable, semanticModel, ctx.CancellationToken) &&
                        semanticModel.GetSymbolInfo(assignment.Target, ctx.CancellationToken).Symbol is null or IMethodSymbol &&
                        semanticModel.GetOperation(assignment, ctx.CancellationToken) is IInvocationExpression setterCall &&
                        IsOwnedByOtherModule(setterCall, variable))
                    {
                        return true;
                    }

                    break;
            }
        }

        return false;
    }

    private static bool IsOwnedByOtherModule(IInvocationExpression invocation, IVariableSymbol variable)
    {
        if (invocation.TargetMethod.MethodKind != EnumProvider.MethodKind.BuiltInMethod)
            return invocation.TargetMethod.ContainingModule != variable.ContainingModule;

        // Every built-in method belongs to the platform, so what it is called on decides. A bare record method in a
        // table or tableextension has no instance; a static method (Message, Format) has neither instance nor table.
        // A platform type (Dialog, FieldRef, JsonObject) has no module, and nothing in it dictates an option.
        ITypeSymbol? receiver = GetReceiver(invocation)?.Type ?? invocation.GetReceiverTableType(variable, out _);

        return receiver?.OriginalDefinition.ContainingModule is { } module && module != variable.ContainingModule;
    }

    /// <summary>
    /// The receiver of the call. A field or part of a test page has a platform type, so the test page itself, whose
    /// type is defined by the page it opens, stands in for it.
    /// </summary>
    private static IOperation? GetReceiver(IInvocationExpression invocation)
    {
        IOperation? receiver = invocation.Instance;

        while (true)
        {
            switch (receiver)
            {
                case ITestFieldAccess field:
                    receiver = field.Instance;
                    break;

                case ITestPartAccess part:
                    receiver = part.Instance;
                    break;

                default:
                    return receiver;
            }
        }
    }

    /// <summary>Text pre-filter that keeps calls without the variable from being bound.</summary>
    private static bool IsNamed(CodeExpressionSyntax expression, IVariableSymbol variable) =>
        GetVariableName(expression)?.GetIdentifierOrLiteralValue().IsSameName(variable.Name) == true;

    private static bool References(
        CodeExpressionSyntax expression, IVariableSymbol variable, SemanticModel semanticModel, CancellationToken cancellationToken) =>
        GetVariableName(expression) is { } name &&
        semanticModel.GetSymbolInfo(name, cancellationToken).Symbol is { } symbol &&
        variable.Equals(symbol);

    /// <summary>The identifier of <c>Mode</c>, <c>Mode::Match</c> and <c>this.Mode</c>, also in parentheses.</summary>
    private static IdentifierNameSyntax? GetVariableName(ExpressionSyntax expression)
    {
        while (expression is ParenthesizedExpressionSyntax parenthesized)
            expression = parenthesized.Expression;

        ExpressionSyntax inner = expression is OptionAccessExpressionSyntax optionAccess ? optionAccess.Expression : expression;

        return (inner is MemberAccessExpressionSyntax memberAccess ? memberAccess.Name : inner) as IdentifierNameSyntax;
    }
    #endregion
}