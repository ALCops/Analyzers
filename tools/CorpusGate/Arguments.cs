namespace ALCops.CorpusGate;

/// <summary>
/// Minimal <c>--name value</c> and <c>--flag</c> parser: two commands do not justify a command-line library.
/// </summary>
internal sealed class Arguments
{
    private readonly Dictionary<string, string> _values = new(StringComparer.Ordinal);
    private readonly HashSet<string> _flags = new(StringComparer.Ordinal);

    public static Arguments Parse(string[] args, params string[] names)
    {
        var known = names.ToHashSet(StringComparer.Ordinal);
        var result = new Arguments();
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                throw new ArgumentException($"unexpected argument '{arg}'");
            }

            var name = arg[2..];
            if (!known.Contains(name))
            {
                throw new ArgumentException($"unknown option '--{name}'");
            }

            if (i + 1 < args.Length && !args[i + 1].StartsWith("--", StringComparison.Ordinal))
            {
                result._values[name] = args[++i];
            }
            else
            {
                result._flags.Add(name);
            }
        }

        return result;
    }

    public string Require(string name)
        => _values.TryGetValue(name, out var value) ? value : throw new ArgumentException($"--{name} is required");

    public string? Optional(string name)
        => _values.TryGetValue(name, out var value) ? value : null;

    public bool Has(string name)
        => _flags.Contains(name);
}
