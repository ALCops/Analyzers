using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class TryFunctionDatabaseWrite : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private AnalyzerTestFixture _potentialFixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                "Rules", nameof(TryFunctionDatabaseWrite));

            _fixture = RoslynFixtureFactory.Create<Analyzers.TryFunctionDatabaseWrite>();
            _potentialFixture = RoslynFixtureFactory.Create<Analyzers.TryFunctionDatabaseWrite>(
                new AnalyzerTestFixtureConfig
                {
                    RuleSetPath = Path.Combine(_testCasePath, $"{nameof(TryFunctionDatabaseWrite)}.ruleset.json")
                });
        }

        [Test]
        [TestCase("DirectDatabaseModifications")]
        [TestCase("WithoutParentheses")]
        [TestCase("ImplicitRec")]
        [TestCase("WriteArrayElement")]
        [TestCase("WriteBareSelfInTableExtension")]
        [TestCase("WriteDataItemNamed")]
        [TestCase("WriteDataItemThis")]
        [TestCase("WriteNamespacedNamedVariable")]
        [TestCase("WritePageBareSelf")]
        [TestCase("WritePageExtensionBareSelf")]
        [TestCase("WritePageExtensionRec")]
        [TestCase("WritePageRec")]
        [TestCase("WritePageThisRec")]
        [TestCase("WritePropertySyntax")]
        [TestCase("WritePropertySyntaxBareSelf")]
        [TestCase("WritePropertySyntaxThisSelf")]
        [TestCase("WriteRecSelf")]
        [TestCase("WriteRecSelfInTableExtension")]
        [TestCase("WriteReportBodyBareSelf")]
        [TestCase("WriteReportBodyRec")]
        [TestCase("WriteReportExtensionDataItemNamed")]
        [TestCase("WriteReturnValue")]
        [TestCase("WriteRequestPageBareSelf")]
        [TestCase("WriteRequestPageRec")]
        [TestCase("WriteRequestPageThisRec")]
        [TestCase("WriteTemporaryPageExtensionRec")]
        [TestCase("WriteTemporaryReportBodyRec")]
        [TestCase("WriteTemporaryRequestPageRec")]
        [TestCase("WriteTemporaryXmlPortBodyRec")]
        [TestCase("WriteTemporaryXmlPortRequestPageRec")]
        [TestCase("WriteThisGlobalVariable")]
        [TestCase("WriteThisSelf")]
        [TestCase("WriteThisSelfInTableExtension")]
        [TestCase("WriteTruncatePropertySyntax")]
        [TestCase("WriteWithBlockBareSelf")]
        [TestCase("WriteXmlPortElementNamed")]
        [TestCase("WriteXmlPortRequestPageRec")]
        public async Task HasDatabaseWrite(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "WriteBareSelfInTableExtension",
                    "WritePageExtensionBareSelf",
                    "WritePageExtensionRec",
                    "WriteRecSelfInTableExtension",
                    "WriteReportExtensionDataItemNamed",
                    "WriteTemporaryPageExtensionRec",
                    "WriteThisSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "WriteDataItemThis",
                    "WritePageThisRec",
                    "WritePropertySyntaxThisSelf",
                    "WriteRequestPageThisRec",
                    "WriteThisGlobalVariable",
                    "WriteThisSelf",
                    "WriteThisSelfInTableExtension",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["DirectDatabaseModifications", "WriteTruncatePropertySyntax"],
                testCase,
                "16.0",
                "Record.Truncate is not available before AL version 16.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "HasDiagnostic", $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TryFunctionDatabaseWrite);
        }

        [Test]
        [TestCase("PotentialDatabaseModifications")]
        [TestCase("CallBareSelf")]
        [TestCase("CallBareSelfInTableExtension")]
        [TestCase("CallNamedVariable")]
        [TestCase("CallNamespacedNamedVariable")]
        [TestCase("CallPageRec")]
        [TestCase("CallPageThisRec")]
        [TestCase("CallPropertySyntax")]
        [TestCase("CallRecSelf")]
        [TestCase("CallRecSelfInTableExtension")]
        [TestCase("CallTemporaryRecord")]
        [TestCase("CallThisSelf")]
        [TestCase("CallThisSelfInCodeunit")]
        [TestCase("CallThisSelfInTableExtension")]
        [TestCase("CallThisSelfPropertySyntax")]
        [TestCase("ValidateBareSelf")]
        [TestCase("ValidateRecSelf")]
        [TestCase("ValidateThisSelf")]
        public async Task HasPotentialModification(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CallBareSelfInTableExtension",
                    "CallRecSelfInTableExtension",
                    "CallThisSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "CallPageThisRec",
                    "CallThisSelf",
                    "CallThisSelfInCodeunit",
                    "CallThisSelfInTableExtension",
                    "CallThisSelfPropertySyntax",
                    "ValidateThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "HasDiagnostic", $"{testCase}.al"))
                .ConfigureAwait(false);

            _potentialFixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TryFunctionPotentialDatabaseWrite);
        }

        [Test]
        [TestCase("PotentialDatabaseModifications")]
        public async Task PotentialModificationIsDisabledByDefault(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "HasDiagnostic", $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TryFunctionPotentialDatabaseWrite);
        }

        [Test]
        [TestCase("SafeMethods")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("OutsideTryFunction")]
        [TestCase("ObsoleteTryFunction")]
        [TestCase("TemporaryRecord")]
        [TestCase("PageTemporarySourceTable")]
        [TestCase("NonRecordBuiltIns")]
        [TestCase("WriteInConditionalExpression")]
        [TestCase("WriteRecordRef")]
        [TestCase("WriteTemporaryDataItemNamed")]
        [TestCase("WriteTemporaryPageBareSelf")]
        [TestCase("WriteTemporaryPageThisRec")]
        [TestCase("WriteTemporaryTableBareSelf")]
        [TestCase("WriteTemporaryTableBareSelfInTableExtension")]
        [TestCase("WriteTemporaryTableRecSelf")]
        [TestCase("WriteTemporaryTableRecSelfInTableExtension")]
        [TestCase("WriteTemporaryTableThisSelf")]
        [TestCase("WriteTemporaryTableThisSelfInTableExtension")]
        [TestCase("WriteTemporaryXmlPortElementNamed")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["WriteInConditionalExpression"],
                testCase,
                "14.0",
                "The conditional expression requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "WriteTemporaryTableBareSelfInTableExtension",
                    "WriteTemporaryTableRecSelfInTableExtension",
                    "WriteTemporaryTableThisSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "WriteTemporaryPageThisRec",
                    "WriteTemporaryTableThisSelf",
                    "WriteTemporaryTableThisSelfInTableExtension",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TryFunctionDatabaseWrite);
            _potentialFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TryFunctionPotentialDatabaseWrite);
        }
    }
}
