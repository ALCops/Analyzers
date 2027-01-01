using System.Reflection;
using System.Text.RegularExpressions;
using ALCops.Common;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;

namespace ALCops.Test.Conventions;

/// <summary>
/// That a rule skips obsolete code is stated twice: the <c>IsObsolete()</c> guard in the analyzer is the behaviour,
/// and the <see cref="DiagnosticTags.SkipObsolete"/> tag on its descriptors is what the alcops.dev rule pages show.
/// Nothing in the SDK connects the two, so this test fails when one is present without the other. Analyzers that
/// skip obsolete code through a symbol check instead of the context guard are listed in <see cref="SymbolCheckAnalyzers"/>.
/// The file is source-linked into every ALCops.*.Test project and inspects the assembly the test project is named
/// after (ALCops.X.Test -> ALCops.X).
/// </summary>
public sealed class SkipObsoleteTagMatchesGuard
{
    // Comment lines are ignored, so prose that mentions the guard does not count as one.
    private static readonly Regex ContextGuard = new(@"^(?!\s*//).*\b(ctx|context)\.IsObsolete\(\)", RegexOptions.Multiline);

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

        var analyzerTypes = Assembly.Load(copAssemblyName).GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(DiagnosticAnalyzer).IsAssignableFrom(t))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();
        Assert.That(analyzerTypes, Is.Not.Empty);

        var problems = new List<string>();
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

            var taggedCount = descriptors.Count(d => d.CustomTags.Contains(DiagnosticTags.SkipObsolete));
            if (taggedCount > 0 && taggedCount < descriptors.Length)
            {
                problems.Add($"{analyzerType.Name}: only some of its descriptors carry {DiagnosticTags.SkipObsolete}; tag all or none");
                continue;
            }

            var tagged = taggedCount > 0;
            var skipsBySymbolCheck = SymbolCheckAnalyzers.TryGetValue(analyzerType.Name, out var reason);
            var guarded = skipsBySymbolCheck || ContextGuard.IsMatch(File.ReadAllText(sourceFile));

            if (tagged && !guarded)
                problems.Add($"{analyzerType.Name}: descriptor carries {DiagnosticTags.SkipObsolete} but the analyzer has no IsObsolete() guard");
            else if (!tagged && skipsBySymbolCheck)
                problems.Add($"{analyzerType.Name}: analyzer skips obsolete code ({reason}) but its descriptors lack the {DiagnosticTags.SkipObsolete} tag");
            else if (!tagged && guarded)
                problems.Add($"{analyzerType.Name}: analyzer guards with IsObsolete() but its descriptors lack the {DiagnosticTags.SkipObsolete} tag");
        }

        Assert.That(problems, Is.Empty, $"{copAssemblyName}:{Environment.NewLine}{string.Join(Environment.NewLine, problems)}");
    }
}
