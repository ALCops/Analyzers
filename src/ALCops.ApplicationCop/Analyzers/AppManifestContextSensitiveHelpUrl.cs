using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Settings;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class AppManifestContextSensitiveHelpUrl : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.AppManifestContextSensitiveHelpUrl);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCompilationAction(AnalyzeCompilation);

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        ManifestSettings settings = ALCopsSettingsProvider.GetSettings(context.Compilation, context.CancellationToken).Manifest;
        var manifest = ManifestHelper.GetManifest(context.Compilation);
        if (manifest is null)
            return;

        string? value = manifest.ContextSensitiveHelpUrl;
        string? issue = string.IsNullOrWhiteSpace(value)
            ? "is missing"
            : AppManifestRuleHelper.HasConfiguredPattern(settings.ContextSensitiveHelpUrl) &&
              AppManifestRuleHelper.ViolatesPattern(value, settings.ContextSensitiveHelpUrl!, out string reason)
                ? $"'{value}' {reason}"
                : null;

        if (issue is null)
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.AppManifestContextSensitiveHelpUrl,
            manifest.GetDiagnosticLocation("contextSensitiveHelpUrl"),
            issue));
    }
}
