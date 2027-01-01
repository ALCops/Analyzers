using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class SetRangeWithFilterOperators : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.SetRangeWithFilterOperators _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.SetRangeWithFilterOperators>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(SetRangeWithFilterOperators));
        }

        [Test]
        [TestCase("SetRangeWithFilterOperator")]
        [TestCase("SetRangeFilterOperatorInFromAndTo")]
        [TestCase("SetRangeRecSelf")]
        [TestCase("SetRangeBareSelf")]
        [TestCase("SetRangeBareSelfInFieldTrigger")]
        [TestCase("SetRangeThisSelf")]
        [TestCase("SetRangeRecSelfInTableExtension")]
        [TestCase("SetRangeBareSelfInTableExtension")]
        [TestCase("SetRangeThisSelfInTableExtension")]
        [TestCase("SetRangeTableNoOnRunRec")]
        [TestCase("SetRangeTableNoOnRunBare")]
        [TestCase("SetRangePageRec")]
        [TestCase("SetRangePageBare")]
        [TestCase("SetRangePageThisRec")]
        [TestCase("SetRangePageExtensionRec")]
        [TestCase("SetRangePageExtensionBare")]
        [TestCase("SetRangeRequestPageRec")]
        [TestCase("SetRangeRequestPageBare")]
        [TestCase("SetRangeRequestPageThisRec")]
        [TestCase("SetRangeDataItemNamed")]
        [TestCase("SetRangeDataItemBare")]
        [TestCase("SetRangeDataItemNestedBare")]
        [TestCase("SetRangeDataItemInReportExtension")]
        [TestCase("SetRangeRequestPageNamedVariableInReportExtension")]
        [TestCase("SetRangeXmlPortElementNamed")]
        [TestCase("SetRangeXmlPortRequestPageRec")]
        [TestCase("SetRangeNamespacedNamedVariable")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "SetRangeThisSelf",
                    "SetRangeThisSelfInTableExtension",
                    "SetRangePageThisRec",
                    "SetRangeRequestPageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "SetRangeRecSelfInTableExtension",
                    "SetRangeBareSelfInTableExtension",
                    "SetRangePageExtensionRec",
                    "SetRangePageExtensionBare",
                    "SetRangeDataItemInReportExtension",
                    "SetRangeRequestPageNamedVariableInReportExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.SetRangeWithFilterOperators);
        }

        [Test]
        [TestCase("SetFilterWithFilterOperator")]
        [TestCase("SetRangeWithoutFilterOperator")]
        [TestCase("SetRangeFieldRefVariable")]
        [TestCase("SetRangeQueryVariable")]
        [TestCase("UserProcedureNamedSetRange")]
        [TestCase("SetRangeBareSelfWithoutFilterOperator")]
        public async Task NoDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.SetRangeWithFilterOperators);
        }

        [Test]
        [TestCase("ReplaceSetRangeWithSetFilter")]
        [TestCase("ReplaceSetRangeWithSetFilterUsingRec")]
        [TestCase("SingleValue")]
        [TestCase("BareSelf")]
        [TestCase("ThisSelf")]
        [TestCase("BareSelfInTableExtension")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("TableNoOnRunBare")]
        [TestCase("TableNoOnRunRec")]
        [TestCase("PageBare")]
        [TestCase("PageRec")]
        [TestCase("PageThisRec")]
        [TestCase("DataItemBare")]
        [TestCase("DataItemNamed")]
        [TestCase("XmlPortElementNamed")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("BareSelfWithoutSemicolon")]
        [TestCase("NamedVariableWithoutSemicolon")]
        [TestCase("NamedVariableWithInnerComment")]
        [TestCase("BareSelfInActiveIfDirective")]
        [TestCase("BareSelfAfterInactiveIfDirective")]
        [TestCase("BareSelfInPragmaDirective")]
        [TestCase("BareSelfInRegionDirective")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ThisSelf",
                    "ThisSelfInTableExtension",
                    "PageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "BareSelfInTableExtension",
                    "RecSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            // TestCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the call.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.SetRangeWithFilterOperators);

            var fixture = RoslynFixtureFactory.Create<SetRangeWithFilterOperatorsCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.SetRangeWithFilterOperators);
        }

        [Test]
        [TestCase("FromToCall")]
        [TestCase("FromToCallWithVariableFrom")]
        [TestCase("PlaceholderWithoutValue")]
        [TestCase("SecondPlaceholderWithoutValue")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            // NoCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the call.
            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.SetRangeWithFilterOperators);

            var fixture = RoslynFixtureFactory.Create<SetRangeWithFilterOperatorsCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.SetRangeWithFilterOperators);
        }

        [Test]
        [TestCase("ReceiverForms")]
        [TestCase("FromToCallUnchanged")]
        public async Task HasFixAll(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<SetRangeWithFilterOperatorsCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.SetRangeWithFilterOperators,
                equivalenceKey: nameof(SetRangeWithFilterOperatorsCodeFix),
                scope: FixAllScope.Document);
        }

        [Test]
        [TestCase("ReceiverFormsInTwoDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<SetRangeWithFilterOperatorsCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.SetRangeWithFilterOperators,
                equivalenceKey: nameof(SetRangeWithFilterOperatorsCodeFix),
                scope: FixAllScope.Project);
        }
    }
}