using System.Globalization;
using ALCops.Common;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.FormattingCop;

public static class DiagnosticDescriptors
{

    public static readonly DiagnosticDescriptor CasingMismatch = new(
        id: DiagnosticIds.CasingMismatch,
        title: FormattingCopAnalyzers.CasingMismatchTitle,
        messageFormat: FormattingCopAnalyzers.CasingMismatchMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.CasingMismatchDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.CasingMismatch));

    public static readonly DiagnosticDescriptor SemicolonAfterMethodOrTriggerDeclaration = new(
        id: DiagnosticIds.SemicolonAfterMethodOrTriggerDeclaration,
        title: FormattingCopAnalyzers.SemicolonAfterMethodOrTriggerDeclarationTitle,
        messageFormat: FormattingCopAnalyzers.SemicolonAfterMethodOrTriggerDeclarationMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.SemicolonAfterMethodOrTriggerDeclarationDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.SemicolonAfterMethodOrTriggerDeclaration),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor UseParenthesisForFunctionCall = new(
        id: DiagnosticIds.UseParenthesisForFunctionCall,
        title: FormattingCopAnalyzers.UseParenthesisForFunctionCallTitle,
        messageFormat: FormattingCopAnalyzers.UseParenthesisForFunctionCallMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.UseParenthesisForFunctionCallDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UseParenthesisForFunctionCall));

    public static readonly DiagnosticDescriptor UseParenthesisForMethodAssignment = new(
        id: DiagnosticIds.UseParenthesisForMethodAssignment,
        title: FormattingCopAnalyzers.UseParenthesisForMethodAssignmentTitle,
        messageFormat: FormattingCopAnalyzers.UseParenthesisForMethodAssignmentMessageFormat,
        category: Category.Design,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.UseParenthesisForMethodAssignmentDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.UseParenthesisForMethodAssignment),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor PermissionDeclarationOrder = new(
        id: DiagnosticIds.PermissionDeclarationOrder,
        title: FormattingCopAnalyzers.PermissionDeclarationOrderTitle,
        messageFormat: FormattingCopAnalyzers.PermissionDeclarationOrderMessageFormat,
        category: Category.Style,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.PermissionDeclarationOrderDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.PermissionDeclarationOrder));

    public static readonly DiagnosticDescriptor PermissionValuesShouldBeLowercase = new(
        id: DiagnosticIds.PermissionValuesShouldBeLowercase,
        title: FormattingCopAnalyzers.PermissionValuesShouldBeLowercaseTitle,
        messageFormat: FormattingCopAnalyzers.PermissionValuesShouldBeLowercaseMessageFormat,
        category: Category.Style,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.PermissionValuesShouldBeLowercaseDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.PermissionValuesShouldBeLowercase),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor KeywordShouldEndLine = new(
        id: DiagnosticIds.KeywordShouldEndLine,
        title: FormattingCopAnalyzers.KeywordShouldEndLineTitle,
        messageFormat: FormattingCopAnalyzers.KeywordShouldEndLineMessageFormat,
        category: Category.Style,
        defaultSeverity: DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.KeywordShouldEndLineDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.KeywordShouldEndLine),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor StatementBlocksSeparatedByBlankLine = new(
        id: DiagnosticIds.StatementBlocksSeparatedByBlankLine,
        title: FormattingCopAnalyzers.StatementBlocksSeparatedByBlankLineTitle,
        messageFormat: FormattingCopAnalyzers.StatementBlocksSeparatedByBlankLineMessageFormat,
        category: Category.Style,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: false,
        description: FormattingCopAnalyzers.StatementBlocksSeparatedByBlankLineDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.StatementBlocksSeparatedByBlankLine),
        customTags: DiagnosticTags.SkipObsolete);

    public static readonly DiagnosticDescriptor AnalyzerException = new(
        id: DiagnosticIds.AnalyzerException,
        title: FormattingCopAnalyzers.AnalyzerExceptionTitle,
        messageFormat: FormattingCopAnalyzers.AnalyzerExceptionMessageFormat,
        category: Category.Internal,
        defaultSeverity: DiagnosticSeverity.Info,
        isEnabledByDefault: true,
        description: FormattingCopAnalyzers.AnalyzerExceptionDescription,
        helpLinkUri: GetHelpUri(DiagnosticIds.AnalyzerException));

    public static string GetHelpUri(string identifier)
    {
        return string.Format(CultureInfo.InvariantCulture, "https://alcops.dev/docs/analyzers/formattingcop/{0}/", identifier.ToLowerInvariant());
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