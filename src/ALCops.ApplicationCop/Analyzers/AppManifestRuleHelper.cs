using System.Text.RegularExpressions;
using ALCops.Common.Settings;

namespace ALCops.ApplicationCop.Analyzers;

internal static class AppManifestRuleHelper
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(2);

    public static bool HasConfiguredPattern(NamingPattern? pattern) =>
        !string.IsNullOrWhiteSpace(pattern?.AllowPattern) ||
        !string.IsNullOrWhiteSpace(pattern?.DisallowPattern);

    /// <summary>
    /// Evaluates <paramref name="value"/> against the configured patterns. The returned
    /// <paramref name="reason"/> is a predicate phrase that completes a sentence starting with the value,
    /// and names the configured setting when that setting cannot be evaluated.
    /// </summary>
    public static bool ViolatesPattern(string value, NamingPattern pattern, out string reason)
    {
        if (!string.IsNullOrWhiteSpace(pattern.AllowPattern))
        {
            if (!TryMatch(value, pattern.AllowPattern, nameof(NamingPattern.AllowPattern), out bool matches, out string? error))
            {
                reason = error!;
                return true;
            }

            if (!matches)
            {
                reason = "does not match the configured AllowPattern";
                return true;
            }
        }

        if (!string.IsNullOrWhiteSpace(pattern.DisallowPattern))
        {
            if (!TryMatch(value, pattern.DisallowPattern, nameof(NamingPattern.DisallowPattern), out bool matches, out string? error))
            {
                reason = error!;
                return true;
            }

            if (matches)
            {
                reason = "matches the configured DisallowPattern";
                return true;
            }
        }

        reason = string.Empty;
        return false;
    }

    private static bool TryMatch(string value, string pattern, string settingName, out bool matches, out string? error)
    {
        try
        {
            matches = Regex.IsMatch(value, pattern, RegexOptions.CultureInvariant, RegexTimeout);
            error = null;
            return true;
        }
        catch (ArgumentException)
        {
            matches = false;
            error = $"cannot be checked because the configured {settingName} is not a valid regular expression";
            return false;
        }
        catch (RegexMatchTimeoutException)
        {
            matches = false;
            error = $"cannot be checked because the configured {settingName} timed out";
            return false;
        }
    }
}
