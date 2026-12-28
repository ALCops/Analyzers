using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Settings;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class AppManifestRequiredFeatures : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.AppManifestRequiredFeatures);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCompilationAction(AnalyzeCompilation);

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        ManifestSettings settings = ALCopsSettingsProvider.GetSettings(context.Compilation, context.CancellationToken).Manifest;
        if (settings.RequiredFeatures is not { Length: > 0 } requiredFeatures)
            return;

        var manifest = ManifestHelper.GetManifest(context.Compilation);
        if (manifest is null)
            return;

        foreach (string requiredFeatureName in requiredFeatures.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            context.CancellationToken.ThrowIfCancellationRequested();
            if (string.IsNullOrWhiteSpace(requiredFeatureName))
                continue;

            var feature = CompilerFeaturesExtensions.GetCompilerFeature(requiredFeatureName);
            if (feature == default)
                continue;

            if ((manifest.CompilerFeatures & feature) == feature)
                continue;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.AppManifestRequiredFeatures,
                manifest.GetDiagnosticLocation("features"),
                requiredFeatureName));
        }
    }
}
