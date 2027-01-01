using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;

namespace ALCops.BcAppsScan;

/// <summary>
/// Builds one SDK compilation for every .al file under a folder. The app.json of that folder supplies the
/// manifest options and the dependencies, which the workspace resolves from the symbol folder the way the SDK's
/// file-based workspace does; without a manifest nothing external is referenced.
/// </summary>
internal static class SnapshotCompiler
{
    public static async Task<Compilation> CompileAsync(AdhocWorkspace workspace, string sourceRoot, string symbolsFolder, HashSet<string> enabledIds)
    {
        var files = Directory.EnumerateFiles(sourceRoot, "*.al", SearchOption.AllDirectories)
            .Order(StringComparer.OrdinalIgnoreCase)
            .ToList();
        var settings = new ProjectSettings { PackageCachePaths = [symbolsFolder] };
        var compilationOptions = new CompilationOptions();

        if (File.Exists(Path.Combine(sourceRoot, "app.json")))
        {
            var manifestDiagnostics = new List<Diagnostic>();
            var props = ProjectManifestProps.LoadFromFile(sourceRoot, manifestDiagnostics);
            var manifest = ProjectLoader.LoadFromFolder(sourceRoot, manifestDiagnostics, manifestIsMandatory: false, props);
            var appManifest = manifest.AppManifest;
            compilationOptions = compilationOptions.WithManifestOptions(appManifest);
            settings.ParseOptions = ParseOptions.Default.WithManifestOptions(appManifest, includeRuntimeVersion: true);

            var references = (appManifest.Dependencies ?? [])
                .Select(d => new SymbolReferenceSpecification(d.Publisher, d.Name, d.MinVersion, exact: false, d.AppId, isPropagated: false, d.AlternateIds))
                .ToList();

            // The application and platform references are implicit in a manifest; the workspace needs them spelled out.
            if (appManifest.Application is { } applicationVersion)
            {
                references.Add(new SymbolReferenceSpecification("Microsoft", "Application", applicationVersion, exact: false, Guid.Empty, isPropagated: false, default));
            }

            if (appManifest.Platform is { } platformVersion)
            {
                references.Add(new SymbolReferenceSpecification("Microsoft", "System", platformVersion, exact: false, Guid.Empty, isPropagated: false, default));
            }

            // The workspace attaches a file system rooted at the project's file path; without one, rules that read
            // app.json, alcops.json, translations or permission files see an empty folder.
            var manifestPath = Path.Combine(sourceRoot, "app.json");
            settings.ProjectInfoCustomizer = info => info.WithFilePath(manifestPath).WithSymbolReferences(references);
            Console.WriteLine($"manifest={appManifest.AppName} {appManifest.AppVersion} dependencies={references.Count} manifestDiagnostics={manifestDiagnostics.Count}");
        }

        // Every requested rule is forced on: hidden and disabled-by-default rules must produce counts like any other.
        var specific = ImmutableDictionary.CreateRange(StringComparer.Ordinal, enabledIds.Select(id => KeyValuePair.Create(id, ReportDiagnostic.Info)));
        compilationOptions = compilationOptions.WithSpecificDiagnosticOptions(specific);

        var project = workspace.AddProject("BaseApp", LanguageNames.AL, settings).WithCompilationOptions(compilationOptions);
        foreach (var file in files)
        {
            project = project.AddDocument(Path.GetRelativePath(sourceRoot, file), File.ReadAllText(file)).Project;
        }

        Console.WriteLine($"files={files.Count}");
        return await project.GetCompilationAsync().ConfigureAwait(false)
            ?? throw new InvalidOperationException("the workspace produced no compilation");
    }
}
