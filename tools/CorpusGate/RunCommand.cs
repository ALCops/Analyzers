using System.Collections.Immutable;
using System.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.CorpusGate;

/// <summary>
/// <c>run</c>: compiles the corpus once, runs every analyzer that owns a requested diagnostic ID and writes one
/// sorted line per reported diagnostic, so that two runs compare with <see cref="DiffCommand"/>.
/// </summary>
internal static class RunCommand
{
    /// <summary>The SDK reports an analyzer that threw under this ID; the gate treats it as a defect, never as noise.</summary>
    private const string AnalyzerExceptionId = "AD0001";

    public static async Task<int> ExecuteAsync(string[] args)
    {
        var arguments = Arguments.Parse(args);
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

        var analyzers = AnalyzerLoader.Load(assemblyPaths, all ? null : requestedIds);
        if (analyzers.Length == 0)
        {
            Console.Error.WriteLine("no analyzer in the given assemblies owns a requested diagnostic ID");
            return 2;
        }

        var ids = all
            ? analyzers.SelectMany(a => a.SupportedDiagnostics).Select(d => d.Id).ToHashSet(StringComparer.Ordinal)
            : requestedIds;
        Console.WriteLine($"analyzers={analyzers.Length} ids={string.Join(",", ids.Order(StringComparer.Ordinal))}");

        var stopwatch = Stopwatch.StartNew();
        using var workspace = new AdhocWorkspace();
        var compilation = await CorpusCompiler.CompileAsync(workspace, sourceRoot, symbolsFolder, ids).ConfigureAwait(false);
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
            .Where(d => ids.Contains(d.Id) || d.Id == AnalyzerExceptionId)
            .Select(DiagnosticLine.Format)
            .Order(StringComparer.Ordinal)
            .ToList();
        Directory.CreateDirectory(Path.GetDirectoryName(outFile)!);
        await File.WriteAllLinesAsync(outFile, lines).ConfigureAwait(false);

        var exceptions = diagnostics.Count(d => d.Id == AnalyzerExceptionId);
        Console.WriteLine($"wrote {lines.Count} lines to {outFile}{(exceptions > 0 ? $"; {exceptions} analyzer exception(s) ({AnalyzerExceptionId})" : string.Empty)}");
        return exceptions > 0 ? 3 : 0;
    }
}
