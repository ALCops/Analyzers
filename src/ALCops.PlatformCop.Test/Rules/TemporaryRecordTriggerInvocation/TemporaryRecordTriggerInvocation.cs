using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class TemporaryRecordTriggerInvocation : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.TemporaryRecordTriggerInvocation _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.TemporaryRecordTriggerInvocation>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(TemporaryRecordTriggerInvocation));
        }

        [Test]
        [TestCase("TempVar")]
        [TestCase("RunTriggerArrayElement")]
        [TestCase("RunTriggerGlobalVariable")]
        [TestCase("RunTriggerNamedVariableInTable")]
        [TestCase("RunTriggerNamespaced")]
        [TestCase("RunTriggerPageBareSelf")]
        [TestCase("RunTriggerPageExtensionNamedVariable")]
        [TestCase("RunTriggerPageRec")]
        [TestCase("RunTriggerPageThisRec")]
        [TestCase("RunTriggerPageXRec")]
        [TestCase("RunTriggerParameter")]
        [TestCase("RunTriggerReportDataItemBareSelf")]
        [TestCase("RunTriggerReportDataItemNamed")]
        [TestCase("RunTriggerReportDataItemNestedBareSelf")]
        [TestCase("RunTriggerReportExtensionAddedDataItem")]
        [TestCase("RunTriggerReportExtensionDataItemBareSelf")]
        [TestCase("RunTriggerReportExtensionDataItemNamed")]
        [TestCase("RunTriggerReportExtensionRequestPageNamedVariable")]
        [TestCase("RunTriggerReturnValue")]
        [TestCase("RunTriggerThisGlobalVariable")]
        [TestCase("RunTriggerXmlPortElementNamed")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RunTriggerPageThisRec",
                    "RunTriggerThisGlobalVariable"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "RunTriggerPageExtensionNamedVariable",
                    "RunTriggerReportExtensionAddedDataItem",
                    "RunTriggerReportExtensionDataItemBareSelf",
                    "RunTriggerReportExtensionDataItemNamed",
                    "RunTriggerReportExtensionRequestPageNamedVariable"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TemporaryRecordTriggerInvocation);
        }

        [Test]
        [TestCase("TempVarImplicit")]
        [TestCase("TempVarExplicit")]
        [TestCase("TempTable")]
        [TestCase("TempTableExplicitTemp")]
        [TestCase("ValidateRecSelf")]
        [TestCase("ValidateBareSelf")]
        [TestCase("ValidateThisSelf")]
        [TestCase("RunTriggerBareSelfInTableExtension")]
        [TestCase("RunTriggerInsertWithSystemId")]
        [TestCase("RunTriggerOnRunBareSelf")]
        [TestCase("RunTriggerOnRunRec")]
        [TestCase("RunTriggerPageExtensionBareSelf")]
        [TestCase("RunTriggerPageExtensionRec")]
        [TestCase("RunTriggerPageRecOfTemporaryTable")]
        [TestCase("RunTriggerRecSelfInTableExtension")]
        [TestCase("RunTriggerRegularPageBareSelf")]
        [TestCase("RunTriggerRegularPageRec")]
        [TestCase("RunTriggerRegularReportDataItemBareSelf")]
        [TestCase("RunTriggerRegularReportDataItemNamed")]
        [TestCase("RunTriggerRegularXmlPortElementNamed")]
        [TestCase("RunTriggerReportBodyRequestPageRec")]
        [TestCase("RunTriggerReportDataItemNestedBareSelf")]
        [TestCase("RunTriggerRequestPageBareSelf")]
        [TestCase("RunTriggerRequestPageRec")]
        [TestCase("RunTriggerRequestPageThisRec")]
        [TestCase("RunTriggerThisSelfInTableExtension")]
        [TestCase("RunTriggerXmlPortRequestPageRec")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ValidateThisSelf",
                    "RunTriggerRequestPageThisRec",
                    "RunTriggerThisSelfInTableExtension"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "RunTriggerBareSelfInTableExtension",
                    "RunTriggerPageExtensionBareSelf",
                    "RunTriggerPageExtensionRec",
                    "RunTriggerRecSelfInTableExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TemporaryRecordTriggerInvocation);
        }
    }
}