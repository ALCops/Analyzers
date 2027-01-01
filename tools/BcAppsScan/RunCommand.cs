using System.Collections.Immutable;
using System.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.BcAppsScan;

/// <summary>
/// <c>run</c>: compiles the source folder once, runs every analyzer that owns a requested diagnostic ID and writes one
/// sorted line per reported diagnostic, so that two runs compare with <see cref="DiffCommand"/>.
/// </summary>
internal static class RunCommand
{
    /// <summary>The SDK reports an analyzer that threw, or could not be loaded, under IDs with this prefix; the gate treats them as defects, never as noise.</summary>
    private const string AnalyzerInfrastructurePrefix = "AD";

    public static async Task<int> ExecuteAsync(string[] args)
    {
        var arguments = Arguments.Parse(args, "source", "symbols", "analyzers", "ids", "out", "pin", "errors");
        var sourceRoot = Path.GetFullPath(arguments.Require("source"));
        var symbolsFolder = Path.GetFullPath(arguments.Require("symbols"));
        var assemblyPaths = arguments.Require("analyzers")
            .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Path.GetFullPath)
            .ToList();
        var requestedIds = arguments.Require("ids")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.Ordinal);
        var outFile = Path.GetFullPath(arguments.Require("out"));
        var all = requestedIds.Contains("all");
        // The release label travels with the result, so that diff refuses to compare two releases.
        var header = arguments.Optional("pin") is { } pin ? [DiagnosticLine.PinHeader(pin)] : Array.Empty<string>();

        // A stale result file must never survive a failed run: a later diff would compare old data.
        Directory.CreateDirectory(Path.GetDirectoryName(outFile)!);
        File.Delete(outFile);

        var analyzers = AnalyzerLoader.Load(assemblyPaths, all ? null : requestedIds);
        var ownedIds = analyzers.SelectMany(a => a.SupportedDiagnostics).Select(d => d.Id).ToHashSet(StringComparer.Ordinal);
        var ids = all ? ownedIds : requestedIds;
        foreach (var id in requestedIds.Where(id => !all && !ownedIds.Contains(id)).Order(StringComparer.Ordinal))
        {
            Console.Error.WriteLine($"warning: no analyzer in the given assemblies owns {id}; it yields no lines");
        }

        if (analyzers.Length == 0)
        {
            await File.WriteAllLinesAsync(outFile, header).ConfigureAwait(false);
            Console.WriteLine($"analyzers=0; wrote an empty result to {outFile}");
            return 0;
        }

        Console.WriteLine($"analyzers={analyzers.Length} ids={string.Join(",", ids.Order(StringComparer.Ordinal))}");

        var stopwatch = Stopwatch.StartNew();
        using var workspace = new AdhocWorkspace();
        var compilation = await SnapshotCompiler.CompileAsync(workspace, sourceRoot, symbolsFolder, ids).ConfigureAwait(false);
        var compilerErrors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToList();
        Console.WriteLine($"compile={stopwatch.Elapsed:mm\\:ss} compilerErrors={compilerErrors.Count}");
        if (arguments.Has("errors"))
        {
            foreach (var error in compilerErrors.Take(20))
            {
                Console.WriteLine($"  {error.Id} {error.GetMessage()}");
            }
        }

        stopwatch.Restart();
        var withAnalyzers = new CompilationWithAnalyzers(compilation, analyzers, new AnalyzerOptions(ImmutableArray<AdditionalText>.Empty), CancellationToken.None);
        var diagnostics = await withAnalyzers.GetAnalyzerDiagnosticsAsync().ConfigureAwait(false);
        var counts = diagnostics
            .GroupBy(d => d.Id, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => $"{g.Key}={g.Count()}");
        Console.WriteLine($"analyze={stopwatch.Elapsed:mm\\:ss} {string.Join(" ", counts)}");

        var lines = diagnostics
            .Where(d => ids.Contains(d.Id) || IsInfrastructure(d))
            .Select(DiagnosticLine.Format)
            .Order(StringComparer.Ordinal)
            .ToList();
        await File.WriteAllLinesAsync(outFile, header.Concat(lines)).ConfigureAwait(false);

        var exceptions = diagnostics.Count(IsInfrastructure);
        Console.WriteLine($"wrote {lines.Count} lines to {outFile}{(exceptions > 0 ? $"; {exceptions} analyzer exception(s)" : string.Empty)}");
        return exceptions > 0 ? 3 : 0;
    }

    private static bool IsInfrastructure(Diagnostic diagnostic)
        => diagnostic.Id.StartsWith(AnalyzerInfrastructurePrefix, StringComparison.Ordinal);
}
