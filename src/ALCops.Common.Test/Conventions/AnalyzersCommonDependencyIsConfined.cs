using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace ALCops.Test.Conventions;

/// <summary>
/// The AL hosts make <c>Microsoft.Dynamics.Nav.Analyzers.Common</c> resolvable only when one of Microsoft's own cops
/// is configured, so code that uses one of its types throws <see cref="FileNotFoundException"/> in a project that
/// runs ALCops alone. This test reads the assembly's metadata and fails when it uses a type of that assembly other
/// than the ones in <see cref="KnownTypes"/>, by reference or by a name in a string literal. A type that is no longer
/// used has to leave the list.
/// The file is source-linked into every ALCops.*.Test project and inspects the assembly the test project is named
/// after (ALCops.X.Test -> ALCops.X).
/// </summary>
public sealed class AnalyzersCommonDependencyIsConfined
{
    private const string AnalyzersCommon = "Microsoft.Dynamics.Nav.Analyzers.Common";

    // Reached from ALCops.Common's AppSourceCopConfigurationProvider and FileSystemInterfaceExtensions.
    private static readonly string[] KnownTypes =
    [
        $"{AnalyzersCommon}.AppSourceCopConfiguration.AppSourceCopConfiguration",
        $"{AnalyzersCommon}.AppSourceCopConfiguration.AppSourceCopConfigurationProvider",
        $"{AnalyzersCommon}.FileSystemExtensions",
    ];

    [Test]
    public void OnlyTheKnownTypesAreUsed()
    {
        var testAssemblyName = Assembly.GetExecutingAssembly().GetName().Name!;
        var assemblyName = testAssemblyName[..^".Test".Length];
        var expected = string.Equals(assemblyName, "ALCops.Common", StringComparison.Ordinal) ? KnownTypes : [];

        using var peReader = new PEReader(File.OpenRead(Assembly.Load(assemblyName).Location));
        var metadata = peReader.GetMetadataReader();

        Assert.That(GetReferencedTypes(metadata).Concat(GetNamesInStringLiterals(metadata)), Is.EquivalentTo(expected),
            $"{assemblyName}: the types it uses from {AnalyzersCommon}, which a host without a Microsoft cop cannot load");
    }

    private static IEnumerable<string> GetReferencedTypes(MetadataReader metadata) =>
        metadata.TypeReferences
            .Select(metadata.GetTypeReference)
            .Where(type => type.ResolutionScope.Kind == HandleKind.AssemblyReference
                && metadata.StringComparer.Equals(
                    metadata.GetAssemblyReference((AssemblyReferenceHandle)type.ResolutionScope).Name, AnalyzersCommon))
            .Select(type => $"{metadata.GetString(type.Namespace)}.{metadata.GetString(type.Name)}");

    private static IEnumerable<string> GetNamesInStringLiterals(MetadataReader metadata)
    {
        for (var handle = MetadataTokens.UserStringHandle(0); ;)
        {
            var literal = metadata.GetUserString(handle);
            if (literal.Contains(AnalyzersCommon, StringComparison.Ordinal))
                yield return literal;

            handle = metadata.GetNextHandle(handle);
            if (handle.IsNil)
                yield break;
        }
    }
}
