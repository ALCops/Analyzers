using System.Collections.Immutable;
using System.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.LinterCop.Test;

/// <summary>
/// The rule reports on <c>app.json</c>, where RoslynTestKit's <c>[|...|]</c> markers cannot be placed, so these tests
/// run the analyzer over a compilation whose file system holds the manifest. The versions exist in every supported SDK.
/// </summary>
public class AppManifestRuntimeBehind
{
    [TestCase("""{ "application": "23.0.0.0", "runtime": "10.0" }""", "application", "23.0", "12.0")]
    [TestCase("""{ "platform": "22.0.0.0", "runtime": "10.0" }""", "platform", "22.0", "11.0")]
    [TestCase("""{ "application": "22.0.0.0", "platform": "23.0.0.0", "runtime": "10.0" }""", "platform", "23.0", "12.0")]
    public async Task HasDiagnostic(string appJson, string property, string propertyVersion, string supportedRuntime)
    {
        var diagnostics = await AnalyzeAsync(appJson).ConfigureAwait(false);

        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestRuntimeBehind }));
        Assert.That(diagnostics[0].GetMessage(), Is.EqualTo(string.Format(
            System.Globalization.CultureInfo.InvariantCulture,
            DiagnosticDescriptors.AppManifestRuntimeBehind.MessageFormat.ToString(),
            property, propertyVersion, "10.0", supportedRuntime)));

        var lineSpan = diagnostics[0].Location.GetLineSpan();
        Assert.That(lineSpan.Path, Is.EqualTo("app.json"));
        Assert.That(lineSpan.StartLinePosition.Character, Is.EqualTo(appJson.IndexOf("\"runtime\"", StringComparison.Ordinal)));
    }

    [TestCase("""{ "application": "21.0.0.0", "runtime": "10.0" }""")]
    [TestCase("""{ "application": "23.0.0.0" }""")]
    [TestCase("""{ "runtime": "10.0" }""")]
    [TestCase(null)]
    public async Task NoDiagnostic(string? appJson) =>
        Assert.That(await AnalyzeAsync(appJson).ConfigureAwait(false), Is.Empty);

    private static Task<ImmutableArray<Diagnostic>> AnalyzeAsync(string? appJson)
    {
        var files = new Dictionary<string, byte[]>();
        if (appJson is not null)
            files["app.json"] = Encoding.UTF8.GetBytes(appJson);

        var compilation = Compilation.Create(
            "Test",
            syntaxTrees: new[] { SyntaxTree.ParseObjectText("codeunit 50100 MyCodeunit { }") },
            fileSystem: new MemoryFileSystem(files));

        return new CompilationWithAnalyzers(
            compilation,
            ImmutableArray.Create<DiagnosticAnalyzer>(new Analyzers.AppManifestRuntimeBehind()),
            options: null!,
            CancellationToken.None).GetAnalyzerDiagnosticsAsync();
    }
}
