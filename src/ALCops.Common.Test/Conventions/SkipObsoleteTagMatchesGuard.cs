using System.Reflection;
using System.Text.RegularExpressions;
using ALCops.Common;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.Test.Conventions;

/// <summary>
/// That a rule skips obsolete code is stated twice: the <c>IsObsolete()</c> guard in the analyzer is the behaviour,
/// and the <see cref="DiagnosticTags.SkipObsolete"/> tag on its descriptors is what the alcops.dev rule pages show.
/// Nothing in the SDK connects the two, so this test fails when one is present without the other.
/// The guard is found in the source text by its receiver: a variable named <c>ctx</c> or <c>context</c>, or with a
/// name that ends in either (<c>symbolContext</c>). A call on any other name is a symbol check and does not count;
/// analyzers that skip obsolete code only that way are listed in <see cref="SymbolCheckAnalyzers"/>.
/// One match anywhere in the file counts the whole analyzer as guarded, so a callback without the guard next to a
/// guarded one passes this test; reviewers check every callback by eye.
/// Descriptor fields that no analyzer lists in <c>SupportedDiagnostics</c> but that share the ID of one that does
/// (a second descriptor for the same rule) must follow the same verdict.
/// The file is source-linked into every ALCops.*.Test project and inspects the assembly the test project is named
/// after (ALCops.X.Test -> ALCops.X).
/// </summary>
public sealed class SkipObsoleteTagMatchesGuard
{
    // Comment lines are ignored, so prose that mentions the guard does not count as one.
    private static readonly Regex ContextGuard = new(@"^(?!\s*//).*\b\w*([cC]tx|[cC]ontext)\.IsObsolete\(\)", RegexOptions.Multiline);

    private static readonly Dictionary<string, string> SymbolCheckAnalyzers = new(StringComparer.Ordinal)
    {
        ["TableDataAccessUnusedPermissions"] = "checks the containing object and skips obsolete methods when it collects uses",
        ["InternalProcedureNotReferenced"] = "a compilation action that skips pending procedures and every procedure of an obsolete object",
    };

    [Test]
    public void EveryAnalyzerThatSkipsObsoleteCodeCarriesTheTagAndNoOtherDoes()
    {
        var testAssemblyName = Assembly.GetExecutingAssembly().GetName().Name!;
        var copAssemblyName = testAssemblyName[..^".Test".Length];
        var testProjectFolder = Directory.GetParent(Environment.CurrentDirectory)!.Parent!.Parent!.FullName;
        var analyzersFolder = Path.Combine(testProjectFolder, "..", copAssemblyName, "Analyzers");

        var copAssembly = Assembly.Load(copAssemblyName);
        var analyzerTypes = copAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(DiagnosticAnalyzer).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();
        Assert.That(analyzerTypes, Is.Not.Empty);

        var problems = new List<string>();
        var supportedDescriptors = new HashSet<object>(ReferenceEqualityComparer.Instance);
        var verdictById = new Dictionary<string, (string Analyzer, bool Guarded)>(StringComparer.Ordinal);
        foreach (var analyzerType in analyzerTypes)
        {
            var descriptors = ((DiagnosticAnalyzer)Activator.CreateInstance(analyzerType)!).SupportedDiagnostics;

            // An analyzer that needs a newer SDK compiles to a stub without descriptors on netstandard2.1.
            if (descriptors.IsEmpty)
                continue;

            var sourceFile = Path.Combine(analyzersFolder, $"{analyzerType.Name}.cs");
            if (!File.Exists(sourceFile))
            {
                problems.Add($"{analyzerType.Name}: source file not found at {Path.GetFullPath(sourceFile)}");
                continue;
            }

            var skipsBySymbolCheck = SymbolCheckAnalyzers.TryGetValue(analyzerType.Name, out var reason);
            var guarded = skipsBySymbolCheck || ContextGuard.IsMatch(File.ReadAllText(sourceFile));
            foreach (var descriptor in descriptors)
            {
                supportedDescriptors.Add(descriptor);
                verdictById[descriptor.Id] = (analyzerType.Name, guarded);
            }

            var taggedCount = descriptors.Count(d => d.CustomTags.Contains(DiagnosticTags.SkipObsolete));
            if (taggedCount > 0 && taggedCount < descriptors.Length)
            {
                problems.Add($"{analyzerType.Name}: only some of its descriptors carry {DiagnosticTags.SkipObsolete}; tag all or none");
                continue;
            }

            var tagged = taggedCount > 0;
            if (tagged && !guarded)
                problems.Add($"{analyzerType.Name}: descriptor carries {DiagnosticTags.SkipObsolete} but the analyzer has no IsObsolete() guard");
            else if (!tagged && skipsBySymbolCheck)
                problems.Add($"{analyzerType.Name}: analyzer skips obsolete code ({reason}) but its descriptors lack the {DiagnosticTags.SkipObsolete} tag");
            else if (!tagged && guarded)
                problems.Add($"{analyzerType.Name}: analyzer guards with IsObsolete() but its descriptors lack the {DiagnosticTags.SkipObsolete} tag");
        }

        var descriptorFields = copAssembly.GetType($"{copAssemblyName}.DiagnosticDescriptors", throwOnError: true)!
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.FieldType == typeof(DiagnosticDescriptor));
        foreach (var field in descriptorFields)
        {
            var descriptor = (DiagnosticDescriptor)field.GetValue(null)!;
            if (supportedDescriptors.Contains(descriptor))
                continue;

            if (!verdictById.TryGetValue(descriptor.Id, out var verdict))
            {
                TestContext.Out.WriteLine($"{copAssemblyName}: no analyzer supports {field.Name} ({descriptor.Id}), tag not checked");
                continue;
            }

            if (descriptor.CustomTags.Contains(DiagnosticTags.SkipObsolete) != verdict.Guarded)
            {
                problems.Add($"{field.Name} ({descriptor.Id}): {(verdict.Guarded ? "lacks" : "carries")} the {DiagnosticTags.SkipObsolete} tag, "
                    + $"but {verdict.Analyzer} {(verdict.Guarded ? "skips" : "does not skip")} obsolete code");
            }
        }

        Assert.That(problems, Is.Empty, $"{copAssemblyName}:{Environment.NewLine}{string.Join(Environment.NewLine, problems)}");
    }
}
