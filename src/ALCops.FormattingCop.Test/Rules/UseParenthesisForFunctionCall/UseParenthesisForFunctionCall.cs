using ALCops.FormattingCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.FormattingCop.Test
{
    public class UseParenthesisForFunctionCall : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.UseParenthesisForFunctionCall _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UseParenthesisForFunctionCall>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseParenthesisForFunctionCall));
        }

        [Test]
        [TestCase("NoBrackets")]
        [TestCase("RecordCallNamedVariable")]
        [TestCase("RecordCallRecSelf")]
        [TestCase("RecordCallRecSelfInTableExtension")]
        [TestCase("RecordCallBareSelf")]
        [TestCase("RecordCallBareSelfInTableExtension")]
        [TestCase("RecordCallThisSelf")]
        [TestCase("RecordCallThisSelfInTableExtension")]
        [TestCase("RecordCallOnRunRec")]
        [TestCase("RecordCallOnRunBare")]
        [TestCase("RecordCallPageRec")]
        [TestCase("RecordCallRequestPageRec")]
        [TestCase("RecordCallPageExtensionRec")]
        [TestCase("RecordCallPageBare")]
        [TestCase("RecordCallRequestPageBare")]
        [TestCase("RecordCallPageExtensionBare")]
        [TestCase("RecordCallPageThisRec")]
        [TestCase("RecordCallRequestPageThisRec")]
        [TestCase("RecordCallDataItemNamed")]
        [TestCase("RecordCallDataItemBare")]
        [TestCase("RecordCallDataItemNestedBare")]
        [TestCase("RecordCallXmlportElementNamed")]
        [TestCase("RecordCallReportExtensionRequestPageNamed")]
        [TestCase("RecordCallNamespaced")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RecordCallRecSelfInTableExtension",
                    "RecordCallBareSelfInTableExtension",
                    "RecordCallPageExtensionRec",
                    "RecordCallPageExtensionBare",
                    "RecordCallReportExtensionRequestPageNamed",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "RecordCallThisSelf",
                    "RecordCallThisSelfInTableExtension",
                    "RecordCallPageThisRec",
                    "RecordCallRequestPageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseParenthesisForFunctionCall);
        }

        [Test]
        [TestCase("Brackets")]
        [TestCase("UserProcedureBareSelf")]
        [TestCase("UserProcedureRecSelf")]
        [TestCase("UserProcedureThisSelf")]
        [TestCase("UserProcedureNamedVariable")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "UserProcedureThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                 .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseParenthesisForFunctionCall);
        }

        [Test]
        [TestCase("CurrentDateTime")]
        [TestCase("CompanyName")]
        [TestCase("TableCaption")]
        [TestCase("RecordCallRecSelf")]
        [TestCase("RecordCallBareSelf")]
        [TestCase("RecordCallThisSelf")]
        [TestCase("RecSelfInIfCondition")]
        [TestCase("RecSelfBeforeElse")]
        [TestCase("RecSelfBeforeEnd")]
        [TestCase("RecSelfBeforeBlockComment")]
        [TestCase("RecSelfBeforeLineComment")]
        [TestCase("RecSelfAfterLeadingComment")]
        [TestCase("BareSelfInIfCondition")]
        [TestCase("BareSelfBeforeElse")]
        [TestCase("BareSelfBeforeEnd")]
        [TestCase("BareSelfBeforeBlockComment")]
        [TestCase("BareSelfBeforeLineComment")]
        [TestCase("BareSelfAfterLeadingComment")]
        [TestCase("ThisSelfBeforeLineComment")]
        [TestCase("RecSelfConditionInActiveIf")]
        [TestCase("RecSelfStatementInActiveIf")]
        [TestCase("RecSelfConditionInInactiveIf")]
        [TestCase("RecSelfStatementInInactiveIf")]
        [TestCase("RecSelfConditionInPragma")]
        [TestCase("RecSelfStatementInPragma")]
        [TestCase("RecSelfConditionInRegion")]
        [TestCase("RecSelfStatementInRegion")]
        [TestCase("BareSelfConditionInActiveIf")]
        [TestCase("BareSelfStatementInActiveIf")]
        [TestCase("BareSelfConditionInInactiveIf")]
        [TestCase("BareSelfStatementInInactiveIf")]
        [TestCase("BareSelfConditionInPragma")]
        [TestCase("BareSelfStatementInPragma")]
        [TestCase("BareSelfConditionInRegion")]
        [TestCase("BareSelfStatementInRegion")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RecordCallThisSelf",
                    "ThisSelfBeforeLineComment",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<UseParenthesisForFunctionCallCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.UseParenthesisForFunctionCall);
        }

        [Test]
        [TestCase("CustomerVendorRecordCalls")]
        public async Task HasFixAll(string testCase)
        {
            var (currentCode, expectedCode) = await ReadFixAllFixture(testCase).ConfigureAwait(false);

            CreateCodeFixFixture().TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseParenthesisForFunctionCall,
                equivalenceKey: nameof(UseParenthesisForFunctionCallCodeFix));
        }

        [Test]
        [TestCase("CustomerVendorAcrossDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            var (currentCode, expectedCode) = await ReadFixAllFixture(testCase).ConfigureAwait(false);

            CreateCodeFixFixture().TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseParenthesisForFunctionCall,
                equivalenceKey: nameof(UseParenthesisForFunctionCallCodeFix),
                scope: FixAllScope.Project);
        }

        [Test]
        [TestCase("CustomerVendorAcrossDocuments")]
        public async Task HasFixAllInProjectOnReparsedText(string testCase)
        {
            var (currentCode, expectedCode) = await ReadFixAllFixture(testCase).ConfigureAwait(false);

            CreateCodeFixFixture().TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseParenthesisForFunctionCall,
                equivalenceKey: nameof(UseParenthesisForFunctionCallCodeFix),
                scope: FixAllScope.Project,
                hostVerification: FixAllHostVerification.TextEditsOnReparsedText);
        }

        private static CodeFixTestFixture CreateCodeFixFixture() =>
            RoslynFixtureFactory.Create<UseParenthesisForFunctionCallCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

        private async Task<(string CurrentCode, string ExpectedCode)> ReadFixAllFixture(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            return (currentCode, expectedCode);
        }
    }
}