using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.BcAppsScan;

/// <summary>
/// One result line per diagnostic: <c>path(line,col): ID message</c>, with forward slashes so that runs on
/// different operating systems compare equal. A diagnostic without a source location (an analyzer exception)
/// gets a placeholder path.
/// </summary>
internal static class DiagnosticLine
{
    private const string Separator = "): ";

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
}
