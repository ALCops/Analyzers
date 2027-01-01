using System.Text;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class AccessPropertyExplicitlySet : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(AccessPropertyExplicitlySet));

            _fixture = RoslynFixtureFactory.Create<Analyzers.AccessPropertyExplicitlySet>(
                new AnalyzerTestFixtureConfig
                {
                    RuleSetPath = Path.Combine(_testCasePath, $"{nameof(AccessPropertyExplicitlySet)}.ruleset.json")
                });
        }

        [Test]
        [TestCase("CodeunitObject")]
        public async Task HasDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.AccessPropertyExplicitlySet);
        }

        [Test]
        [TestCase("CodeunitObject")]
        [TestCase("TableFieldWithoutAccess")]
        public async Task NoDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.AccessPropertyExplicitlySet);
        }

        // Enums and interfaces accept the Access property from runtime 7.0, which the rule reads from app.json.
        [Test]
        [TestCase("EnumAndInterfaceObject")]
        public async Task HasDiagnosticWithManifestRuntime(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithRuntime("7.0").HasDiagnosticAtAllMarkers(code, DiagnosticIds.AccessPropertyExplicitlySet);
        }

        [Test]
        [TestCase("EnumAndInterfaceObjectBeforeRuntime7")]
        public async Task NoDiagnosticWithManifestRuntime(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithRuntime("6.0").NoDiagnosticAtAllMarkers(code, DiagnosticIds.AccessPropertyExplicitlySet);
        }

        private AnalyzerTestFixture CreateFixtureWithRuntime(string runtime) =>
            RoslynFixtureFactory.Create<Analyzers.AccessPropertyExplicitlySet>(
                new AnalyzerTestFixtureConfig
                {
                    RuleSetPath = Path.Combine(_testCasePath, $"{nameof(AccessPropertyExplicitlySet)}.ruleset.json"),
                    FileSystem = new MemoryFileSystem(new Dictionary<string, byte[]>
                    {
                        { "app.json", Encoding.UTF8.GetBytes($$"""{ "runtime": "{{runtime}}" }""") }
                    })
                });
    }
}