using System.Globalization;

namespace ALCops.BcAppsScan;

/// <summary>
/// <c>diff</c>: compares two result files of <see cref="RunCommand"/> as multisets (a diagnostic reported twice
/// at one location counts twice) and prints the markdown that goes into a pull request body: the release, counts
/// per diagnostic ID, then samples of the new and the removed lines. Two results of different releases are
/// refused, because their differences would mix the change under review with Microsoft's.
/// </summary>
internal static class DiffCommand
{
    public static int Execute(string[] args)
    {
        var arguments = Arguments.Parse(args, "before", "after", "sample", "ignore-pin");
        var beforeLines = File.ReadAllLines(arguments.Require("before"));
        var afterLines = File.ReadAllLines(arguments.Require("after"));
        var sample = int.Parse(arguments.Optional("sample") ?? "5", CultureInfo.InvariantCulture);

        var beforePin = DiagnosticLine.PinOf(beforeLines);
        var afterPin = DiagnosticLine.PinOf(afterLines);
        if (beforePin is not null && afterPin is not null && beforePin != afterPin && !arguments.Has("ignore-pin"))
        {
            throw new InvalidOperationException(
                $"the result files come from different releases ({beforePin} and {afterPin}); both runs of one comparison must read the same release, or pass --ignore-pin for a comparison across releases");
        }

        if (beforePin is not null || afterPin is not null)
        {
            Console.WriteLine(beforePin == afterPin ? $"Release {beforePin}" : $"Release {beforePin ?? "unknown"} -> {afterPin ?? "unknown"}");
            Console.WriteLine();
        }

        var before = Count(beforeLines);
        var after = Count(afterLines);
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
            var beforeOfId = before.Where(pair => DiagnosticLine.IdOf(pair.Key) == id).ToList();
            var afterOfId = after.Where(pair => DiagnosticLine.IdOf(pair.Key) == id).ToList();
            var added = Surplus(afterOfId, before);
            var removed = Surplus(beforeOfId, after);
            Console.WriteLine($"| {id} | {beforeOfId.Sum(pair => pair.Value)} | {afterOfId.Sum(pair => pair.Value)} | {added.Count} | {removed.Count} |");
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
        foreach (var line in lines.Where(line => line.Length > 0 && !DiagnosticLine.IsHeader(line)))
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
