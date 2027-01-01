using RoslynTestKit;

namespace ALCops.DocumentationCop.Test
{
    public class WriteToFlowFieldRequiresComment : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.WriteToFlowFieldRequiresComment>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(WriteToFlowFieldRequiresComment));
        }

        [Test]
        [TestCase("Assignment")]
        [TestCase("Validate")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("ValidateBareSelf")]
        [TestCase("ValidateThisSelf")]
        [TestCase("AssignmentNamedVariable")]
        [TestCase("AssignmentBareSelf")]
        [TestCase("AssignmentThisSelf")]
        [TestCase("AssignmentRecSelfInTableExtension")]
        [TestCase("AssignmentBareSelfInTableExtension")]
        [TestCase("AssignmentThisSelfInTableExtension")]
        [TestCase("AssignmentTableNoOnRunRec")]
        [TestCase("AssignmentTableNoOnRunBareSelf")]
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
        [TestCase("ValidateNamedVariable")]
        [TestCase("ValidateRecSelfInTableExtension")]
        [TestCase("ValidateBareSelfInTableExtension")]
        [TestCase("ValidateThisSelfInTableExtension")]
        [TestCase("ValidateTableNoOnRunRec")]
        [TestCase("ValidateTableNoOnRunBareSelf")]
        [TestCase("ValidatePageRec")]
        [TestCase("ValidatePageBareSelf")]
        [TestCase("ValidatePageThisRec")]
        [TestCase("ValidatePageExtensionRec")]
        [TestCase("ValidatePageExtensionBareSelf")]
        [TestCase("ValidateRequestPageRec")]
        [TestCase("ValidateRequestPageBareSelf")]
        [TestCase("ValidateRequestPageThisRec")]
        [TestCase("ValidateReportDataItemNamed")]
        [TestCase("ValidateReportDataItemBareSelf")]
        [TestCase("ValidateReportExtensionDataItemNamed")]
        [TestCase("ValidateReportExtensionDataItemBareSelf")]
        [TestCase("ValidateXmlportElementNamed")]
        [TestCase("ValidateNamespacedQualifiedRecordVariable")]
        [TestCase("AssignmentTextIndex")]
        [TestCase("AssignmentCompound")]
        [TestCase("ValidateQualifiedArgument")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ValidateThisSelf",
                    "AssignmentThisSelf",
                    "AssignmentThisSelfInTableExtension",
                    "AssignmentPageThisRec",
                    "AssignmentRequestPageThisRec",
                    "ValidateThisSelfInTableExtension",
                    "ValidatePageThisRec",
                    "ValidateRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "AssignmentRecSelfInTableExtension",
                    "AssignmentBareSelfInTableExtension",
                    "AssignmentThisSelfInTableExtension",
                    "AssignmentPageExtensionRec",
                    "AssignmentPageExtensionBareSelf",
                    "AssignmentReportExtensionDataItemNamed",
                    "AssignmentReportExtensionDataItemBareSelf",
                    "ValidateRecSelfInTableExtension",
                    "ValidateBareSelfInTableExtension",
                    "ValidateThisSelfInTableExtension",
                    "ValidatePageExtensionRec",
                    "ValidatePageExtensionBareSelf",
                    "ValidateReportExtensionDataItemNamed",
                    "ValidateReportExtensionDataItemBareSelf"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.WriteToFlowFieldRequiresComment);
        }

        [Test]
        [TestCase("AssignmentWithLeadingComment")]
        [TestCase("AssignmentWithTrailingComment")]
        [TestCase("ValidateWithLeadingComment")]
        [TestCase("ValidateWithTrailingComment")]
        [TestCase("AssignmentNamedVariableWithComment")]
        [TestCase("AssignmentBareSelfWithComment")]
        [TestCase("AssignmentThisSelfWithComment")]
        [TestCase("AssignmentRecSelfInTableExtensionWithComment")]
        [TestCase("AssignmentBareSelfInTableExtensionWithComment")]
        [TestCase("AssignmentThisSelfInTableExtensionWithComment")]
        [TestCase("AssignmentTableNoOnRunRecWithComment")]
        [TestCase("AssignmentTableNoOnRunBareSelfWithComment")]
        [TestCase("AssignmentPageRecWithComment")]
        [TestCase("AssignmentPageBareSelfWithComment")]
        [TestCase("AssignmentPageThisRecWithComment")]
        [TestCase("AssignmentPageExtensionRecWithComment")]
        [TestCase("AssignmentPageExtensionBareSelfWithComment")]
        [TestCase("AssignmentRequestPageRecWithComment")]
        [TestCase("AssignmentRequestPageBareSelfWithComment")]
        [TestCase("AssignmentRequestPageThisRecWithComment")]
        [TestCase("AssignmentReportDataItemNamedWithComment")]
        [TestCase("AssignmentReportDataItemBareSelfWithComment")]
        [TestCase("AssignmentReportExtensionDataItemNamedWithComment")]
        [TestCase("AssignmentReportExtensionDataItemBareSelfWithComment")]
        [TestCase("AssignmentXmlportElementNamedWithComment")]
        [TestCase("AssignmentNamespacedQualifiedRecordVariableWithComment")]
        [TestCase("ValidateNamedVariableWithComment")]
        [TestCase("ValidateBareSelfWithComment")]
        [TestCase("ValidateThisSelfWithComment")]
        [TestCase("ValidateRecSelfInTableExtensionWithComment")]
        [TestCase("ValidateBareSelfInTableExtensionWithComment")]
        [TestCase("ValidateThisSelfInTableExtensionWithComment")]
        [TestCase("ValidateTableNoOnRunRecWithComment")]
        [TestCase("ValidateTableNoOnRunBareSelfWithComment")]
        [TestCase("ValidatePageRecWithComment")]
        [TestCase("ValidatePageBareSelfWithComment")]
        [TestCase("ValidatePageThisRecWithComment")]
        [TestCase("ValidatePageExtensionRecWithComment")]
        [TestCase("ValidatePageExtensionBareSelfWithComment")]
        [TestCase("ValidateRequestPageRecWithComment")]
        [TestCase("ValidateRequestPageBareSelfWithComment")]
        [TestCase("ValidateRequestPageThisRecWithComment")]
        [TestCase("ValidateReportDataItemNamedWithComment")]
        [TestCase("ValidateReportDataItemBareSelfWithComment")]
        [TestCase("ValidateReportExtensionDataItemNamedWithComment")]
        [TestCase("ValidateReportExtensionDataItemBareSelfWithComment")]
        [TestCase("ValidateXmlportElementNamedWithComment")]
        [TestCase("ValidateNamespacedQualifiedRecordVariableWithComment")]
        [TestCase("AssignmentTextIndexWithComment")]
        [TestCase("AssignmentCompoundWithComment")]
        [TestCase("ValidateQualifiedArgumentWithComment")]
        [TestCase("AssignmentNormalField")]
        [TestCase("ValidateNormalField")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "AssignmentThisSelfWithComment",
                    "AssignmentThisSelfInTableExtensionWithComment",
                    "AssignmentPageThisRecWithComment",
                    "AssignmentRequestPageThisRecWithComment",
                    "ValidateThisSelfWithComment",
                    "ValidateThisSelfInTableExtensionWithComment",
                    "ValidatePageThisRecWithComment",
                    "ValidateRequestPageThisRecWithComment"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "AssignmentRecSelfInTableExtensionWithComment",
                    "AssignmentBareSelfInTableExtensionWithComment",
                    "AssignmentThisSelfInTableExtensionWithComment",
                    "AssignmentPageExtensionRecWithComment",
                    "AssignmentPageExtensionBareSelfWithComment",
                    "AssignmentReportExtensionDataItemNamedWithComment",
                    "AssignmentReportExtensionDataItemBareSelfWithComment",
                    "ValidateRecSelfInTableExtensionWithComment",
                    "ValidateBareSelfInTableExtensionWithComment",
                    "ValidateThisSelfInTableExtensionWithComment",
                    "ValidatePageExtensionRecWithComment",
                    "ValidatePageExtensionBareSelfWithComment",
                    "ValidateReportExtensionDataItemNamedWithComment",
                    "ValidateReportExtensionDataItemBareSelfWithComment"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.WriteToFlowFieldRequiresComment);
        }
    }
}