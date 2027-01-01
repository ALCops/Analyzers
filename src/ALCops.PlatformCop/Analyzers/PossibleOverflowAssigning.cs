using System.Collections.Immutable;
using System.Text.RegularExpressions;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class PossibleOverflowAssigning : DiagnosticAnalyzer
{
    // Diagnostic property that tells the CopyStr code fix the overflow is numeric, so there is no text to truncate
    internal const string NumericNarrowingProperty = "NumericNarrowing";

    // Diagnostic property that tells the CopyStr code fix the value is a key value of Get, so no argument names its target field
    internal const string KeyValueProperty = "KeyValue";

    private const string GetMethodName = "Get";
    private const string SetFilterMethodName = "SetFilter";
    private const string ValidateMethodName = "Validate";
    private readonly Lazy<Regex> strSubstNoPatternLazy =
        new Lazy<Regex>(() => new Regex("[#%](\\d+)", RegexOptions.Compiled));
    private Regex StrSubstNoPattern => this.strSubstNoPatternLazy.Value;

    // Build-in methods like Database.CompanyName() and Database.UserId() have indirectly a return length
    private static readonly Dictionary<string, int> BuiltInMethodNameWithReturnLength = new()
        {
            { "CompanyName", 30 },
            { "UserId", 50 }
        };

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.PossibleOverflowAssigning);

    public override void Initialize(AnalysisContext context)
    {
        context.RegisterOperationAction(
            AnalyzeTypeKindLabel,
            EnumProvider.OperationKind.AssignmentStatement,
            EnumProvider.OperationKind.ExitStatement);

        context.RegisterOperationAction(
            AnalyzeInvocation,
            EnumProvider.OperationKind.InvocationExpression);
    }

    #region AnalyzeTypeKindLabel
    // This rule is an extension of the CodeCop AA0139 to only check for Label variables without the MaxLength or Locked property explicitly set.
    // https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/analyzers/codecop-aa0139
    private void AnalyzeTypeKindLabel(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete())
            return;

        var sourceOperand = TryGetSourceOperand(ctx.Operation);
        if (sourceOperand?.Type.GetNavTypeKindSafe() != EnumProvider.NavTypeKind.Label)
            return;

        if (sourceOperand.GetSymbolSafe() is not IVariableSymbol variableSymbol)
            return;

        if (variableSymbol.Type.GetTypeSymbol() is not ILabelTypeSymbol labelTypeSymbol)
            return;

        // Let CodeCop AA0139 handle it if MaxLength or Locked is set
        if (labelTypeSymbol.Locked is true || labelTypeSymbol.MaxLength < int.MaxValue)
            return;

        var targetTypeSymbol = TryGetTargetTypeSymbol(ctx);
        if (targetTypeSymbol is null)
            return;

        bool isError = false;
        int targetTypeLength = targetTypeSymbol.GetTypeLength(ref isError);
        if (isError || targetTypeLength == int.MaxValue)
            return;

        var labelText = labelTypeSymbol.Text;
        if (string.IsNullOrEmpty(labelText))
            return;

        // CodeCop AA0139 raises a diagnostic if the label value exceeds the target length.
        // In contrast here we're going to raises a diagnostic only when the label value is shorter than the target
        if (labelText.Length < targetTypeLength)
        {
            var properties = ImmutableDictionary<string, string>.Empty
                .Add("TargetLength", targetTypeLength.ToString())
                .Add("HasMaxLengthProperty", "true");

            ctx.ReportDiagnostic(
                Diagnostic.Create(
                    DiagnosticDescriptors.PossibleOverflowAssigning,
                    sourceOperand.Syntax.GetLocation(),
                    properties,
#if NETSTANDARD2_1
                    variableSymbol.GetTypeSymbol().ToDisplayStringWithReflection(),
                    targetTypeSymbol.ToDisplayStringWithReflection()));
#else
                    variableSymbol.GetTypeSymbol().ToDisplayString(),
                    targetTypeSymbol.ToDisplayString()));
#endif
        }
    }

    private static IOperation? TryGetSourceOperand(IOperation operation)
    {
        IOperation? value = operation switch
        {
            IAssignmentStatement a => a.Value,
            IExitStatement e => e.ReturnedValue,
            _ => null
        };

        return value?.UnwrapConversions();
    }

    private static ITypeSymbol? TryGetTargetTypeSymbol(OperationAnalysisContext ctx)
    {
        return ctx.Operation switch
        {
            IAssignmentStatement a => a.Target?.Type,
            IExitStatement => TryGetContainingMethodReturnType(ctx),
            _ => null
        };
    }

    private static ITypeSymbol? TryGetContainingMethodReturnType(OperationAnalysisContext ctx)
    {
        if (ctx.ContainingSymbol is not IMethodSymbol method)
            return null;

        return method.ReturnValueSymbol.GetTypeSymbol();
    }

    #endregion

    private void AnalyzeInvocation(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Operation is not IInvocationExpression invocation)
            return;

        var targetMethod = invocation.TargetMethod;
        if (targetMethod is null || targetMethod.MethodKind != EnumProvider.MethodKind.BuiltInMethod)
            return;

        switch (targetMethod.Name)
        {
            case SetFilterMethodName:
                AnalyzeSetFilterInvocation(ctx, invocation);
                break;

            case ValidateMethodName:
                AnalyzeValidateInvocation(ctx, invocation);
                break;

            case GetMethodName:
                AnalyzeGetInvocation(ctx, invocation);
                break;
        }
    }

    private void AnalyzeSetFilterInvocation(OperationAnalysisContext ctx, IInvocationExpression invocation)
    {
        // Expect: SetFilter(Field, Filter, ...)
        if (invocation.Arguments.Length < 3)
            return;

        // FieldRef.SetFilter takes no field argument: its first argument is the filter expression itself
        if (invocation.Instance?.Type.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.FieldRef)
            return;

        if (invocation.Arguments[0].Value.UnwrapConversions().Type is not ITypeSymbol fieldType)
            return;

        if (fieldType.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Text)
            return;

        bool isError = false;
        int typeLength = fieldType.GetTypeLength(ref isError);
        if (isError || typeLength == int.MaxValue)
            return;

        foreach (int placeholderNumber in GetArgumentIndexes(invocation.Arguments[1].Value))
        {
            if (placeholderNumber < 1)
                continue;

            int argumentIndex = placeholderNumber + 1; // The placeholders are defines as %1, %2, %3, where in case of %1 we need the second (zero based) index of the arguments of the SetFilter method
            if (argumentIndex >= invocation.Arguments.Length)
                continue;

            var arg = invocation.Arguments[argumentIndex];

            // A value without a known length must not silence the placeholders after it
            bool isArgumentError = false;
            int expressionLength = this.CalculateMaxExpressionLength(arg.Value.UnwrapConversions(), ref isArgumentError);
            if (isArgumentError)
                continue;

            if (expressionLength > typeLength)
            {
                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.PossibleOverflowAssigning,
                    arg.Syntax.GetLocation(),
                    GetDisplayString(arg, invocation),
                    GetDisplayString(invocation.Arguments[0], invocation)));
            }
        }
    }

    private void AnalyzeValidateInvocation(OperationAnalysisContext ctx, IInvocationExpression invocation)
    {
        var targetMethod = invocation.TargetMethod;
        if (targetMethod is null)
            return;

        if (invocation.Arguments.Length < 2 ||
            invocation.Arguments[0].Value.Kind != EnumProvider.OperationKind.ConversionExpression)
        {
            return;
        }

        if (invocation.Arguments[0].Value.UnwrapConversions().Type is not ITypeSymbol fieldType)
            return;

        bool isError = false;
        int typeLength = fieldType.GetTypeLength(ref isError);
        if (isError || typeLength == int.MaxValue)
            return;

        var argOp = invocation.Arguments[1].Value.UnwrapConversions();
        int expressionLength = this.CalculateMaxExpressionLength(argOp, ref isError);
        if (isError)
            return;

        if (expressionLength > typeLength)
        {
            var isLabel = argOp.Type.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Label;
            var properties = ImmutableDictionary<string, string>.Empty
                .Add("TargetLength", typeLength.ToString())
                .Add("HasMaxLengthProperty", isLabel ? "true" : "false");

            ctx.ReportDiagnostic(
                Diagnostic.Create(
                    DiagnosticDescriptors.PossibleOverflowAssigning,
                    argOp.Syntax.GetLocation(),
                    properties,
                    GetDisplayString(invocation.Arguments[1], invocation),
                    GetDisplayString(invocation.Arguments[0], invocation)));
        }
    }

    private void AnalyzeGetInvocation(OperationAnalysisContext ctx, IInvocationExpression invocation)
    {
        var targetMethod = invocation.TargetMethod;
        if (targetMethod is null)
            return;

        if (invocation.Arguments.Length < 1)
            return;

        if (invocation.GetReceiverTableType(ctx.ContainingSymbol, out _) is not ITableTypeSymbol table)
            return;

        // Null when the compiler cannot build a key, such as for a table without fields in a document with errors
        if (table.PrimaryKey is null)
            return;

        if (invocation.Arguments.Length < table.PrimaryKey.Fields.Length)
            return;

        for (int index = 0; index < table.PrimaryKey.Fields.Length; index++)
        {
#if NETSTANDARD2_1
            var fieldType = table.PrimaryKey.Fields[index].OriginalDefinition.GetTypeSymbol();
#else
            var fieldType = table.PrimaryKey.Fields[index].Type;
#endif
            var argumentType = invocation.Arguments[index].GetTypeSymbol();

            if (fieldType is null || argumentType is null || argumentType.HasLength)
                continue;

            // An Integer key has no text length, so numeric narrowing is checked before the length comparison
            if (argumentType.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.BigInteger &&
                fieldType.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Integer)
            {
                if (IsConstantWithinIntegerRange(invocation.Arguments[index].Value))
                    continue;

                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.PossibleOverflowAssigning,
                    invocation.Arguments[index].Syntax.GetLocation(),
                    ImmutableDictionary<string, string>.Empty.Add(NumericNarrowingProperty, "true"),
#if NETSTANDARD2_1
                    argumentType.ToDisplayStringWithReflection(),
                    fieldType.ToDisplayStringWithReflection()));
#else
                    argumentType.ToDisplayString(),
                    fieldType.ToDisplayString()));
#endif
                continue;
            }

            bool isError = false;
            int fieldLength = fieldType.GetTypeLength(ref isError);
            if (isError || fieldLength == 0)
                continue;

            if (invocation.Arguments[index].Value is not IConversionExpression argValue)
                continue;

            int expressionLength = this.CalculateMaxExpressionLength(argValue.Operand, ref isError);
            if (isError)
                continue;

            if (expressionLength > fieldLength)
            {
                string lengthSuffix = expressionLength < int.MaxValue
                    ? $"[{expressionLength}]"
                    : string.Empty;

                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.PossibleOverflowAssigning,
                    invocation.Arguments[index].Syntax.GetLocation(),
                    ImmutableDictionary<string, string>.Empty.Add(KeyValueProperty, "true"),
#if NETSTANDARD2_1
                    $"{argumentType.ToDisplayStringWithReflection()}{lengthSuffix}",
                    fieldType.ToDisplayStringWithReflection()));
#else
                    $"{argumentType.ToDisplayString()}{lengthSuffix}",
                    fieldType.ToDisplayString()));
#endif
            }
        }
    }

    private static bool IsConstantWithinIntegerRange(IOperation operation) =>
        operation.UnwrapConversions().ConstantValue is { HasValue: true, Value: long and >= int.MinValue and <= int.MaxValue };

    private int CalculateMaxExpressionLength(IOperation expression, ref bool isError)
    {
        if (expression.Syntax.Parent.IsKind(EnumProvider.SyntaxKind.CaseLine))
        {
            isError = true;
            return 0;
        }

        if (expression is IParenthesizedExpression parenthesized)
            return this.CalculateMaxExpressionLength(parenthesized.Operand, ref isError);

        var kind = expression.Kind;
        switch (kind)
        {
            case var _ when kind == EnumProvider.OperationKind.LiteralExpression:
                if (expression.Type.IsTextType())
                    return expression.ConstantValue.Value.ToString()!.Length;
                ITypeSymbol type = expression.Type;
                if ((type is not null ? (type.NavTypeKind == EnumProvider.NavTypeKind.Char ? 1 : 0) : 0) != 0)
                    return 1;
                break;
            case var _ when kind == EnumProvider.OperationKind.ConversionExpression:
                return this.CalculateMaxExpressionLength(((IConversionExpression)expression).Operand, ref isError);
            case var _ when kind == EnumProvider.OperationKind.InvocationExpression:
                IInvocationExpression invocation = (IInvocationExpression)expression;
                IMethodSymbol targetMethod = invocation.TargetMethod;
                if (targetMethod is not null && targetMethod.ContainingSymbol?.Kind == EnumProvider.SymbolKind.Class)
                {
                    if (IsBuiltInMethodWithReturnLength(targetMethod, out int length))
                        return length;

                    switch (targetMethod.Name.ToLowerInvariant())
                    {
                        case "convertstr":
                        case "delchr":
                        case "delstr":
                        case "incstr":
                        case "lowercase":
                        case "uppercase":
                            if (invocation.Arguments.Length > 0)
                                return CalculateBuiltInMethodResultLength(invocation, 0, ref isError);
                            break;
                        case "copystr":
                            // Never longer than its source text, whatever the length argument says
                            if (invocation.Arguments.Length == 3)
                                return Math.Min(CalculateBuiltInMethodResultLength(invocation, 2, ref isError), GetDeclaredLength(invocation.Arguments[0].Value));
                            if (invocation.Arguments.Length == 2)
                                return GetDeclaredLength(invocation.Arguments[0].Value);
                            break;
                        case "format":
                            return 0;
                        case "padstr":
                            // Fills up to the length, so the source text does not limit the result
                            if (invocation.Arguments.Length >= 2)
                                return CalculateBuiltInMethodResultLength(invocation, 1, ref isError);
                            break;
                        case "substring":
                            if (invocation.Arguments.Length >= 2)
                                return Math.Min(CalculateBuiltInMethodResultLength(invocation, 1, ref isError), GetDeclaredLength(invocation.Instance));
                            if (invocation.Arguments.Length == 1)
                                return GetDeclaredLength(invocation.Instance);
                            break;
                        case "strsubstno":
                            if (invocation.Arguments.Length > 0)
                                return this.CalculateStrSubstNoMethodResultLength(invocation, ref isError);
                            break;
                        case "tolower":
                        case "toupper":
                            if (invocation.Instance is not null && invocation.Instance.IsBoundExpression())
                                return invocation.Instance.Type.GetTypeLength(ref isError);
                            break;
                    }
                }
                return expression.Type.GetTypeLength(ref isError);
            case var _ when kind == EnumProvider.OperationKind.LocalReferenceExpression:
            case var _ when kind == EnumProvider.OperationKind.GlobalReferenceExpression:
            case var _ when kind == EnumProvider.OperationKind.ReturnValueReferenceExpression:
            case var _ when kind == EnumProvider.OperationKind.ParameterReferenceExpression:
            case var _ when kind == EnumProvider.OperationKind.FieldAccess:
            case var _ when kind == EnumProvider.OperationKind.XmlPortDataItemAccess:
                return expression.Type.GetTypeLength(ref isError);
            case var _ when kind == EnumProvider.OperationKind.BinaryOperatorExpression:
                IBinaryOperatorExpression operatorExpression = (IBinaryOperatorExpression)expression;
                // Summed as long: an unbounded operand counts as int.MaxValue, and an int sum would wrap to a length that fits
                long combinedLength = (long)this.CalculateMaxExpressionLength(operatorExpression.LeftOperand, ref isError) + this.CalculateMaxExpressionLength(operatorExpression.RightOperand, ref isError);
                return (int)Math.Min(int.MaxValue, combinedLength);
        }
        isError = true;
        return 0;
    }

    private static int? TryGetLength(IInvocationExpression invocation, int lengthArgPos)
    {
        if (!(SemanticFacts.GetBoundExpressionArgument(invocation, lengthArgPos) is IConversionExpression expressionArgument))
            return new int?();
        ITypeSymbol type = expressionArgument.Operand.Type;
        return type.HasLength ? new int?(type.Length) : new int?();
    }

    private int CalculateBuiltInMethodResultLength(
      IInvocationExpression invocation,
      int lengthArgPos,
      ref bool isError)
    {
        IOperation operation = invocation.Arguments[lengthArgPos].Value;

        // The first argument is the text itself; a nested call is as long as its own calculation says
        if (lengthArgPos == 0 && operation.UnwrapConversions() is IInvocationExpression textInvocation)
            return this.CalculateMaxExpressionLength(textInvocation, ref isError);

        // Only parentheses are stripped: TryGetLength reads the declared length of a text argument from its conversion
        while (operation is IParenthesizedExpression parenthesized)
            operation = parenthesized.Operand;

        var kind = operation.Kind;
        switch (kind)
        {
            case var _ when kind == EnumProvider.OperationKind.LiteralExpression:
                Optional<object> constantValue = operation.ConstantValue;
                if (constantValue.HasValue)
                {
                    if (operation.Type.IsIntegralType())
                    {
                        constantValue = operation.ConstantValue;
                        return (int)constantValue.Value;
                    }
                    if (operation.Type.IsTextType())
                    {
                        constantValue = operation.ConstantValue;
                        return constantValue.Value.ToString()?.Length ?? 0;
                    }
                    break;
                }
                break;
            case var _ when kind == EnumProvider.OperationKind.InvocationExpression:
                // Kept apart from the outer call: the fallback below sizes the outer call, not the Integer call that computes its length
                IInvocationExpression lengthInvocation = (IInvocationExpression)operation;
                IMethodSymbol targetMethod = lengthInvocation.TargetMethod;
                if (targetMethod is not null && SemanticFacts.IsSameName(targetMethod.Name, "maxstrlen") && targetMethod.ContainingSymbol?.Kind == EnumProvider.SymbolKind.Class)
                {
                    ImmutableArray<IArgument> arguments = lengthInvocation.Arguments;
                    if (arguments.Length == 1)
                    {
                        IOperation operand = arguments[0].Value;
                        if (operand.Kind == EnumProvider.OperationKind.ConversionExpression)
                            operand = ((IConversionExpression)operand).Operand;
                        return operand.Type.GetTypeLength(ref isError);
                    }
                    break;
                }
                break;
        }
        if (TryGetLengthBound(operation) is int lengthBound)
            return lengthBound;

        return TryGetLength(invocation, lengthArgPos) ?? invocation.Type.GetTypeLength(ref isError);
    }

    // The highest value of StrLen(Text) or MaxStrLen(Text), also with literals subtracted from it, or null when the text has no declared length or the operation is something else
    private static int? TryGetLengthBound(IOperation operation)
    {
        operation = operation.UnwrapConversions();

        // A literal has no sign, so subtracting one never raises the value
        if (operation is IBinaryOperatorExpression subtraction &&
            subtraction.BinaryOperationKind == EnumProvider.BinaryOperationKind.IntegerSubtract &&
            subtraction.RightOperand.UnwrapConversions() is { ConstantValue: { HasValue: true, Value: int and >= 0 and var subtrahend } } right &&
            right.Kind == EnumProvider.OperationKind.LiteralExpression)
        {
            return TryGetLengthBound(subtraction.LeftOperand) is int bound ? Math.Max(0, bound - subtrahend) : null;
        }

        if (operation is not IInvocationExpression { Arguments.Length: 1 } invocation ||
            invocation.TargetMethod is not IMethodSymbol method ||
            method.ContainingSymbol?.Kind != EnumProvider.SymbolKind.Class ||
            !(SemanticFacts.IsSameName(method.Name, "strlen") || SemanticFacts.IsSameName(method.Name, "maxstrlen")))
        {
            return null;
        }

        int length = GetDeclaredLength(invocation.Arguments[0].Value);
        return length == int.MaxValue ? null : length;
    }

    // int.MaxValue when the text has no declared length
    private static int GetDeclaredLength(IOperation? text)
    {
        if (text is null)
            return int.MaxValue;

        bool isError = false;
        int length = text.UnwrapConversions().Type.GetTypeLength(ref isError);
        return isError ? int.MaxValue : length;
    }

    private int CalculateStrSubstNoMethodResultLength(
      IInvocationExpression invocation,
      ref bool isError)
    {
        IOperation operation = invocation.Arguments[0].Value;
        if (!operation.Type.IsTextType())
        {
            isError = true;
            return -1;
        }
        Optional<object> constantValue = operation.ConstantValue;
        if (!constantValue.HasValue)
        {
            isError = true;
            return -1;
        }
        constantValue = operation.ConstantValue;
        string? input = constantValue.Value.ToString();
        if (input is null)
        {
            isError = true;
            return -1;
        }
        Match match = this.StrSubstNoPattern.Match(input);
        int num;
        for (num = input.Length; !isError && match.Success && num < int.MaxValue; match = match.NextMatch())
        {
            string s = match.Groups[1].Value;
            int result = 0;
            if (int.TryParse(s, out result) && 0 < result && result < invocation.Arguments.Length)
            {
                int expressionLength = this.CalculateMaxExpressionLength(invocation.Arguments[result].Value, ref isError);
                num = expressionLength == int.MaxValue ? expressionLength : num + expressionLength - s.Length - 1;
            }
        }
        return !isError ? num : -1;
    }

    private static string GetDisplayString(IArgument argument, IInvocationExpression operation)
    {
#if NETSTANDARD2_1
        return ((IConversionExpression)argument.Value).Operand.Type.ToDisplayStringWithReflection();
#else
        return ((IConversionExpression)argument.Value).Operand.Type.ToDisplayString();
#endif
    }

    private List<int> GetArgumentIndexes(IOperation operand)
    {
        List<int> results = new List<int>();
        operand = operand.UnwrapConversions();

        if (operand.Syntax.Kind != EnumProvider.SyntaxKind.LiteralExpression)
            return results;

        foreach (Match match in this.StrSubstNoPattern.Matches(operand.Syntax.ToFullString()))
        {
            if (int.TryParse(match.Groups[1].Value, out int number))
            {
                if (!results.Contains(number))
                    results.Add(number);
            }
        }

        return results;
    }

    private static bool IsBuiltInMethodWithReturnLength(IMethodSymbol targetMethod, out int length)
    {
        length = 0;

        if (targetMethod.MethodKind != EnumProvider.MethodKind.BuiltInMethod)
            return false;

        return BuiltInMethodNameWithReturnLength.TryGetValue(targetMethod.Name, out length);
    }
}