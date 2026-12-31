using System.Collections.Immutable;
using System.Text.RegularExpressions;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class SetRangeWithFilterOperators : DiagnosticAnalyzer
{
    private const string SetRangeMethodName = "SetRange";

    private readonly Lazy<Regex> replacementFieldPatternLazy = new Lazy<Regex>((Func<Regex>)(() => new Regex(@"%\d+", RegexOptions.Compiled)));

    private Regex ReplacementFieldPatternLazy => this.replacementFieldPatternLazy.Value;

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.SetRangeWithFilterOperators);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterOperationAction(
            this.AnalyzeInvocation,
            EnumProvider.OperationKind.InvocationExpression);

    private void AnalyzeInvocation(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Operation is not IInvocationExpression operation)
            return;

        if (operation.TargetMethod.MethodKind != EnumProvider.MethodKind.BuiltInMethod ||
            operation.TargetMethod.Name != SetRangeMethodName ||
            operation.GetReceiverTableType(ctx.ContainingSymbol, out _) is null ||
            operation.Arguments.Length < 2)
        {
            return;
        }

        if (IsFilterExpression(operation.Arguments[1].Value) ||
            (operation.Arguments.Length == 3 && IsFilterExpression(operation.Arguments[2].Value)))
        {
            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.SetRangeWithFilterOperators,
                operation.Syntax.GetLocation()));
        }
    }

    private bool IsFilterExpression(IOperation operand)
    {
        if (operand.Type.GetNavTypeKindSafe() != EnumProvider.NavTypeKind.String && operand.Type.GetNavTypeKindSafe() != EnumProvider.NavTypeKind.Joker)
            return false;

        if (operand.Syntax.Kind != EnumProvider.SyntaxKind.LiteralExpression)
            return false;

        string parameterString = operand.Syntax.ToString();

        return ContainsFilterOperators(parameterString) || this.ReplacementFieldPatternLazy.IsMatch(parameterString);
    }

    private static bool ContainsFilterOperators(string parameterString) =>
        parameterString.IndexOfAny(['<', '>', '*', '&', '|']) >= 0 || parameterString.Contains("..");
}