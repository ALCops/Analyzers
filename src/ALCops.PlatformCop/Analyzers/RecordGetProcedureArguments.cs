using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class RecordGetProcedureArguments : DiagnosticAnalyzer
{
    private const string GetMethodName = "Get";
    private const string PrimaryKeyFieldName = "Primary Key";

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.RecordGetProcedureArguments
        );

    private static readonly Dictionary<NavTypeKind, HashSet<NavTypeKind>> ImplicitConversions = new()
    {
        // Integer can be converted to Decimal, Option and/or BigInteger
        { EnumProvider.NavTypeKind.Integer, new HashSet<NavTypeKind> { EnumProvider.NavTypeKind.Decimal, EnumProvider.NavTypeKind.Option, EnumProvider.NavTypeKind.BigInteger } },

        // BigInteger can be converted to Duration and/or Integer.
        // From runtime 18 Microsoft widens Integer fields to BigInteger while the keys they refer to stay Integer.
        // Whether the value fits is only known at runtime, so PC0022 reports the possible overflow as a Warning.
        { EnumProvider.NavTypeKind.BigInteger, new HashSet<NavTypeKind> { EnumProvider.NavTypeKind.Duration, EnumProvider.NavTypeKind.Integer } },

        // Code can be converted to Text
        { EnumProvider.NavTypeKind.Code, new HashSet<NavTypeKind> { EnumProvider.NavTypeKind.Text } },

        // Text can be converted to Code
        { EnumProvider.NavTypeKind.Text, new HashSet<NavTypeKind> { EnumProvider.NavTypeKind.Code } },

        // String(literal) can be converted to Text and/or Code
        { EnumProvider.NavTypeKind.String, new HashSet<NavTypeKind> { EnumProvider.NavTypeKind.Text, EnumProvider.NavTypeKind.Code } },

        // Explicity set Enum can not be converted
        { EnumProvider.NavTypeKind.Enum, new HashSet<NavTypeKind>() }
    };

    public override void Initialize(AnalysisContext context) =>
        context.RegisterOperationAction(
            AnalyzeInvocationStatement,
            EnumProvider.OperationKind.InvocationExpression
        );

    private void AnalyzeInvocationStatement(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Operation is not IInvocationExpression invocation)
            return;

        if (invocation.TargetMethod.MethodKind != EnumProvider.MethodKind.BuiltInMethod ||
            !string.Equals(invocation.TargetMethod.Name, GetMethodName, StringComparison.Ordinal))
        {
            return;
        }

        // Skip unsupported single argument scenarios, like Record.Get(RecordId)
        if (invocation.Arguments.Length == 1 &&
            invocation.Arguments[0].Value is IConversionExpression { Operand.Type: { } type } &&
            type.GetTypeSymbol().GetNavTypeKindSafe() == EnumProvider.NavTypeKind.RecordId)
        {
            return;
        }

        if (invocation.GetReceiverTableType(ctx.ContainingSymbol, out _) is not ITableTypeSymbol table)
            return;

        // The SDK returns no primary key for a table that has no key and no field that could be one,
        // which is what a table looks like while it is being written.
        if (table.PrimaryKey is null)
            return;

        if (IsSingletonTable(table))
        {
            if (invocation.Arguments.Length == 0)
                return;

            if (invocation.Arguments.Length == 1 &&
                 invocation.Arguments[0].Value is IConversionExpression { Operand.ConstantValue: { HasValue: true } constant } &&
                constant.Value?.ToString() == "")
            {
                return;
            }
        }

        if (invocation.Arguments.Length != table.PrimaryKey.Fields.Length)
        {
            string expectedArgs = invocation.Arguments.Length < table.PrimaryKey.Fields.Length
                ? $"Insufficient arguments provided; expected {table.PrimaryKey.Fields.Length} arguments"
                : $"Too many arguments provided; expected {table.PrimaryKey.Fields.Length} arguments";

            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.RecordGetProcedureArguments,
                ctx.Operation.Syntax.GetLocation(),
                GetPrimaryKeySignature(table),
                table.Name,
                expectedArgs));

            return;
        }

        for (int i = 0; i < invocation.Arguments.Length; i++)
        {
            if (IsFieldBasedOptionAccess(invocation.Arguments[i]))
            {
                if (IsOptionMemberAccessOnMatchingPrimaryKeyField(invocation.Arguments[i], table.PrimaryKey.Fields[i], table))
                    continue;
            }
            else if (AreFieldCompatible(invocation.Arguments[i], table.PrimaryKey.Fields[i]))
            {
                continue;
            }

            var argumentType = invocation.Arguments[i].GetTypeSymbol();
#if NETSTANDARD2_1
            var fieldType = table.PrimaryKey.Fields[i].OriginalDefinition.GetTypeSymbol();
#else
            var fieldType = table.PrimaryKey.Fields[i].Type;
#endif

            string expectedArgs = $"Argument at position {i + 1} has an invalid type; expected '{fieldType}', found '{argumentType}'";

            ctx.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.RecordGetProcedureArguments,
                ctx.Operation.Syntax.GetLocation(),
                GetPrimaryKeySignature(table),
                table.Name,
                expectedArgs));
            return;
        }
    }

    private static bool AreFieldCompatible(IArgument argument, IFieldSymbol field)
    {
        var argumentType = argument.GetTypeSymbol();
#if NETSTANDARD2_1
        var fieldType = field.OriginalDefinition.GetTypeSymbol();
#else
        var fieldType = field.Type;
#endif
        if (argumentType is null || fieldType is null)
            return true;

        var argumentNavType = argumentType.GetNavTypeKindSafe();
        var fieldNavType = fieldType.GetNavTypeKindSafe();

        if (argumentNavType == EnumProvider.NavTypeKind.Enum && fieldNavType == EnumProvider.NavTypeKind.Enum)
            return argumentType.OriginalDefinition.Equals(fieldType.OriginalDefinition);

        if ((argumentNavType == fieldNavType && argumentType.Length <= fieldType.Length) ||
           argumentNavType == EnumProvider.NavTypeKind.None ||
           argumentNavType == EnumProvider.NavTypeKind.Joker)
        {
            return true;
        }

        if (ImplicitConversions.TryGetValue(argumentNavType, out var compatibleTypes) && !compatibleTypes.Contains(fieldNavType))
            return false;

        if (argumentType.HasLength && fieldType.HasLength &&
            argumentType.Length > fieldType.Length)
        {
            return false;
        }

        return true;
    }

    private static bool IsFieldBasedOptionAccess(IArgument argument)
    {
        if (argument.Value.UnwrapConversions() is not IOptionAccess { Instance: { } instance } ||
            instance.UnwrapConversions() is not IFieldAccess fieldAccess)
        {
            return false;
        }

#if NETSTANDARD2_1
        var fieldType = fieldAccess.FieldSymbol.OriginalDefinition.GetTypeSymbol();
#else
        var fieldType = fieldAccess.FieldSymbol.Type;
#endif

        if (fieldType is null)
            return false;

        return fieldType.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Option;
    }

    private static bool IsOptionMemberAccessOnMatchingPrimaryKeyField(IArgument argument, IFieldSymbol primaryKeyField, ITableTypeSymbol table)
    {
        if (argument.Value.UnwrapConversions() is not IOptionAccess { Instance: { } instance } ||
            instance.UnwrapConversions() is not IFieldAccess fieldAccess)
        {
            return false;
        }

        // Verify the field access is on the same table as the .Get() invocation
        if (fieldAccess.FieldSymbol.GetContainingObjectTypeSymbol() is not ITableTypeSymbol fieldTable ||
            !fieldTable.Equals(table))
        {
            return false;
        }

        return SemanticFacts.IsSameName(fieldAccess.FieldSymbol.Name, primaryKeyField.Name);
    }

    private static bool IsSingletonTable(ITableTypeSymbol table)
    {
        if (table.PrimaryKey.Fields.Length != 1)
            return false;

        var pkField = table.PrimaryKey.Fields[0];

#if NETSTANDARD2_1
        var fieldType = pkField.OriginalDefinition.GetTypeSymbol();
#else
        var fieldType = pkField.Type;
#endif

        if (fieldType is null)
            return false;

        return fieldType.GetNavTypeKindSafe() == EnumProvider.NavTypeKind.Code
            || SemanticFacts.IsSameName(pkField.Name, PrimaryKeyFieldName);
    }

    private static string GetPrimaryKeySignature(ITableTypeSymbol table) =>
        $"{GetMethodName}({string.Join(", ", table.PrimaryKey.Fields.Select(GetFieldDisplay))})";

    private static string GetFieldDisplay(IFieldSymbol field)
    {
        var name = field.Name.QuoteIdentifierIfNeededWithReflection();
#if NETSTANDARD2_1
        var fieldType = field.OriginalDefinition.GetTypeSymbol();
        var type = fieldType?.ToDisplayStringWithReflection() ?? string.Empty;
#else
        var type = field.Type?.ToDisplayString() ?? string.Empty;
#endif
        return $"{name}: {type}";
    }
}