using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class FlowFilterFieldAssignment : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.FlowFilterFieldAssignment>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(FlowFilterFieldAssignment));
        }

        [Test]
        [TestCase("AssignmentStatement")]
        [TestCase("CompoundAssignmentStatement")]
        [TestCase("AssignmentRecSelf")]
        [TestCase("AssignmentBareSelf")]
        [TestCase("AssignmentThisSelf")]
        [TestCase("AssignmentRecSelfInTableExtension")]
        [TestCase("AssignmentBareSelfInTableExtension")]
        [TestCase("AssignmentThisSelfInTableExtension")]
        [TestCase("AssignmentOnRunRec")]
        [TestCase("AssignmentOnRunBareSelf")]
        [TestCase("AssignmentPageRec")]
        [TestCase("AssignmentPageBareSelf")]
        [TestCase("AssignmentPageThisRec")]
        [TestCase("AssignmentPageExtensionRec")]
        [TestCase("AssignmentPageExtensionBareSelf")]
        [TestCase("AssignmentRequestPageRec")]
        [TestCase("AssignmentRequestPageBareSelf")]
        [TestCase("AssignmentRequestPageThisRec")]
        [TestCase("AssignmentReportDataItemNamed")]
        [TestCase("AssignmentReportDataItemBareSelf")]
        [TestCase("AssignmentReportExtensionDataItemNamed")]
        [TestCase("AssignmentReportExtensionDataItemBareSelf")]
        [TestCase("AssignmentXmlportElementNamed")]
        [TestCase("AssignmentNamespacedQualifiedRecordVariable")]
        [TestCase("AssignmentArrayElementNamedVariable")]
        [TestCase("AssignmentWithStatement")]
        [TestCase("AssignmentTextIndexNamedVariable")]
        [TestCase("AssignmentTextIndexRecSelf")]
        [TestCase("AssignmentTextIndexBareSelf")]
        [TestCase("AssignmentTextIndexThisSelf")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["AssignmentRecSelfInTableExtension",
                 "AssignmentBareSelfInTableExtension",
                 "AssignmentThisSelfInTableExtension",
                 "AssignmentPageExtensionRec",
                 "AssignmentPageExtensionBareSelf",
                 "AssignmentReportExtensionDataItemNamed",
                 "AssignmentReportExtensionDataItemBareSelf"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["AssignmentThisSelf",
                 "AssignmentThisSelfInTableExtension",
                 "AssignmentPageThisRec",
                 "AssignmentRequestPageThisRec",
                 "AssignmentTextIndexThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.FlowFilterFieldAssignment);
        }

        [Test]
        [TestCase("SetRange")]
        [TestCase("SetRangeRecSelf")]
        [TestCase("SetRangeBareSelf")]
        [TestCase("SetRangeThisSelf")]
        [TestCase("AssignmentNormalField")]
        [TestCase("AssignmentFlowField")]
        [TestCase("AssignmentNormalFieldSameNameAsFlowFilter")]
        [TestCase("AssignmentFromFlowFilter")]
        [TestCase("ForLoopVariable")]
        [TestCase("ForeachLoopVariable")]
        [TestCase("VarArgumentWrite")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["SetRangeThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.FlowFilterFieldAssignment);
        }
    }
}