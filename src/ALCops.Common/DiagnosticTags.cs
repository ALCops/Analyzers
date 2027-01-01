namespace ALCops.Common;

/// <summary>
/// Custom tags a <c>DiagnosticDescriptor</c> can carry to declare rule metadata the SDK has no property for.
/// </summary>
public static class DiagnosticTags
{
    /// <summary>
    /// The rule's callbacks start with the <c>IsObsolete()</c> context guard (or an equivalent symbol check), which skips
    /// an obsolete symbol, its object, and a field, control or action that contains it or that its modify block changes.
    /// A rule that iterates members of a live object may still report an obsolete member; the rule doc notes it where known.
    /// The SDK ignores the tag; the alcops.dev rule pages read it.
    /// </summary>
    public const string SkipObsolete = "SkipObsolete";
}
