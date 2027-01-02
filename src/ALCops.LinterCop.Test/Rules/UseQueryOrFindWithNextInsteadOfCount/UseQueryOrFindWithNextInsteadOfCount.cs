using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class UseQueryOrFindWithNextInsteadOfCount : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.AnalyzeCountMethod>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseQueryOrFindWithNextInsteadOfCount));
        }

        [Test]
        [TestCase("RecordCountEqualsOne")]
        [TestCase("RecordCountGreaterThanOne")]
        [TestCase("RecordCountGreaterThanOrEqualOne")]
        [TestCase("RecordCountLessThanOrEqualZero")]
        [TestCase("RecordCountLessThanTwo")]
        [TestCase("RecordCountNotEqualsOne")]
        [TestCase("TwoGreaterThanRecordCount")]
        [TestCase("CountRecSelf")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("CountBareSelf")]
        [TestCase("CountThisSelf")]
        [TestCase("CountRecSelfInTableExtension")]
        [TestCase("CountBareSelfInTableExtension")]
        [TestCase("CountThisSelfInTableExtension")]
        [TestCase("CountOnRunRec")]
        [TestCase("CountOnRunBareSelf")]
        [TestCase("CountPageRec")]
        [TestCase("CountPageBareSelf")]
        [TestCase("CountPageThisRec")]
        [TestCase("CountPageExtensionRec")]
        [TestCase("CountPageExtensionBareSelf")]
        [TestCase("CountRequestPageRec")]
        [TestCase("CountRequestPageBareSelf")]
        [TestCase("CountRequestPageThisRec")]
        [TestCase("CountReportDataItemNamed")]
        [TestCase("CountReportDataItemBareSelf")]
        [TestCase("CountReportExtensionDataItemNamed")]
        [TestCase("CountReportExtensionDataItemBareSelf")]
        [TestCase("CountXmlPortElementNamed")]
        [TestCase("CountNamespacedNamedVariable")]
        [TestCase("CountWithoutParenthesesNamedVariable")]
        [TestCase("CountWithoutParenthesesBareSelf")]
        [TestCase("CountLiteralOnLeftRecSelf")]
        [TestCase("CountLiteralOnLeftBareSelf")]
        [TestCase("CountPageExtensionSourceTableTemporary")]
        [TestCase("CountRequestPageSourceTableTemporary")]
        [TestCase("CountParenthesizedNamedVariable")]
        [TestCase("CountParenthesizedRecSelf")]
        [TestCase("CountParenthesizedBareSelf")]
        [TestCase("CountParenthesizedThisSelf")]
        [TestCase("CountParenthesizedRecSelfInTableExtension")]
        [TestCase("CountParenthesizedBareSelfInTableExtension")]
        [TestCase("CountParenthesizedOnRunRec")]
        [TestCase("CountParenthesizedPageRec")]
        [TestCase("CountKeywordAsWordNamedVariable")]
        [TestCase("CountKeywordAsWordRecSelf")]
        [TestCase("CountKeywordAsWordBareSelf")]
        [TestCase("CountKeywordAsWordBareSelfInTableExtension")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CountThisSelf",
                    "CountThisSelfInTableExtension",
                    "CountPageThisRec",
                    "CountRequestPageThisRec",
                    "CountParenthesizedThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "CountRecSelfInTableExtension",
                    "CountBareSelfInTableExtension",
                    "CountPageExtensionRec",
                    "CountPageExtensionBareSelf",
                    "CountReportExtensionDataItemNamed",
                    "CountReportExtensionDataItemBareSelf",
                    "CountPageExtensionSourceTableTemporary",
                    "CountParenthesizedRecSelfInTableExtension",
                    "CountParenthesizedBareSelfInTableExtension",
                    "CountKeywordAsWordBareSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseQueryOrFindWithNextInsteadOfCount);
        }

        [Test]
        [TestCase("RecordCountEqualsTwo")]
        [TestCase("RecordCountMathOperator")]
        [TestCase("RecordTemporaryCountEqualsOne")]
        [TestCase("CountOnCollections")]
        [TestCase("CountUserProcedureInCodeunit")]
        [TestCase("CountUserProcedureInTable")]
        [TestCase("CountRecordRef")]
        [TestCase("CountPageSourceTableTemporaryRec")]
        [TestCase("CountPageSourceTableTemporaryBareSelf")]
        [TestCase("CountReportDataItemUseTemporaryNamed")]
        [TestCase("CountReportDataItemUseTemporaryBareSelf")]
        [TestCase("CountXmlPortElementUseTemporary")]
        [TestCase("CountRecSelfWithoutEntryNo")]
        [TestCase("CountBareSelfWithoutEntryNo")]
        [TestCase("CountBareSelfWithoutEntryNoInTableExtension")]
        [TestCase("CountTableTypeTemporaryNamedVariable")]
        [TestCase("CountTableTypeTemporaryRecSelf")]
        [TestCase("CountTableTypeTemporaryBareSelf")]
        [TestCase("CountTableTypeTemporaryThisSelf")]
        [TestCase("CountTableTypeTemporaryRecSelfInTableExtension")]
        [TestCase("CountTableTypeTemporaryBareSelfInTableExtension")]
        [TestCase("CountTableTypeTemporaryThisSelfInTableExtension")]
        [TestCase("CountTableTypeTemporaryOnRunRec")]
        [TestCase("CountTableTypeTemporaryOnRunBareSelf")]
        [TestCase("CountTableTypeTemporaryPageRec")]
        [TestCase("CountTableTypeTemporaryPageBareSelf")]
        [TestCase("CountTableTypeTemporaryPageThisRec")]
        [TestCase("CountTableTypeTemporaryPageExtensionRec")]
        [TestCase("CountTableTypeTemporaryPageExtensionBareSelf")]
        [TestCase("CountTableTypeTemporaryNamespacedNamedVariable")]
        [TestCase("CountKeywordInsideWordNamedVariable")]
        [TestCase("CountKeywordInsideWordRecSelf")]
        [TestCase("CountKeywordInsideWordBareSelf")]
        [TestCase("CountKeywordInsideWordBareSelfInTableExtension")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CountBareSelfWithoutEntryNoInTableExtension",
                    "CountTableTypeTemporaryRecSelfInTableExtension",
                    "CountTableTypeTemporaryBareSelfInTableExtension",
                    "CountTableTypeTemporaryPageExtensionRec",
                    "CountTableTypeTemporaryPageExtensionBareSelf",
                    "CountKeywordInsideWordBareSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "CountTableTypeTemporaryThisSelf",
                    "CountTableTypeTemporaryThisSelfInTableExtension",
                    "CountTableTypeTemporaryPageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseQueryOrFindWithNextInsteadOfCount);
        }
    }
}