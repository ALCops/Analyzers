using System.Text;
using ALCops.Common.Extensions;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine;
using Microsoft.Dynamics.Nav.CodeAnalysis.Packaging;

namespace ALCops.Common.Test;

/// <summary>
/// Reads the manifest in a process that cannot load <c>Microsoft.Dynamics.Nav.Analyzers.Common</c>, which is the
/// state of an AL host without a Microsoft cop. This project does not reference that assembly, unlike the cop test
/// projects; <see cref="AnalyzersCommonCannotBeLoaded"/> keeps it that way.
/// </summary>
public class ManifestHelperTests
{
    private const string AppJson =
        """
        {
          "id": "11111111-1111-1111-1111-111111111111",
          "name": "My App",
          "publisher": "Contoso",
          "version": "1.2.3.4",
          "runtime": "10.0",
          "application": "23.0.0.0",
          "platform": "22.0.0.0",
          "features": ["TranslationFile"],
          "suppressWarnings": ["AL0001"],
          "dependencies": [
            { "id": "22222222-2222-2222-2222-222222222222", "name": "Base", "publisher": "Fabrikam", "version": "5.0.0.0" }
          ],
          "internalsVisibleTo": [
            { "id": "33333333-3333-3333-3333-333333333333", "name": "My App Test", "publisher": "Contoso" }
          ]
        }
        """;

    [Test]
    public void AnalyzersCommonCannotBeLoaded() =>
        Assert.That(
            () => System.Reflection.Assembly.Load("Microsoft.Dynamics.Nav.Analyzers.Common"),
            Throws.InstanceOf<FileNotFoundException>());

    [Test]
    public void ReadsTheManifest()
    {
        var manifest = ManifestHelper.GetManifest(CreateCompilation(CreateFileSystem(AppJson)))!;

        Assert.That(manifest, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(manifest.AppId, Is.EqualTo(Guid.Parse("11111111-1111-1111-1111-111111111111")));
            Assert.That(manifest.AppName, Is.EqualTo("My App"));
            Assert.That(manifest.AppPublisher, Is.EqualTo("Contoso"));
            Assert.That(manifest.AppVersion, Is.EqualTo(new Version(1, 2, 3, 4)));
            Assert.That(manifest.Runtime, Is.EqualTo(new Version(10, 0)));
            Assert.That(manifest.Application, Is.EqualTo(new Version(23, 0, 0, 0)));
            Assert.That(manifest.Platform, Is.EqualTo(new Version(22, 0, 0, 0)));
            Assert.That(manifest.CompilerFeatures.ShouldGenerateTranslationFile(), Is.True);
            Assert.That(manifest.SuppressWarnings, Is.EqualTo(new[] { "AL0001" }));
            Assert.That(manifest.Dependencies!.Select(dependency => dependency.Name), Is.EqualTo(new[] { "Base" }));
            Assert.That(manifest.InternalsVisibleTo!.Select(friend => friend.Name), Is.EqualTo(new[] { "My App Test" }));
            Assert.That(manifest.GetDiagnosticLocation("runtime").GetLineSpan().Path, Is.EqualTo("app.json"));
        });
    }

    [Test]
    public void ByteOrderMarkIsSkipped()
    {
        var fileSystem = new MemoryFileSystem(new Dictionary<string, byte[]>
        {
            { "app.json", [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(AppJson)] }
        });

        Assert.That(ManifestHelper.GetManifest(CreateCompilation(fileSystem))?.AppName, Is.EqualTo("My App"));
    }

    [Test]
    public void NoFileSystem_ReturnsNull() =>
        Assert.That(ManifestHelper.GetManifest(CreateCompilation(fileSystem: null)), Is.Null);

    [Test]
    public void NoAppJson_ReturnsNull() =>
        Assert.That(ManifestHelper.GetManifest(CreateCompilation(new MemoryFileSystem(new Dictionary<string, byte[]>()))), Is.Null);

    [Test]
    public void MalformedAppJson_ReturnsNull() =>
        Assert.That(ManifestHelper.GetManifest(CreateCompilation(CreateFileSystem("{ this is not json"))), Is.Null);

    [Test]
    public void DirectoryAppPropsSupplyValuesAndVariables()
    {
        RequireSdkThatReadsDirectoryAppProps();

        var manifest = ReadManifestNextToProps(
            """{ "variables": { "AlcopsBrand": "Contoso" }, "properties": { "publisher": "$(AlcopsBrand) Ltd." } }""");

        Assert.That(manifest, Is.Not.Null);
        Assert.That(manifest!.AppName, Is.EqualTo("Contoso App"));
        Assert.That(manifest.AppPublisher, Is.EqualTo("Contoso Ltd."));
    }

    [Test]
    public void UnreadableDirectoryAppProps_ReadsTheManifestWithoutThem()
    {
        var manifest = ReadManifestNextToProps("{ this is not json");

        Assert.That(manifest, Is.Not.Null);
        Assert.That(manifest!.AppName, Is.EqualTo("$(AlcopsBrand) App"));
        Assert.That(manifest.AppPublisher, Is.Null.Or.Empty);
    }

    private static NavAppManifest? ReadManifestNextToProps(string propsJson)
    {
        var root = Directory.CreateTempSubdirectory("ALCops.ManifestHelperTests");
        try
        {
            var app = root.CreateSubdirectory("App");
            File.WriteAllText(Path.Combine(root.FullName, "Directory.App.Props.json"), propsJson);
            File.WriteAllText(Path.Combine(app.FullName, "app.json"),
                """{ "id": "11111111-1111-1111-1111-111111111111", "name": "$(AlcopsBrand) App", "version": "1.0.0.0" }""");

            return ManifestHelper.GetManifest(CreateCompilation(new RelativeFileSystem(app.FullName)));
        }
        finally
        {
            root.Delete(recursive: true);
        }
    }

    /// <summary>
    /// Skips on an SDK without the props reader, and on one whose reader cannot run in this process: the released 17.0.x
    /// builds need System.Text.Json 10, which ships next to the compiler but not with the net8.0 runtime of the test
    /// host. The reader then returns no props instead of throwing.
    /// </summary>
    private static void RequireSdkThatReadsDirectoryAppProps()
    {
        var sdk = typeof(ProjectManifest).Assembly;
        if (sdk.GetType("Microsoft.Dynamics.Nav.CodeAnalysis.CommandLine.ProjectManifestProps") is null)
            Assert.Ignore("This SDK does not read Directory.App.Props.json.");

        var json = sdk.GetReferencedAssemblies().Single(reference => reference.Name == "System.Text.Json");
        try
        {
            System.Reflection.Assembly.Load(json);
        }
        catch (FileNotFoundException)
        {
            Assert.Ignore($"The test host cannot load {json}, which this SDK needs to read Directory.App.Props.json.");
        }
    }

    private static MemoryFileSystem CreateFileSystem(string appJson) =>
        new(new Dictionary<string, byte[]> { { "app.json", Encoding.UTF8.GetBytes(appJson) } });

    private static Compilation CreateCompilation(IFileSystem? fileSystem) =>
        Compilation.Create("Test", fileSystem: fileSystem);
}
