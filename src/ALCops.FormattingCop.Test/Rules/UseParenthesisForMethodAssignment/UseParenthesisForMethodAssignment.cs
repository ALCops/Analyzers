using ALCops.FormattingCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.FormattingCop.Test
{
    public class UseParenthesisForMethodAssignment : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.UseParenthesisForMethodAssignment _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UseParenthesisForMethodAssignment>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseParenthesisForMethodAssignment));
        }

        [Test]
        [TestCase("BuiltInMethod")]
        [TestCase("BuiltInMethodOnXmlport")]
        [TestCase("UserProcedure")]
        [TestCase("SetterCallNamedVariable")]
        [TestCase("SetterCallRecSelf")]
        [TestCase("SetterCallRecSelfInTableExtension")]
        [TestCase("SetterCallBareSelf")]
        [TestCase("SetterCallBareSelfInTableExtension")]
        [TestCase("SetterCallThisSelf")]
        [TestCase("SetterCallThisSelfInTableExtension")]
        [TestCase("SetterCallOnRunRec")]
        [TestCase("SetterCallOnRunBare")]
        [TestCase("SetterCallPageRec")]
        [TestCase("SetterCallPageBare")]
        [TestCase("SetterCallPageThisRec")]
        [TestCase("SetterCallPageExtensionRec")]
        [TestCase("SetterCallPageExtensionBare")]
        [TestCase("SetterCallRequestPageRec")]
        [TestCase("SetterCallRequestPageBare")]
        [TestCase("SetterCallRequestPageThisRec")]
        [TestCase("SetterCallReportExtensionRequestPageNamed")]
        [TestCase("SetterCallDataItemNamed")]
        [TestCase("SetterCallDataItemBare")]
        [TestCase("SetterCallDataItemNestedBare")]
        [TestCase("SetterCallXmlportElementNamed")]
        [TestCase("SetterCallNamespaced")]
        [TestCase("UserProcedureBareInCodeunit")]
        [TestCase("UserProcedureThisInCodeunit")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "SetterCallRecSelfInTableExtension",
                    "SetterCallBareSelfInTableExtension",
                    "SetterCallPageExtensionRec",
                    "SetterCallPageExtensionBare",
                    "SetterCallReportExtensionRequestPageNamed",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "SetterCallThisSelf",
                    "SetterCallThisSelfInTableExtension",
                    "SetterCallPageThisRec",
                    "SetterCallRequestPageThisRec",
                    "UserProcedureThisInCodeunit",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseParenthesisForMethodAssignment);
        }

        [Test]
        [TestCase("AlreadyParenthesised")]
        [TestCase("FieldAndVariableAssignment")]
        [TestCase("AlreadyParenthesisedRecSelf")]
        [TestCase("AlreadyParenthesisedBareSelf")]
        [TestCase("AlreadyParenthesisedThisSelf")]
        [TestCase("FieldAssignmentRecSelf")]
        [TestCase("FieldAssignmentBareSelf")]
        [TestCase("FieldAssignmentThisSelf")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "AlreadyParenthesisedThisSelf",
                    "FieldAssignmentThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                 .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseParenthesisForMethodAssignment);
        }

        [Test]
        [TestCase("BuiltInMethod")]
        [TestCase("UserProcedure")]
        [TestCase("BuiltInMethodRecSelf")]
        [TestCase("BuiltInMethodBareSelf")]
        [TestCase("BuiltInMethodThisSelf")]
        [TestCase("UserProcedureRecSelf")]
        [TestCase("UserProcedureBareSelf")]
        [TestCase("UserProcedureThisSelf")]
        [TestCase("BeforeLineComment")]
        [TestCase("AfterLeadingComment")]
        [TestCase("BeforeElse")]
        [TestCase("BeforeElseWithLineComment")]
        [TestCase("BeforeEnd")]
        [TestCase("BeforeEndWithLineComment")]
        [TestCase("TargetBeforeBlockComment")]
        [TestCase("SourceAfterBlockComment")]
        [TestCase("SourceAfterLineComment")]
        [TestCase("SourceBeforeBlockComment")]
        [TestCase("ComplexValue")]
        [TestCase("MultilineValue")]
        [TestCase("ActiveIfDirective")]
        [TestCase("InactiveIfDirective")]
        [TestCase("PragmaWarning")]
        [TestCase("PragmaWarningBeforeEnd")]
        [TestCase("Region")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "BuiltInMethodThisSelf",
                    "UserProcedureThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            CreateCodeFixFixture().TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.UseParenthesisForMethodAssignment);
        }

        [Test]
        [TestCase("ActiveIfDirectiveBeforeSource")]
        [TestCase("InactiveIfDirectiveBeforeSource")]
        [TestCase("PragmaWarningBeforeSource")]
        [TestCase("RegionBeforeSource")]
        [TestCase("ActiveIfDirectiveAfterSourceWithoutSemicolon")]
        [TestCase("InactiveIfDirectiveAfterSourceWithoutSemicolon")]
        [TestCase("ElseBranchAfterSourceWithoutSemicolon")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateCodeFixFixture().NoCodeFix(code, DiagnosticDescriptors.UseParenthesisForMethodAssignment);
        }

        [Test]
        [TestCase("TableAndCodeunit")]
        public async Task HasFixAll(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            CreateCodeFixFixture().TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseParenthesisForMethodAssignment,
                equivalenceKey: nameof(UseParenthesisForMethodAssignmentCodeFix));
        }

        [Test]
        [TestCase("TableAndCodeunitAcrossDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            CreateCodeFixFixture().TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseParenthesisForMethodAssignment,
                equivalenceKey: nameof(UseParenthesisForMethodAssignmentCodeFix),
                scope: FixAllScope.Project);
        }

        private static CodeFixTestFixture CreateCodeFixFixture() =>
            RoslynFixtureFactory.Create<UseParenthesisForMethodAssignmentCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });
    }
}
