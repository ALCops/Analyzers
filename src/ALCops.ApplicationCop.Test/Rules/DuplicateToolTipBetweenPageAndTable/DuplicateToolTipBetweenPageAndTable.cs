using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class DuplicateToolTipBetweenPageAndTable : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.TableFieldToolTip>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                        "Rules", nameof(DuplicateToolTipBetweenPageAndTable));
        }

        [Test]
        [TestCase("BareSelf")]
        [TestCase("BareSelfInPageExtension")]
        [TestCase("NamedVariable")]
        [TestCase("NamedVariableInPageExtension")]
        [TestCase("NamedVariableOtherTable")]
        [TestCase("NamedVariableOtherTableInPageExtension")]
        [TestCase("NamedVariableWithoutSourceTable")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("NamespacedRecSelf")]
        [TestCase("PageExtensionWithToolTip")]
        [TestCase("PageWithToolTip")]
        [TestCase("ThisSelf")]
        public async Task HasDiagnostic(string testCase)
        {
            RequireMinimumVersion(
                "13.0",
                "The ToolTip property on table fields requires runtime version 13.0.");

            SkipTestIfVersionIsTooLow(
                ["ThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateToolTipBetweenPageAndTable);
        }

        [Test]
        [TestCase("BareSelf")]
        [TestCase("BareSelfInPageExtension")]
        [TestCase("BareSelfInRequestPage")]
        [TestCase("DataItemInRequestPage")]
        [TestCase("NamedVariable")]
        [TestCase("NamedVariableInPageExtension")]
        [TestCase("NamedVariableInRequestPage")]
        [TestCase("NamedVariableInRequestPageExtension")]
        [TestCase("NamedVariableOtherTable")]
        [TestCase("NamedVariableOtherTableInPageExtension")]
        [TestCase("NamedVariableWithoutSourceTable")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("NamespacedRecSelf")]
        [TestCase("PageExtensionWithToolTip")]
        [TestCase("PageWithToolTip")]
        [TestCase("RecSelfInRequestPage")]
        [TestCase("ThisSelf")]
        public async Task NoDiagnostic(string testCase)
        {
            RequireMinimumVersion(
                "13.0",
                "The ToolTip property on table fields requires runtime version 13.0.");

            SkipTestIfVersionIsTooLow(
                ["ThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateToolTipBetweenPageAndTable);
        }
    }
}