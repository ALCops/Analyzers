using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Semantics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.PlatformCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class UseValidateForFieldAssignment : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.UseValidateForFieldAssignment
        );

    // Compound assignments (+=, -=, ...) bind as plain assignment statements, so this covers them too.
    public override void Initialize(AnalysisContext context) =>
        context.RegisterOperationAction(
            AnalyzeAssignmentOperation,
            EnumProvider.OperationKind.AssignmentStatement
        );

    private static void AnalyzeAssignmentOperation(OperationAnalysisContext ctx)
    {
        if (ctx.IsObsolete())
            return;

        if (ctx.Operation is not IAssignmentStatement assignment)
            return;

        // An index write (Rec."My Field"[1] := 'A') binds as a text index access that wraps the field access.
        var target = assignment.Target is ITextIndexAccess textIndexAccess
            ? textIndexAccess.TextExpression
            : assignment.Target;

        if (target is not IFieldAccess fieldAccess)
            return;

        // A bare field in a table or table extension has no instance. Writing it, whole or by index, is
        // deliberately not reported; the rule doc states the limitation.
        if (fieldAccess.Instance?.Type is not IRecordTypeSymbol recordType)
            return;

        // Fire only on Normal and inherently-temporary tables (TableType = Temporary).
        // Externally-backed types (CRM/CDS/ExternalSQL/Exchange/MicrosoftGraph) sync from an
        // external source their OnValidate can't see, so Validate() would mislead.
        // Unresolved table -> stay silent.
        var tableType = recordType.BaseTable?.TableType;
        if (tableType != EnumProvider.TableTypeKind.Temporary)
        {
            // Only a 'temporary' variable of a *persisted* table is exempt:
            // it is a real table used as a scratch buffer whose OnValidate may have unwanted
            // side effects. On an inherently-temporary table the keyword is redundant, so the
            // table type decides regardless of the keyword.
            if (recordType.Temporary)
                return;

            if (tableType != EnumProvider.TableTypeKind.Normal)
                return;
        }

        if (IsAssignmentToOwnValidateField(ctx, fieldAccess))
            return;

        var location = fieldAccess.Syntax?.GetIdentifierNameSyntax()?.GetLocation()
                       ?? fieldAccess.Syntax?.GetLocation();

        if (location is null)
            return;

        ctx.ReportDiagnostic(
            Diagnostic.Create(
                DiagnosticDescriptors.UseValidateForFieldAssignment,
                location,
                fieldAccess.FieldSymbol.Name));
    }

    private static readonly string[] ValidateTriggerNames =
    {
        "OnValidate",
        "OnBeforeValidate",
        "OnAfterValidate"
    };

    // Assigning a field to the current record (Rec/self) inside that same field's own
    // OnValidate / OnBeforeValidate / OnAfterValidate trigger is by design (default
    // values, value transformation such as rounding) and cannot use Validate().
    private static bool IsAssignmentToOwnValidateField(OperationAnalysisContext ctx, IFieldAccess fieldAccess)
    {
        var syntax = fieldAccess.Syntax;
        if (syntax is null)
            return false;

        var trigger = syntax.FirstAncestorOrSelf<TriggerDeclarationSyntax>();
        if (trigger is null)
            return false;

        if (!IsValidateTrigger(trigger))
            return false;

        if (!IsCurrentRecordInstance(fieldAccess.Instance))
            return false;

        return GetTriggerOwnerFieldName(ctx) is { } ownerFieldName
            && SemanticFacts.IsSameName(fieldAccess.FieldSymbol.Name, ownerFieldName);
    }

    private static bool IsValidateTrigger(TriggerDeclarationSyntax trigger)
    {
        var name = trigger.Name?.Identifier.ValueText;
        if (name is null)
            return false;

        foreach (var validateName in ValidateTriggerNames)
        {
            if (SemanticFacts.IsSameName(name, validateName))
                return true;
        }

        return false;
    }

    // The current record is referenced as 'this'/self, or through the synthesized 'Rec' global variable (including a page's implicit-with
    // bare reference). 'xRec' (the before-image) and any user-declared record variable, also one named
    // 'Rec', are different records and must keep firing.
    private static bool IsCurrentRecordInstance(IOperation? instance)
    {
        if (instance is null)
            return false;

        // 'this'/self reference (AL 14.0+). Detected via the OperationKind enum, NOT the
        // IInstanceReferenceOperation type: that type (and SyntaxKind.ThisExpression) is absent
        // from the netstandard2.1 compile floor (AL 12.0.13, predating the Fall 2024 'this'
        // feature). Referencing it would force an #if guard that silently drops 'this' detection
        // on the netstandard2.1 binary that serves AL 14.0-15.2. The enum resolves to default on
        // SDKs without the member (where no 'this' code can exist anyway).
        var thisReferenceKind = EnumProvider.OperationKind.ThisReference;
        if (thisReferenceKind != default && instance.Kind == thisReferenceKind)
            return true;

        // Current record global 'Rec'. 'Rec' and 'xRec' are reserved AL keywords the compiler
        // synthesizes by these exact names (TableObjectMembers/PageObjectMembers), sharing the
        // same record type, so the name is the only public, stable discriminator between the
        // current record and the 'xRec' before-image (the distinguishing IsThis/HasImplicitWith
        // flags live on the internal SynthesizedGlobalVariableSymbol and are not publicly reachable).
        var symbol = instance.GetSymbolSafe();
        return symbol is { IsSynthesized: true }
               && SemanticFacts.IsSameName(symbol.Name, "Rec");
    }

    // The owner of the trigger is a table field, or a page control that shows a field of the page's own record (a control
    // over another record does not validate that record). For OnBeforeValidate/OnAfterValidate the trigger sits in a
    // modify block that names the base field or control.
    private static string? GetTriggerOwnerFieldName(OperationAnalysisContext ctx)
    {
        var owner = ctx.ContainingSymbol?.ContainingSymbol;
        SemanticModel? semanticModel = null;

        return (owner?.GetModifiedSymbol() ?? owner) switch
        {
            IFieldSymbol field => field.Name,
            IControlSymbol control => control.GetSourceRecordFieldName(ctx.Compilation, ref semanticModel, ctx.CancellationToken),
            _ => null
        };
    }
}
