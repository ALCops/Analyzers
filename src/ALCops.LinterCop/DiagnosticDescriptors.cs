using System.Globalization;
using ALCops.Common;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.LinterCop;

public static class DiagnosticDescriptors
{
    public static readonly DiagnosticDescriptor ApiPageCanonicalFieldNameGuide = new(
        id: DiagnosticIds.ApiPageCanonicalFieldNameGuide,
        title: LinterCopAnalyzers.ApiPageCanonicalFieldNameGuideMessageFormat,
        messageFormat: LinterCopAnalyzers.ApiPageCanonicalFieldNameGuideMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ApiPageCanonicalFieldNameGuideDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ApiPageCanonicalFieldNameGuide),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor AllowInCustomizationsRedundancy = new(
        id: DiagnosticIds.AllowInCustomizationsRedundancy,
        title: LinterCopAnalyzers.AllowInCustomizationsRedundancyMessageFormat,
        messageFormat: LinterCopAnalyzers.AllowInCustomizationsRedundancyMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.AllowInCustomizationsRedundancyDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.AllowInCustomizationsRedundancy),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ApplicationAreaRedundancy = new(
        id: DiagnosticIds.ApplicationAreaRedundancy,
        title: LinterCopAnalyzers.ApplicationAreaRedundancyMessageFormat,
        messageFormat: LinterCopAnalyzers.ApplicationAreaRedundancyMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ApplicationAreaRedundancyDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ApplicationAreaRedundancy),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor AppManifestRuntimeBehind = new(
        id: DiagnosticIds.AppManifestRuntimeBehind,
        title: LinterCopAnalyzers.AppManifestRuntimeBehindMessageFormat,
        messageFormat: LinterCopAnalyzers.AppManifestRuntimeBehindMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.AppManifestRuntimeBehindDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.AppManifestRuntimeBehind));

    public static readonly DiagnosticDescriptor BuiltInDateTimeMethod = new(
        id: DiagnosticIds.BuiltInDateTimeMethod,
        title: LinterCopAnalyzers.BuiltInDateTimeMethodMessageFormat,
        messageFormat: LinterCopAnalyzers.BuiltInDateTimeMethodMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.BuiltInDateTimeMethodDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.BuiltInDateTimeMethod),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor CognitiveComplexityMetric = new(
        id: DiagnosticIds.CognitiveComplexityMetric,
        title: LinterCopAnalyzers.CognitiveComplexityMetricMessageFormat,
        messageFormat: LinterCopAnalyzers.CognitiveComplexityMetricMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.CognitiveComplexityMetricDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CognitiveComplexityMetric),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor CognitiveComplexityIncrement = new(
        id: DiagnosticIds.CognitiveComplexityIncrement,
        title: LinterCopAnalyzers.CognitiveComplexityIncrementMessageFormat,
        messageFormat: LinterCopAnalyzers.CognitiveComplexityIncrementMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.CognitiveComplexityIncrementDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CognitiveComplexityIncrement),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor CognitiveComplexityThresholdExceeded = new(
        id: DiagnosticIds.CognitiveComplexityThresholdExceeded,
        title: LinterCopAnalyzers.CognitiveComplexityThresholdExceededTitle,
        messageFormat: LinterCopAnalyzers.CognitiveComplexityThresholdExceededMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.CognitiveComplexityThresholdExceededDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CognitiveComplexityThresholdExceeded),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor CyclomaticComplexityMetric = new(
        id: DiagnosticIds.CyclomaticComplexityMetric,
        title: LinterCopAnalyzers.CyclomaticComplexityMetricMessageFormat,
        messageFormat: LinterCopAnalyzers.CyclomaticComplexityMetricMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.CyclomaticComplexityMetricDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CyclomaticComplexityMetric),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor CyclomaticComplexityThresholdExceeded = new(
        id: DiagnosticIds.CyclomaticComplexityThresholdExceeded,
        title: LinterCopAnalyzers.CyclomaticComplexityThresholdExceededTitle,
        messageFormat: LinterCopAnalyzers.CyclomaticComplexityThresholdExceededMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.CyclomaticComplexityThresholdExceededDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CyclomaticComplexityThresholdExceeded),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor DataClassificationRedundancy = new(
        id: DiagnosticIds.DataClassificationRedundancy,
        title: LinterCopAnalyzers.DataClassificationRedundancyMessageFormat,
        messageFormat: LinterCopAnalyzers.DataClassificationRedundancyMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.DataClassificationRedundancyDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.DataClassificationRedundancy),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ErrorInvocationUsingTextConstant = new(
          id: DiagnosticIds.ErrorInvocationUsingTextConstant,
          title: LinterCopAnalyzers.ErrorInvocationUsingTextConstantMessageFormat,
          messageFormat: LinterCopAnalyzers.ErrorInvocationUsingTextConstantMessageFormat,
          category: Category.Design,
          defaultSeverity: DiagnosticSeverity.Warning,
          isEnabledByDefault: true,
          description: LinterCopAnalyzers.ErrorInvocationUsingTextConstantDescription,
          helpLinkUri: GetHelpUri(DiagnosticIds.ErrorInvocationUsingTextConstant),
          customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ExplicitlySetRunTrigger = new(
        id: DiagnosticIds.ExplicitlySetRunTrigger,
        title: LinterCopAnalyzers.ExplicitlySetRunTriggerMessageFormat,
        messageFormat: LinterCopAnalyzers.ExplicitlySetRunTriggerMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ExplicitlySetRunTriggerDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ExplicitlySetRunTrigger),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor IdentifiersInEventSubscribers = new(
        id: DiagnosticIds.IdentifiersInEventSubscribers,
        title: LinterCopAnalyzers.IdentifiersInEventSubscribersTitle,
        messageFormat: LinterCopAnalyzers.IdentifiersInEventSubscribersMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.IdentifiersInEventSubscribersDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.IdentifiersInEventSubscribers));

    public static readonly DiagnosticDescriptor InternalProcedureNotReferenced = new(
        id: DiagnosticIds.InternalProcedureNotReferenced,
        title: LinterCopAnalyzers.InternalProcedureNotReferencedTitle,
        messageFormat: LinterCopAnalyzers.InternalProcedureNotReferencedMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.InternalProcedureNotReferencedDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.InternalProcedureNotReferenced),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor InternalProcedureOnlyUsedInCurrentObject = new(
        id: DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject,
        title: LinterCopAnalyzers.InternalProcedureOnlyUsedInCurrentObjectTitle,
        messageFormat: LinterCopAnalyzers.InternalProcedureOnlyUsedInCurrentObjectMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.InternalProcedureOnlyUsedInCurrentObjectDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject),
        customTags: DiagnosticTags.SkipObsolete);
    public static readonly DiagnosticDescriptor InterfaceObjectNameGuide = new(
        id: DiagnosticIds.InterfaceObjectNameGuide,
        title: LinterCopAnalyzers.InterfaceObjectNameGuideTitle,
        messageFormat: LinterCopAnalyzers.InterfaceObjectNameGuideMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.InterfaceObjectNameGuideDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.InterfaceObjectNameGuide),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor MaintainabilityIndexMetric = new(
        id: DiagnosticIds.MaintainabilityIndexMetric,
        title: LinterCopAnalyzers.MaintainabilityIndexMetricTitle,
        messageFormat: LinterCopAnalyzers.MaintainabilityIndexMetricMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.MaintainabilityIndexMetricDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.MaintainabilityIndexMetric),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor MaintainabilityIndexThresholdExceeded = new(
        id: DiagnosticIds.MaintainabilityIndexThresholdExceeded,
        title: LinterCopAnalyzers.MaintainabilityIndexThresholdExceededTitle,
        messageFormat: LinterCopAnalyzers.MaintainabilityIndexThresholdExceededMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.MaintainabilityIndexThresholdExceededDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.MaintainabilityIndexThresholdExceeded),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor NamingPattern = new(
        id: DiagnosticIds.NamingPattern,
        title: LinterCopAnalyzers.NamingPatternTitle,
        messageFormat: LinterCopAnalyzers.NamingPatternMessageFormat,
        category: Category.Naming,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.NamingPatternDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.NamingPattern),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ObjectIdInDeclaration = new(
        id: DiagnosticIds.ObjectIdInDeclaration,
        title: LinterCopAnalyzers.ObjectIdInDeclarationTitle,
        messageFormat: LinterCopAnalyzers.ObjectIdInDeclarationMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ObjectIdInDeclarationDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ObjectIdInDeclaration),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ObjectIdInDeclarationWithoutCodeFix = new(
        id: DiagnosticIds.ObjectIdInDeclaration,
        title: LinterCopAnalyzers.ObjectIdInDeclarationTitle,
        messageFormat: LinterCopAnalyzers.ObjectIdInDeclarationFormatWithoutCodeFix,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ObjectIdInDeclarationDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ObjectIdInDeclaration),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor OptionTypeShouldBeEnum = new(
        id: DiagnosticIds.OptionTypeShouldBeEnum,
        title: LinterCopAnalyzers.OptionTypeShouldBeEnumTitle,
        messageFormat: LinterCopAnalyzers.OptionTypeShouldBeEnumMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.OptionTypeShouldBeEnumDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.OptionTypeShouldBeEnum),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor PageStyleStringLiteral = new(
        id: DiagnosticIds.PageStyleStringLiteral,
        title: LinterCopAnalyzers.PageStyleStringLiteralTitle,
        messageFormat: LinterCopAnalyzers.PageStyleStringLiteralMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.PageStyleStringLiteralDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.PageStyleStringLiteral),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor RecordInstanceIsolationLevel = new(
        id: DiagnosticIds.RecordInstanceIsolationLevel,
        title: LinterCopAnalyzers.RecordInstanceIsolationLevelTitle,
        messageFormat: LinterCopAnalyzers.RecordInstanceIsolationLevelMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.RecordInstanceIsolationLevelDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.RecordInstanceIsolationLevel),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor TranslatableTextShouldBeTranslated = new(
        id: DiagnosticIds.TranslatableTextShouldBeTranslated,
        title: LinterCopAnalyzers.TranslatableTextShouldBeTranslatedTitle,
        messageFormat: LinterCopAnalyzers.TranslatableTextShouldBeTranslatedMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.TranslatableTextShouldBeTranslatedDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.TranslatableTextShouldBeTranslated));

    public static readonly DiagnosticDescriptor UseIsEmptyMethodInsteadOfCount = new(
        id: DiagnosticIds.UseIsEmptyMethodInsteadOfCount,
        title: LinterCopAnalyzers.UseIsEmptyMethodInsteadOfCountTitle,
        messageFormat: LinterCopAnalyzers.UseIsEmptyMethodInsteadOfCountMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.UseIsEmptyMethodInsteadOfCountDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UseIsEmptyMethodInsteadOfCount),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor UseQueryOrFindWithNextInsteadOfCount = new(
        id: DiagnosticIds.UseQueryOrFindWithNextInsteadOfCount,
        title: LinterCopAnalyzers.UseQueryOrFindWithNextInsteadOfCountTitle,
        messageFormat: LinterCopAnalyzers.UseQueryOrFindWithNextInsteadOfCountMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.UseQueryOrFindWithNextInsteadOfCountDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UseQueryOrFindWithNextInsteadOfCount),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor UnnecessaryRecordParameterInMethodCall = new(
        id: DiagnosticIds.UnnecessaryRecordParameterInMethodCall,
        title: LinterCopAnalyzers.UnnecessaryRecordParameterInMethodCallTitle,
        messageFormat: LinterCopAnalyzers.UnnecessaryRecordParameterInMethodCallMessageFormat,
        category: Category.Usage,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.UnnecessaryRecordParameterInMethodCallDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UnnecessaryRecordParameterInMethodCall),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor EventSubscriberNamingPattern = new(
        id: DiagnosticIds.EventSubscriberNamingPattern,
        title: LinterCopAnalyzers.EventSubscriberNamingPatternTitle,
        messageFormat: LinterCopAnalyzers.EventSubscriberNamingPatternMessageFormat,
        category: Category.Naming,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.EventSubscriberNamingPatternDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.EventSubscriberNamingPattern),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor ParameterNotReferenced = new(
        id: DiagnosticIds.ParameterNotReferenced,
        title: LinterCopAnalyzers.ParameterNotReferencedTitle,
        messageFormat: LinterCopAnalyzers.ParameterNotReferencedMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.ParameterNotReferencedDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.ParameterNotReferenced),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor EventSubscriberParameterNotReferenced = new(
        id: DiagnosticIds.EventSubscriberParameterNotReferenced,
        title: LinterCopAnalyzers.EventSubscriberParameterNotReferencedTitle,
        messageFormat: LinterCopAnalyzers.EventSubscriberParameterNotReferencedMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.EventSubscriberParameterNotReferencedDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.EventSubscriberParameterNotReferenced),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor MixedExitAndNamedReturnAssignment = new(
        id: DiagnosticIds.MixedExitAndNamedReturnAssignment,
        title: LinterCopAnalyzers.MixedExitAndNamedReturnAssignmentTitle,
        messageFormat: LinterCopAnalyzers.MixedExitAndNamedReturnAssignmentMessageFormat,
        category: Category.Usage,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: LinterCopAnalyzers.MixedExitAndNamedReturnAssignmentDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.MixedExitAndNamedReturnAssignment),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor UseSecretTextForSensitiveText = new(
        id: DiagnosticIds.UseSecretTextForSensitiveText,
        title: LinterCopAnalyzers.UseSecretTextForSensitiveTextTitle,
        messageFormat: LinterCopAnalyzers.UseSecretTextForSensitiveTextMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.UseSecretTextForSensitiveTextDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UseSecretTextForSensitiveText),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor AnalyzerException = new(
        id: DiagnosticIds.AnalyzerException,
        title: LinterCopAnalyzers.AnalyzerExceptionTitle,
        messageFormat: LinterCopAnalyzers.AnalyzerExceptionMessageFormat,
        category: Category.Internal,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: LinterCopAnalyzers.AnalyzerExceptionDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.AnalyzerException));

    public static string GetHelpUri(string identifier)
    {
        return string.Format(CultureInfo.InvariantCulture, "https://alcops.dev/docs/analyzers/lintercop/{0}/", identifier.ToLowerInvariant());
    }

    /// <summary>
    /// Categories used to group diagnostics. These follow Roslyn conventions, 
    /// and make it easy to filter diagnostics in rulesets or suppressions.
    /// </summary>
    internal static class Category
    {
        /// <summary>
        /// Design issues: application-level or object-level correctness problems.
        /// Example: FlowFields should not be editable, incorrect usage of Confirm Management.
        /// </summary>
        public const string Design = "Design";

        /// <summary>
        /// Naming issues: enforce naming conventions for fields, methods, enums, etc.
        /// Example: Boolean-returning procedures must start with 'Is', 'Has', 'Can'.
        /// </summary>
        public const string Naming = "Naming";

        /// <summary>
        /// Style issues: coding style, formatting, and readability conventions.
        /// Example: Require parentheses in complex expressions, disallow 'with' statements.
        /// </summary>
        public const string Style = "Style";

        /// <summary>
        /// Usage issues: incorrect or discouraged use of AL language constructs.
        /// Example: Calling MODIFY/INSERT/DELETE without TRUE for RunTrigger.
        /// </summary>
        public const string Usage = "Usage";

        /// <summary>
        /// Performance issues: rules that help improve runtime efficiency or avoid unnecessary resource usage.
        /// Example: Avoid 'FindSet' without 'while', prefer 'SetRange' over 'SetFilter' when applicable.
        /// </summary>
        public const string Performance = "Performance";

        /// <summary>
        /// Security issues: rules related to exposure, permissions, or unsafe practices.
        /// Example: Avoid exposing internal APIs, hard-coded credentials, or missing permission checks.
        /// </summary>
        public const string Security = "Security";

        /// <summary>
        /// Internal issues: failures inside ALCops analyzers themselves
        /// (for example an unhandled exception in a rule), not problems in user code.
        /// </summary>
        public const string Internal = "Internal";
    }
}