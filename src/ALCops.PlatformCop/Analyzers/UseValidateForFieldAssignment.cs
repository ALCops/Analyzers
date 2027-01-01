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

        // A bare field in a table or table extension has no instance. Assigning the whole field that way is
        // deliberately not reported; the rule doc states the limitation. An index write is reported in every form.
        if (fieldAccess.Instance is null && ReferenceEquals(target, assignment.Target))
            return;

        // Fire only on Normal and inherently-temporary tables (TableType = Temporary).
        // Externally-backed types (CRM/CDS/ExternalSQL/Exchange/MicrosoftGraph) sync from an
        // external source their OnValidate can't see, so Validate() would mislead.
        // Unresolved table -> stay silent.
        var tableType = fieldAccess.GetReceiverTableType(ctx.ContainingSymbol, out var recordType)?.TableType;
        if (tableType != EnumProvider.TableTypeKind.Temporary)
        {
            // Only a 'temporary' variable of a *persisted* table is exempt:
            // it is a real table used as a scratch buffer whose OnValidate may have unwanted
            // side effects. On an inherently-temporary table the keyword is redundant, so the
            // table type decides regardless of the keyword. A bare field in a table has
            // no record type; it belongs to the table itself, which is never a 'temporary' variable.
            if (recordType is { Temporary: true })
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

        var ownerField = ResolveTriggerOwnerField(ctx);
        if (ownerField is null)
            return false;

        return fieldAccess.FieldSymbol.Name.IsSameName(ownerField.Name);
    }

    private static bool IsValidateTrigger(TriggerDeclarationSyntax trigger)
    {
        var name = trigger.Name?.Identifier.ValueText;
        if (name is null)
            return false;

        foreach (var validateName in ValidateTriggerNames)
        {
            if (string.Equals(name, validateName, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    // The current record is referenced as a bare field in a table or table extension (no instance),
    // as 'this'/self, or through the synthesized 'Rec' global variable (including a page's implicit-with
    // bare reference). 'xRec' (the before-image) and any user-declared record variable, also one named
    // 'Rec', are different records and must keep firing.
    private static bool IsCurrentRecordInstance(IOperation? instance)
    {
        if (instance is null)
            return true;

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

    // The trigger symbol's containing symbol is the field (table/table extension) or the
    // control (page/page extension) that owns the trigger. For a control, the owner field
    // is the table field bound to its source expression, when that is a field of the page's own record. For OnBeforeValidate/OnAfterValidate
    // the owner is a change-modify symbol whose modified base field/control is exposed via
    // an internal 'Target' property.
    private static IFieldSymbol? ResolveTriggerOwnerField(OperationAnalysisContext ctx)
        => ResolveOwnerField(ctx, ctx.ContainingSymbol?.ContainingSymbol);

    // Name of the internal 'SourceChangeModifySymbol.Target' property. It is not exposed on
    // the public IChangeSymbol interface (which only surfaces ChangeKind and Type), so the
    // modified base field/control can only be reached via reflection.
    private const string ChangeModifyTargetPropertyName = "Target";

    private static IFieldSymbol? ResolveOwnerField(OperationAnalysisContext ctx, ISymbol? owner)
    {
        switch (owner)
        {
            case null:
                return null;
            case IFieldSymbol field:
                return field;
            case IControlSymbol control:
                return ShowsOtherRecord(ctx, control) ? null : control.RelatedFieldSymbol;
        }

        // modify(field)/modify(control) in extensions: the owner is a change-modify symbol
        // (SymbolKind.Change) whose modified base symbol is exposed via the internal 'Target'.
        if (owner.Kind != EnumProvider.SymbolKind.Change)
            return null;

        var target = owner.GetPropertyIfExists<ISymbol>(ChangeModifyTargetPropertyName);
        if (target is not null && !ReferenceEquals(target, owner))
            return ResolveOwnerField(ctx, target);

        return null;
    }

    // RelatedFieldSymbol is also set for a control bound to a field of a record variable; such a control does not
    // validate the page's own record. A control of another compilation cannot be bound here and counts as the
    // page's own, because that is what nearly every control modified by a page extension shows.
    private static bool ShowsOtherRecord(OperationAnalysisContext ctx, IControlSymbol control)
    {
        var syntax = control.DeclaringSyntaxReference?.GetSyntax(ctx.CancellationToken);
        if (syntax is null || !ctx.Compilation.ContainsSyntaxTree(syntax.SyntaxTree))
            return false;

        SemanticModel? semanticModel = null;
        return !control.IsSourceRecordField(ctx.Compilation, ref semanticModel, ctx.CancellationToken);
    }
}
