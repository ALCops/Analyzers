using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class AutoCalcFieldsOnlyOnFlowFields : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.AutoCalcFieldsOnlyOnFlowFields>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(AutoCalcFieldsOnlyOnFlowFields));
        }

        [Test]
        [TestCase("SetAutoCalcFields")]
        [TestCase("NamedVariableBareArgument")]
        [TestCase("RecSelf")]
        [TestCase("BareSelf")]
        [TestCase("ThisSelf")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("RecSelfExtensionFieldInTableExtension")]
        [TestCase("BareSelfInTableExtension")]
        [TestCase("BareSelfExtensionFieldInTableExtension")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("OnRunRec")]
        [TestCase("OnRunBareSelf")]
        [TestCase("PageRec")]
        [TestCase("PageBareSelf")]
        [TestCase("PageThisRec")]
        [TestCase("PageExtensionRec")]
        [TestCase("PageExtensionBareSelf")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("RequestPageThisRec")]
        [TestCase("XmlPortRequestPageRec")]
        [TestCase("XmlPortRequestPageBareSelf")]
        [TestCase("XmlPortBodyRequestPageRec")]
        [TestCase("ReportBodyRequestPageRec")]
        [TestCase("ReportExtensionRequestPageNamedVariable")]
        [TestCase("ReportDataItemNamed")]
        [TestCase("ReportDataItemBareSelf")]
        [TestCase("ReportExtensionDataItemNamed")]
        [TestCase("ReportExtensionDataItemBareSelf")]
        [TestCase("XmlPortElementNamed")]
        [TestCase("ArrayElement")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("PropertySyntax")]
        [TestCase("ReturnValueBareArgument")]
        [TestCase("NamedVariableBareArgumentSameNameInOwnTable")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ThisSelf",
                    "ThisSelfInTableExtension",
                    "PageThisRec",
                    "RequestPageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");
            SkipTestIfVersionIsTooLow(
                [
                    "RecSelfInTableExtension",
                    "RecSelfExtensionFieldInTableExtension",
                    "BareSelfInTableExtension",
                    "BareSelfExtensionFieldInTableExtension",
                    "PageExtensionRec",
                    "PageExtensionBareSelf",
                    "ReportExtensionDataItemNamed",
                    "ReportExtensionDataItemBareSelf",
                    "ReportExtensionRequestPageNamedVariable",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.AutoCalcFieldsOnlyOnFlowFields);
        }

        [Test]
        [TestCase("SetAutoCalcFields")]
        [TestCase("NamedVariableBareArgument")]
        [TestCase("RecSelf")]
        [TestCase("BareSelf")]
        [TestCase("ThisSelf")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("RecSelfExtensionFieldInTableExtension")]
        [TestCase("BareSelfInTableExtension")]
        [TestCase("BareSelfExtensionFieldInTableExtension")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("OnRunRec")]
        [TestCase("OnRunBareSelf")]
        [TestCase("PageRec")]
        [TestCase("PageBareSelf")]
        [TestCase("PageThisRec")]
        [TestCase("PageExtensionRec")]
        [TestCase("PageExtensionBareSelf")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("RequestPageThisRec")]
        [TestCase("XmlPortRequestPageRec")]
        [TestCase("XmlPortRequestPageBareSelf")]
        [TestCase("XmlPortBodyRequestPageRec")]
        [TestCase("ReportBodyRequestPageRec")]
        [TestCase("ReportExtensionRequestPageNamedVariable")]
        [TestCase("ReportDataItemNamed")]
        [TestCase("ReportDataItemBareSelf")]
        [TestCase("ReportExtensionDataItemNamed")]
        [TestCase("ReportExtensionDataItemBareSelf")]
        [TestCase("XmlPortElementNamed")]
        [TestCase("ArrayElement")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("NamedVariableBareArgumentSameNameInOwnTable")]
        [TestCase("RecordRefFieldNumberInField")]
        [TestCase("UserProcedure")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ThisSelf",
                    "ThisSelfInTableExtension",
                    "PageThisRec",
                    "RequestPageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");
            SkipTestIfVersionIsTooLow(
                [
                    "RecSelfInTableExtension",
                    "RecSelfExtensionFieldInTableExtension",
                    "BareSelfInTableExtension",
                    "BareSelfExtensionFieldInTableExtension",
                    "PageExtensionRec",
                    "PageExtensionBareSelf",
                    "ReportExtensionDataItemNamed",
                    "ReportExtensionDataItemBareSelf",
                    "ReportExtensionRequestPageNamedVariable",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");
            SkipTestIfVersionIsTooLow(
                ["RecordRefFieldNumberInField"],
                testCase,
                "15.0",
                "RecordRef.SetAutoCalcFields requires runtime version 15.0.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.AutoCalcFieldsOnlyOnFlowFields);
        }
    }
}