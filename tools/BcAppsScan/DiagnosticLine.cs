using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.BcAppsScan;

/// <summary>
/// One result line per diagnostic: <c>path(line,col): ID message</c>, with forward slashes so that runs on
/// different operating systems compare equal. A diagnostic without a source location (an analyzer exception)
/// gets a placeholder path. A result file may start with a header line that names the release it was produced on.
/// </summary>
internal static class DiagnosticLine
{
    private const string Separator = "): ";
    private const string PinPrefix = "# pin: ";

    public static string Format(Diagnostic diagnostic)
    {
        var span = diagnostic.Location.GetLineSpan();
        var path = string.IsNullOrEmpty(span.Path) ? "<no location>" : span.Path.Replace('\\', '/');
        var message = diagnostic.GetMessage().ReplaceLineEndings(" ");
        return $"{path}({span.StartLinePosition.Line + 1},{span.StartLinePosition.Character + 1}{Separator}{diagnostic.Id} {message}";
    }

    public static string IdOf(string line)
    {
        var start = line.IndexOf(Separator, StringComparison.Ordinal);
        if (start < 0)
        {
            return "?";
        }

        start += Separator.Length;
        var end = line.IndexOf(' ', start);
        return end < 0 ? line[start..] : line[start..end];
    }

    /// <summary>The header line that stamps a result file with its release label; <c>diff</c> refuses two different labels.</summary>
    public static string PinHeader(string label)
        => PinPrefix + label;

    /// <summary>Header lines carry metadata, never a diagnostic; a path never starts with <c>#</c>.</summary>
    public static bool IsHeader(string line)
        => line.StartsWith('#');

    public static string? PinOf(IEnumerable<string> lines)
        => lines.FirstOrDefault(line => line.StartsWith(PinPrefix, StringComparison.Ordinal))?[PinPrefix.Length..];
}
