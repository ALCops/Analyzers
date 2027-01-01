namespace ALCops.Common;

/// <summary>
/// Custom tags a <c>DiagnosticDescriptor</c> can carry to declare rule metadata the SDK has no property for.
/// </summary>
public static class DiagnosticTags
{
    /// <summary>
    /// The rule is not reported on obsolete elements. The SDK ignores the tag; the alcops.dev rule pages read it.
    /// </summary>
    public const string SkipObsolete = "SkipObsolete";
}
