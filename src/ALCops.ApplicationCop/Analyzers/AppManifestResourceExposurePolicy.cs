using System.Collections.Immutable;
using ALCops.Common.Extensions;
using ALCops.Common.Settings;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.ApplicationCop.Analyzers;

[DiagnosticAnalyzer]
public sealed class AppManifestResourceExposurePolicy : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics { get; } =
        ImmutableArray.Create(DiagnosticDescriptors.AppManifestResourceExposurePolicy);

    public override void Initialize(AnalysisContext context) =>
        context.RegisterCompilationAction(AnalyzeCompilation);

    private static void AnalyzeCompilation(CompilationAnalysisContext context)
    {
        ManifestSettings settings = ALCopsSettingsProvider.GetSettings(context.Compilation, context.CancellationToken).Manifest;
        var manifest = ManifestHelper.GetManifest(context.Compilation);
        if (manifest is null)
            return;

        var expected = settings.ResourceExposurePolicy;
        var actual = manifest.ResourceExposurePolicy;
        string? issue = null;
        if (actual is null)
        {
            issue = "is missing";
        }
        else if (expected is not null)
        {
            var differingFlags = new List<string>();
            AddDifference(expected.AllowDebugging, actual.AllowDebugging, "allowDebugging", differingFlags);
            AddDifference(expected.AllowDownloadingSource, actual.AllowDownloadingSource, "allowDownloadingSource", differingFlags);
            AddDifference(expected.IncludeSourceInSymbolFile, actual.IncludeSourceInSymbolFile, "includeSourceInSymbolFile", differingFlags);
            AddDifference(expected.ApplyToDevExtension, actual.ApplyToDevExtension, "applyToDevExtension", differingFlags);

            if (differingFlags.Count > 0)
                issue = $"differs from the configured values for: {string.Join(", ", differingFlags)}";
        }

        if (issue is null)
            return;

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.AppManifestResourceExposurePolicy,
            manifest.GetDiagnosticLocation("resourceExposurePolicy"),
            issue));
    }

    private static void AddDifference(bool? expected, bool actual, string propertyName, List<string> differingFlags)
    {
        if (expected.HasValue && expected.Value != actual)
            differingFlags.Add(propertyName);
    }
}
