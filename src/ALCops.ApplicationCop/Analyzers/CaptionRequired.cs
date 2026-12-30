using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Symbols;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class CaptionRequired : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(
            DiagnosticDescriptors.CaptionRequired);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterSymbolAction(
            CheckForMissingCaptions,
            EnumProvider.SymbolKind.Page,
            EnumProvider.SymbolKind.Query,
            EnumProvider.SymbolKind.Table,
            EnumProvider.SymbolKind.Field,
            EnumProvider.SymbolKind.Action,
            EnumProvider.SymbolKind.EnumValue,
            EnumProvider.SymbolKind.Control,
            EnumProvider.SymbolKind.PermissionSet,
            EnumProvider.SymbolKind.AnalysisView
        );

    private void CheckForMissingCaptions(SymbolAnalysisContext context)
    {
        if (context.IsObsolete())
            return;

        if (IsInApiPage(context))
            return;

        if (context.Symbol.Kind == EnumProvider.SymbolKind.Control)
        {
            var Control = (IControlSymbol)context.Symbol;
            switch (Control.ControlKind)
            {
                case var _ when Control.ControlKind == EnumProvider.ControlKind.Field:
                    // The Caption property is ignored by the runtime for field controls on HeadlinePart pages;
                    // only Expression, Visible, ApplicationArea, Drilldown and DrillDownPageID apply there.
                    // https://learn.microsoft.com/en-us/dynamics365/business-central/dev-itpro/developer/devenv-create-role-center-headline#in-development
                    if (IsInHeadlinePartPage(context))
                        break;

                    if (CaptionIsMissing(context.Symbol, context))
                    {
                        if (Control.RelatedFieldSymbol is not null)
                        {
                            if (CaptionIsMissing(Control.RelatedFieldSymbol, context))
                                RaiseDiagnostic(context);
                        }
                        else
                        {
                            RaiseDiagnostic(context);
                        }
                    }

                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.Area:
                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.Grid:
                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.Repeater:
                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.Part:
                    if (CaptionIsMissing(context.Symbol, context))
                    {
                        if (Control.RelatedPartSymbol is not null)
                        {
                            if (CaptionIsMissing(Control.RelatedPartSymbol, context))
                                RaiseDiagnostic(context);
                        }
                    }

                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.UserControl:
                    break;

                case var _ when Control.ControlKind == EnumProvider.ControlKind.SystemPart:
                    break;

                default:
                    if (CaptionIsMissing(context.Symbol, context))
                        RaiseDiagnostic(context);
                    break;
            }
        }
        else if (context.Symbol is IActionSymbol actionSymbol)
        {
            switch (actionSymbol.ActionKind)
            {
                case var _ when actionSymbol.ActionKind == EnumProvider.ActionKind.Action:
                    if (CaptionIsMissing(context.Symbol, context) && !InheritsCaptionFromRunObject(actionSymbol, context))
                        RaiseDiagnostic(context);
                    break;

                case var _ when actionSymbol.ActionKind == EnumProvider.ActionKind.Group:
                    if (context.Symbol.GetEnumPropertyValue<ShowAsKind>(EnumProvider.PropertyKind.ShowAs) == EnumProvider.ShowAsKind.SplitButton)
                    {
                        // There is one specifc case where a Caption is needed on a Group where the property ShowAs is set to SplitButton
                        // A) The group is inside a Promoted Area
                        // B) Has one or more actionrefs
                        // C) One of the actions of the actionsrefs has Scope set to Repeater

                        if (context.Symbol.ContainingSymbol is not IActionSymbol containingSymbol)
                            return;

                        if (containingSymbol.ActionKind != EnumProvider.ActionKind.Area)
                            break;

                        if (!SemanticFacts.IsSameName(context.Symbol.ContainingSymbol.Name, "Promoted"))
                            break;

                        if (!actionSymbol.Actions.Where(a => a.ActionKind == EnumProvider.ActionKind.ActionRef)
                                                 .Where(a => a.Target?.GetEnumPropertyValueOrDefault<PageActionScopeKind>(EnumProvider.PropertyKind.Scope) == EnumProvider.PageActionScopeKind.Repeater)
                                                 .Any())
                        {
                            break;
                        }

                        if (CaptionIsMissing(context.Symbol, context))
                            RaiseDiagnostic(context);
                        break;
                    }
                    else
                    {
                        if (CaptionIsMissing(context.Symbol, context))
                            RaiseDiagnostic(context);
                        break;
                    }
            }
        }
        else if (context.Symbol.Kind == EnumProvider.SymbolKind.EnumValue)
        {
            IEnumValueSymbol enumValueSymbol = (IEnumValueSymbol)context.Symbol;
            if (enumValueSymbol.Name != "" && CaptionIsMissing(context.Symbol, context))
                RaiseDiagnostic(context);
        }
        else if (context.Symbol.Kind == EnumProvider.SymbolKind.Page)
        {
            if (CaptionIsMissing(context.Symbol, context))
                RaiseDiagnostic(context);
        }
        else if (context.Symbol.Kind == EnumProvider.SymbolKind.PermissionSet)
        {
            IPropertySymbol? assignableProperty = context.Symbol.GetProperty(EnumProvider.PropertyKind.Assignable);
            if (assignableProperty is null || (bool)assignableProperty.Value)
            {
                if (CaptionIsMissing(context.Symbol, context))
                    RaiseDiagnostic(context);
            }
        }
        else if (context.Symbol.Kind == EnumProvider.SymbolKind.AnalysisView)
        {
            if (CaptionIsMissing(context.Symbol, context))
                RaiseDiagnostic(context);
        }
        else
        {
            if (CaptionIsMissing(context.Symbol, context))
                RaiseDiagnostic(context);
        }
    }

    private static bool CaptionIsMissing(ISymbol Symbol, SymbolAnalysisContext context)
    {
        if (Symbol.ContainingType?.Kind == EnumProvider.SymbolKind.Table)
        {
            if (((ITableTypeSymbol)Symbol.ContainingType).Id >= 2000000000)
                return false;

            if (((IFieldSymbol)Symbol).Id >= 2000000000)
                return false;
        }

        if (Symbol is IActionSymbol action && action.IsPredefinedPromotedCategoryGroup())
            return false;

        if (Symbol.GetBooleanPropertyValue(EnumProvider.PropertyKind.ShowCaption) != false)
        {
            if (Symbol.GetProperty(EnumProvider.PropertyKind.Caption) is null && Symbol.GetProperty(EnumProvider.PropertyKind.CaptionClass) is null && Symbol.GetProperty(EnumProvider.PropertyKind.CaptionML) is null)
                return true;
        }

        return false;
    }

    // From runtime 15.0 the client shows the Caption of the page or report RunObject target for an action
    // without its own. The target's obsolete state does not change that.
    private static bool InheritsCaptionFromRunObject(IActionSymbol action, SymbolAnalysisContext context)
    {
        if (!VersionChecker.IsSupported(action, VersionProvider.VersionCompatibility.Spring2025OrGreater))
            return false;

        // With the GenerateCaptions or AllTranslationItems feature the compiler also emits a Caption generated
        // from the action's name, so the inherited caption is not certain to be the one shown.
        var compilerFeatures = context.Compilation.Options.CompilerFeatures;
        if (compilerFeatures.ShouldGenerateCaption() || compilerFeatures.ShouldGenerateAllTranslationItems())
            return false;

        var target = action.GetProperty(EnumProvider.PropertyKind.RunObject)?.Value as IApplicationObjectTypeSymbol;
        return target is (IPageTypeSymbol or IReportTypeSymbol) &&
            (target.GetProperty(EnumProvider.PropertyKind.Caption) is not null || target.GetProperty(EnumProvider.PropertyKind.CaptionML) is not null);
    }

    private static bool IsInApiPage(SymbolAnalysisContext context)
    {
        if (context.Symbol.Kind == EnumProvider.SymbolKind.Page)
            return ((IPageTypeSymbol)context.Symbol).PageType == EnumProvider.PageTypeKind.API;

        var containingObject = context.Symbol.GetContainingObjectTypeSymbol();
        if (containingObject is null || containingObject.GetTypeSymbol().GetNavTypeKindSafe() != EnumProvider.NavTypeKind.Page)
            return false;

        return ((IPageTypeSymbol)containingObject).PageType == EnumProvider.PageTypeKind.API;
    }

    private static bool IsInHeadlinePartPage(SymbolAnalysisContext context)
    {
        IPageBaseTypeSymbol? pageBase = context.Symbol.GetContainingObjectTypeSymbol() switch
        {
            IPageTypeSymbol page => page,
            IApplicationObjectExtensionTypeSymbol ext => ext.Target?.OriginalDefinition as IPageBaseTypeSymbol,
            _ => null
        };

        return pageBase?.PageType == EnumProvider.PageTypeKind.HeadlinePart;
    }

    private static void RaiseDiagnostic(SymbolAnalysisContext context)
    {
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.CaptionRequired,
            context.Symbol.GetLocation()));
    }
}