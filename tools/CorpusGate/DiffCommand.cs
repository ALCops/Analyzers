using System.Globalization;

namespace ALCops.CorpusGate;

/// <summary>
/// <c>diff</c>: compares two result files of <see cref="RunCommand"/> as multisets (a diagnostic reported twice
/// at one location counts twice) and prints the markdown that goes into a pull request body: counts per
/// diagnostic ID, then samples of the new and the removed lines.
/// </summary>
internal static class DiffCommand
{
    public static int Execute(string[] args)
    {
        var arguments = Arguments.Parse(args, "before", "after", "sample");
        var before = Count(File.ReadAllLines(arguments.Require("before")));
        var after = Count(File.ReadAllLines(arguments.Require("after")));
        var sample = int.Parse(arguments.Optional("sample") ?? "5", CultureInfo.InvariantCulture);

        var ids = before.Keys.Concat(after.Keys)
            .Select(DiagnosticLine.IdOf)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

        Console.WriteLine("| Rule | Before | After | New | Removed |");
        Console.WriteLine("|---|---:|---:|---:|---:|");
        var changes = new List<(string Id, List<string> New, List<string> Removed)>();
        foreach (var id in ids)
        {
            var beforeLines = before.Where(pair => DiagnosticLine.IdOf(pair.Key) == id).ToList();
            var afterLines = after.Where(pair => DiagnosticLine.IdOf(pair.Key) == id).ToList();
            var added = Surplus(afterLines, before);
            var removed = Surplus(beforeLines, after);
            Console.WriteLine($"| {id} | {beforeLines.Sum(pair => pair.Value)} | {afterLines.Sum(pair => pair.Value)} | {added.Count} | {removed.Count} |");
            if (added.Count > 0 || removed.Count > 0)
            {
                changes.Add((id, added, removed));
            }
        }

        foreach (var (id, added, removed) in changes)
        {
            PrintSample($"New {id}", added, sample);
            PrintSample($"Removed {id}", removed, sample);
        }

        return 0;
    }

    private static Dictionary<string, int> Count(string[] lines)
    {
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var line in lines.Where(line => line.Length > 0))
        {
            counts[line] = counts.GetValueOrDefault(line) + 1;
        }

        return counts;
    }

    /// <summary>The lines of one side that the other side has fewer of, repeated once per missing occurrence.</summary>
    private static List<string> Surplus(List<KeyValuePair<string, int>> side, Dictionary<string, int> other)
        => side
            .SelectMany(pair => Enumerable.Repeat(pair.Key, Math.Max(0, pair.Value - other.GetValueOrDefault(pair.Key))))
            .Order(StringComparer.Ordinal)
            .ToList();

    private static void PrintSample(string title, List<string> lines, int sample)
    {
        if (lines.Count == 0)
        {
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"{title} ({lines.Count}):");
        foreach (var line in lines.Take(sample))
        {
            Console.WriteLine($"- `{line}`");
        }

        if (lines.Count > sample)
        {
            Console.WriteLine($"- ... {lines.Count - sample} more");
        }
    }
}
