using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Settings;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class AppManifestVersionMajorMatchesApplication : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.AppManifestVersionMajorMatchesApplication);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCompilationAction(AnalyzeCompilation);

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        ManifestSettings settings = ALCopsSettingsProvider.GetSettings(context.Compilation, context.CancellationToken).Manifest;
        if (!settings.VersionMajorMatchesApplication)
            return;

        var manifest = ManifestHelper.GetManifest(context.Compilation);
        if (manifest?.AppVersion is not { } appVersion ||
            manifest.Application is not { } applicationVersion ||
            appVersion.Major == applicationVersion.Major)
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.AppManifestVersionMajorMatchesApplication,
            manifest.GetDiagnosticLocation("version"),
            appVersion.Major,
            applicationVersion.Major));
    }
}
