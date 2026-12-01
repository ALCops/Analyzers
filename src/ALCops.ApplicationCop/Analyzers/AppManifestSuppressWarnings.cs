using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Settings;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class AppManifestSuppressWarnings : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.AppManifestSuppressWarnings);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCompilationAction(AnalyzeCompilation);

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        ManifestSettings settings = ALCopsSettingsProvider.GetSettings(context.Compilation, context.CancellationToken).Manifest;
        if (!settings.DisallowSuppressWarnings)
            return;

        var manifest = ManifestHelper.GetManifest(context.Compilation);
        string[] warnings = manifest?.SuppressWarnings?.Distinct(StringComparer.Ordinal).ToArray() ?? Array.Empty<string>();
        if (manifest is null || warnings.Length == 0)
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.AppManifestSuppressWarnings,
            manifest.GetDiagnosticLocation("suppressWarnings"),
            string.Join(", ", warnings)));
    }
}
