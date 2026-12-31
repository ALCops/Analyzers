using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.LinterCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class UnnecessaryRecordParameterInMethodCall : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.UnnecessaryRecordParameterInMethodCall);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterOperationAction(
            AnalyzeInvocation,
            EnumProvider.OperationKind.InvocationExpression);

    private void AnalyzeInvocation(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete() || ctx.Operation is not IInvocationExpression invocation)
            return;

        if (invocation.Arguments.IsEmpty)
            return;

        if (invocation.TargetMethod.IsEvent)
            return;

        // `this.MyProcedure(...)` calls a procedure of the containing object, like the bare call.
        if (invocation.Instance is not null && !IsThisReference(invocation.Instance))
        {
            AnalyzeExternalCall(ctx, invocation);
            return;
        }

        AnalyzeInternalCall(ctx, invocation);
    }

    /// <summary>
    /// Handles the case where a method is called on a record variable using dot-notation:
    /// <c>MyRecord.MyProcedure(MyRecord)</c>
    /// </summary>
    private static void AnalyzeExternalCall(OperationAnalysisContext ctx, IInvocationExpression invocation)
    {
        if (invocation.Instance!.Type?.NavTypeKind != EnumProvider.NavTypeKind.Record)
            return;

        if (!IsInCurrentModule(ctx, invocation.TargetMethod))
            return;

        if (invocation.TargetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod)
            return;

        var instanceSymbol = ResolveSymbol(invocation.Instance);
        if (instanceSymbol is null)
            return;

        var isCalledOnCurrentRecord = IsCurrentRecord(invocation.Instance);

        foreach (var argument in invocation.Arguments)
        {
            var argumentValue = argument.Value.UnwrapConversions();

            if ((ResolveSymbol(argumentValue) is { } argumentSymbol && instanceSymbol.Equals(argumentSymbol))
                || (isCalledOnCurrentRecord && IsCurrentRecord(argumentValue)))
            {
                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.UnnecessaryRecordParameterInMethodCall,
                    argument.Syntax.GetLocation(),
                    IsThisReference(argumentValue) ? "this" : instanceSymbol.Name));
            }
        }
    }

    /// <summary>
    /// Handles the case where a method is called inside a table, page, or their extensions
    /// and the current record is passed as an argument:
    /// <c>MyProcedure(Rec)</c>, <c>this.MyProcedure(Rec)</c>, or <c>MyProcedure(this)</c> in a table.
    /// For pages and page extensions, only local methods are flagged. Public/internal methods
    /// that accept the source record are considered intentional API design for decoupling.
    /// For tables and table extensions, all methods are flagged because the table IS the record.
    /// </summary>
    private static void AnalyzeInternalCall(OperationAnalysisContext ctx, IInvocationExpression invocation)
    {
        var containingObject = invocation.Syntax.GetContainingObjectSyntax();

        if (!IsRecordOwningObject(containingObject))
            return;

        if (IsPageObject(containingObject) && !invocation.TargetMethod.IsLocal)
            return;

        if (!IsInCurrentModule(ctx, invocation.TargetMethod))
            return;

        if (invocation.TargetMethod.MethodKind == EnumProvider.MethodKind.BuiltInMethod)
            return;

        foreach (var argument in invocation.Arguments)
        {
            var argumentValue = argument.Value.UnwrapConversions();

            if (IsCurrentRecord(argumentValue))
            {
                ctx.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.UnnecessaryRecordParameterInMethodCall,
                    argument.Syntax.GetLocation(),
                    IsThisReference(argumentValue) ? "this" : "Rec"));
            }
        }
    }

    /// <summary>
    /// Resolves the symbol an operand refers to. The SDK's symbol lookup has no case for an xmlport
    /// table element, so its node symbol is read from the operation itself.
    /// </summary>
    private static ISymbol? ResolveSymbol(IOperation operation) =>
        operation is IXmlPortNodeAccess xmlPortNodeAccess
            ? xmlPortNodeAccess.XmlPortNodeSymbol
            : operation.GetSymbolSafe();

    /// <summary>
    /// Checks whether the operand is the current record of the containing object: the synthesized global
    /// <c>Rec</c>, or <c>this</c> in a table or table extension. Elsewhere <c>this</c> is the object itself
    /// and has no record type. <c>xRec</c> is synthesized too, hence the name check.
    /// </summary>
    private static bool IsCurrentRecord(IOperation operation)
    {
        if (IsThisReference(operation))
            return operation.Type?.NavTypeKind == EnumProvider.NavTypeKind.Record;

        return operation.GetSymbolSafe() is { IsSynthesized: true } symbol
            && symbol.Kind == EnumProvider.SymbolKind.GlobalVariable
            && SemanticFacts.IsSameName(symbol.Name, "Rec");
    }

    /// <summary>
    /// Checks for the <c>this</c> keyword. The kind resolves to <c>default</c> on SDKs that predate it.
    /// </summary>
    private static bool IsThisReference(IOperation operation)
    {
        var thisReferenceKind = EnumProvider.OperationKind.ThisReference;
        return thisReferenceKind != default && operation.Kind == thisReferenceKind;
    }

    /// <summary>
    /// Checks whether the syntax node is a table, page, or one of their extensions
    /// (objects that have an implicit <c>Rec</c> variable).
    /// </summary>
    private static bool IsRecordOwningObject(SyntaxNode? containingObject) =>
        containingObject is TableSyntax
            or PageSyntax
            or TableExtensionSyntax
            or PageExtensionSyntax;

    /// <summary>
    /// Checks whether the syntax node is a page or page extension.
    /// Used to apply the local-only restriction for page objects.
    /// </summary>
    private static bool IsPageObject(SyntaxNode? containingObject) =>
        containingObject is PageSyntax or PageExtensionSyntax;

    /// <summary>
    /// Ensures the target method is defined in the current module (the developer's own app).
    /// Methods from dependencies or the platform cannot be refactored, so flagging
    /// calls to them is not actionable.
    /// </summary>
    private static bool IsInCurrentModule(OperationAnalysisContext ctx, IMethodSymbol targetMethod)
    {
        var currentModule = ctx.ContainingSymbol.ContainingModule;
        var targetModule = targetMethod.ContainingModule;

        if (currentModule is null || targetModule is null)
            return false;

        return currentModule == targetModule;
    }
}
