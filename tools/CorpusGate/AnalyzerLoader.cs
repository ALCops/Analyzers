using System.Collections.Immutable;
using System.Reflection;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.CorpusGate;

/// <summary>
/// Loads analyzer assemblies by path and instantiates every analyzer that owns a requested diagnostic ID.
/// A cop assembly resolves <c>ALCops.Common</c> from its own folder, and some analyzers resolve
/// <c>Microsoft.Dynamics.Nav.Analyzers.Common</c>, which ships beside the SDK but is not referenced by this tool:
/// both are probed by simple name when the runtime asks for them. A type that fails to load fails the run:
/// an analyzer that silently disappears would show up as removed hits.
/// </summary>
internal static class AnalyzerLoader
{
    public static ImmutableArray<DiagnosticAnalyzer> Load(List<string> assemblyPaths, HashSet<string>? ids)
    {
        var sdkFolder = Path.GetDirectoryName(typeof(Compilation).Assembly.Location)!;
        var probeFolders = assemblyPaths
            .Select(path => Path.GetDirectoryName(path)!)
            .Prepend(sdkFolder)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        AppDomain.CurrentDomain.AssemblyResolve += (_, e) => Probe(probeFolders, new AssemblyName(e.Name).Name);

        var analyzers = ImmutableArray.CreateBuilder<DiagnosticAnalyzer>();
        foreach (var path in assemblyPaths)
        {
            foreach (var type in LoadTypes(Assembly.LoadFrom(path)))
            {
                if (type.IsAbstract || !typeof(DiagnosticAnalyzer).IsAssignableFrom(type))
                {
                    continue;
                }

                var analyzer = (DiagnosticAnalyzer)Activator.CreateInstance(type)!;
                if (ids is null || analyzer.SupportedDiagnostics.Any(d => ids.Contains(d.Id)))
                {
                    analyzers.Add(analyzer);
                }
            }
        }

        return analyzers.ToImmutable();
    }

    private static Assembly? Probe(List<string> folders, string? simpleName)
    {
        if (string.IsNullOrEmpty(simpleName))
        {
            return null;
        }

        foreach (var folder in folders)
        {
            var candidate = Path.Combine(folder, simpleName + ".dll");
            if (File.Exists(candidate))
            {
                return Assembly.LoadFrom(candidate);
            }
        }

        return null;
    }

    private static Type[] LoadTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException e)
        {
            var reasons = e.LoaderExceptions
                .Select(x => x?.Message)
                .Where(m => !string.IsNullOrEmpty(m))
                .Distinct(StringComparer.Ordinal)
                .Take(5);
            throw new InvalidOperationException(
                $"{assembly.Location}: {e.LoaderExceptions.Length} type(s) failed to load (built against another SDK version, or a dependency is missing next to it): {string.Join(" | ", reasons)}");
        }
    }
}
