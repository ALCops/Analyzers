using System.Globalization;

namespace ALCops.CorpusGate;

/// <summary>
/// <c>diff</c>: compares two result files of <see cref="RunCommand"/> and prints the markdown that goes into a
/// pull request body: counts per diagnostic ID, then samples of the new and the removed lines.
/// </summary>
internal static class DiffCommand
{
    public static int Execute(string[] args)
    {
        var arguments = Arguments.Parse(args);
        var before = File.ReadAllLines(arguments.Require("before")).ToHashSet(StringComparer.Ordinal);
        var after = File.ReadAllLines(arguments.Require("after")).ToHashSet(StringComparer.Ordinal);
        var sample = int.Parse(arguments.Optional("sample") ?? "5", CultureInfo.InvariantCulture);

        var beforeById = GroupById(before);
        var afterById = GroupById(after);
        var ids = beforeById.Keys.Concat(afterById.Keys).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

        Console.WriteLine("| Rule | Before | After | New | Removed |");
        Console.WriteLine("|---|---:|---:|---:|---:|");
        var changes = new List<(string Id, List<string> New, List<string> Removed)>();
        foreach (var id in ids)
        {
            var beforeLines = beforeById.GetValueOrDefault(id, []);
            var afterLines = afterById.GetValueOrDefault(id, []);
            var added = afterLines.Where(line => !before.Contains(line)).Order(StringComparer.Ordinal).ToList();
            var removed = beforeLines.Where(line => !after.Contains(line)).Order(StringComparer.Ordinal).ToList();
            Console.WriteLine($"| {id} | {beforeLines.Count} | {afterLines.Count} | {added.Count} | {removed.Count} |");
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

    private static Dictionary<string, List<string>> GroupById(HashSet<string> lines)
        => lines.GroupBy(DiagnosticLine.IdOf, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.ToList(), StringComparer.Ordinal);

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
