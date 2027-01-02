using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class UseIsEmptyMethodInsteadOfCount : NavCodeAnalysisBase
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
                    "Rules", nameof(UseIsEmptyMethodInsteadOfCount));
        }

        [Test]
        [TestCase("OneGreaterThanRecordCount")]
        [TestCase("RecordCountEqualsZero")]
        [TestCase("RecordCountGreaterThanOrEqualZero")]
        [TestCase("RecordCountGreaterThanZero")]
        [TestCase("RecordCountLessThanOne")]
        [TestCase("RecordCountLessThanOrEqualZero")]
        [TestCase("RecordCountLessThanZero")]
        [TestCase("RecordCountNotEqualsZero")]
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
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseIsEmptyMethodInsteadOfCount);
        }

        [Test]
        [TestCase("RecordCountEqualsOne")]
        [TestCase("RecordTemporaryCountEqualsZero")]
        [TestCase("CountOnCollections")]
        [TestCase("CountUserProcedureInCodeunit")]
        [TestCase("CountUserProcedureInTable")]
        [TestCase("CountRecordRef")]
        [TestCase("CountPageSourceTableTemporaryRec")]
        [TestCase("CountPageSourceTableTemporaryBareSelf")]
        [TestCase("CountReportDataItemUseTemporaryNamed")]
        [TestCase("CountReportDataItemUseTemporaryBareSelf")]
        [TestCase("CountXmlPortElementUseTemporary")]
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
        [TestCase("CountMathOperatorNamedVariable")]
        [TestCase("CountMathOperatorRecSelf")]
        [TestCase("CountMathOperatorBareSelf")]
        [TestCase("CountMathOperatorThisSelf")]
        [TestCase("CountMathOperatorRecSelfInTableExtension")]
        [TestCase("CountMathOperatorBareSelfInTableExtension")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CountTableTypeTemporaryThisSelf",
                    "CountTableTypeTemporaryThisSelfInTableExtension",
                    "CountTableTypeTemporaryPageThisRec",
                    "CountMathOperatorThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "CountTableTypeTemporaryRecSelfInTableExtension",
                    "CountTableTypeTemporaryBareSelfInTableExtension",
                    "CountTableTypeTemporaryPageExtensionRec",
                    "CountTableTypeTemporaryPageExtensionBareSelf",
                    "CountMathOperatorRecSelfInTableExtension",
                    "CountMathOperatorBareSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseIsEmptyMethodInsteadOfCount);
        }
    }
}