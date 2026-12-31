using ALCops.LinterCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class BuiltInDateTimeMethod : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.BuiltInDateTimeMethod _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.BuiltInDateTimeMethod>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(BuiltInDateTimeMethod));
        }

        [Test]
        [TestCase("Date2DMY")]
        [TestCase("Date2DWY")]
        [TestCase("DT2Date")]
        [TestCase("DT2Time")]
        [TestCase("DT2XOnRecordField")]
        [TestCase("FormatHour")]
        [TestCase("FormatMillisecond")]
        [TestCase("FormatMinute")]
        [TestCase("FormatSecond")]
        [TestCase("FieldBareSelf")]
        [TestCase("FieldBareSelfInTableExtension")]
        [TestCase("FieldDataItemBareSelf")]
        [TestCase("FieldDataItemNamed")]
        [TestCase("FieldNamedValue")]
        [TestCase("FieldNamedValueThisSelf")]
        [TestCase("FieldNamespaced")]
        [TestCase("FieldOnRunBareSelf")]
        [TestCase("FieldOnRunRec")]
        [TestCase("FieldPageBareSelf")]
        [TestCase("FieldPageExtensionBareSelf")]
        [TestCase("FieldPageExtensionRec")]
        [TestCase("FieldPageRec")]
        [TestCase("FieldPageThisRec")]
        [TestCase("FieldQueryColumn")]
        [TestCase("FieldRecSelf")]
        [TestCase("FieldRecSelfInTableExtension")]
        [TestCase("FieldReportExtension")]
        [TestCase("FieldRequestPageBareSelf")]
        [TestCase("FieldRequestPageRec")]
        [TestCase("FieldRequestPageThisRec")]
        [TestCase("FieldThisSelf")]
        [TestCase("FieldThisSelfInTableExtension")]
        [TestCase("FieldXmlPortElement")]
        [TestCase("FieldXmlPortRequestPageRec")]
        [TestCase("ProcedureCallBareSelf")]
        [TestCase("ProcedureCallBareSelfInTable")]
        [TestCase("ProcedureCallBareSelfInTableExtension")]
        [TestCase("ProcedureCallNamedVariable")]
        [TestCase("ProcedureCallOnRunRec")]
        [TestCase("ProcedureCallPageRec")]
        [TestCase("ProcedureCallRecSelfInTable")]
        [TestCase("ProcedureCallRecSelfInTableExtension")]
        [TestCase("ProcedureCallThisSelf")]
        [TestCase("ProcedureCallThisSelfInTable")]
        [TestCase("ProcedureCallThisSelfInTableExtension")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["FieldBareSelfInTableExtension",
                 "FieldPageExtensionBareSelf",
                 "FieldPageExtensionRec",
                 "FieldRecSelfInTableExtension",
                 "FieldReportExtension",
                 "ProcedureCallBareSelfInTableExtension",
                 "ProcedureCallRecSelfInTableExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["FieldNamedValueThisSelf",
                 "FieldPageThisRec",
                 "FieldRequestPageThisRec",
                 "FieldThisSelf",
                 "FieldThisSelfInTableExtension",
                 "ProcedureCallThisSelf",
                 "ProcedureCallThisSelfInTable",
                 "ProcedureCallThisSelfInTableExtension"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.BuiltInDateTimeMethod);
        }

        [Test]
        [TestCase("VariantDT2Date")]
        [TestCase("VariantDT2Time")]
        [TestCase("VariantDate2DMY")]
        [TestCase("VariantDate2DWY")]
        [TestCase("VariantFormat")]
        [TestCase("RecRefFieldRefDT2DateTime")]
        [TestCase("FieldRefValueChained")]
        [TestCase("FormatFieldRefValue")]
        [TestCase("Date2DWYYear")]
        [TestCase("DynamicValueProcedureCall")]
        [TestCase("DynamicValueProcedureCallThisSelf")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["DynamicValueProcedureCallThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.BuiltInDateTimeMethod);
        }

        [Test]
        [TestCase("Date2DMY_Day")]
        [TestCase("Date2DMY_Month")]
        [TestCase("Date2DMY_Year")]
        [TestCase("Date2DWY_DayOfWeek")]
        [TestCase("Date2DWY_WeekNo")]
        [TestCase("DT2Date")]
        [TestCase("DT2Time")]
        [TestCase("Format_Hour")]
        [TestCase("Format_Minute")]
        [TestCase("Format_Second")]
        [TestCase("Format_Millisecond")]
        [TestCase("ActiveConditionalDirectiveAroundStatement")]
        [TestCase("BinaryExpression")]
        [TestCase("CommentAroundCall")]
        [TestCase("CommentInsideCall")]
        [TestCase("ConditionalExpression")]
        [TestCase("DocumentationCommentInsideCall")]
        [TestCase("FieldBareSelf")]
        [TestCase("FieldNamedVariable")]
        [TestCase("FieldPageControl")]
        [TestCase("FieldRecSelf")]
        [TestCase("FieldThisSelf")]
        [TestCase("InactiveConditionalDirectiveAroundStatement")]
        [TestCase("LineCommentBeforeLastArgument")]
        [TestCase("LineCommentInsideCall")]
        [TestCase("ParenthesizedExpression")]
        [TestCase("PragmaAroundStatement")]
        [TestCase("ProcedureCallBareSelf")]
        [TestCase("ProcedureCallNamedVariable")]
        [TestCase("ProcedureCallThisSelf")]
        [TestCase("RegionAroundStatement")]
        [TestCase("SingleLineDocumentationCommentInsideCall")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["FieldThisSelf",
                 "ProcedureCallThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["ConditionalExpression"],
                testCase,
                "14.0",
                "Conditional expressions require runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<BuiltInDateTimeMethodCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.BuiltInDateTimeMethod);
        }

        [Test]
        [TestCase("CommentsBeforeLastArgument")]
        [TestCase("CommentsOnOwnLine")]
        [TestCase("NestedCalls")]
        [TestCase("OneDocument")]
        public Task HasFixAll(string testCase) => TestFixAllAsync(testCase, FixAllScope.Document);

        [Test]
        [TestCase("TwoDocuments")]
        public Task HasFixAllInProject(string testCase) => TestFixAllAsync(testCase, FixAllScope.Project);

        [Test]
        [TestCase("ActiveConditionalDirectiveInsideCall")]
        [TestCase("InactiveConditionalDirectiveInsideCall")]
        [TestCase("PragmaInsideCall")]
        [TestCase("RegionInsideCall")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<BuiltInDateTimeMethodCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.BuiltInDateTimeMethod);
        }

        private async Task TestFixAllAsync(string testCase, FixAllScope scope)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<BuiltInDateTimeMethodCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.BuiltInDateTimeMethod,
                equivalenceKey: nameof(BuiltInDateTimeMethodCodeFixProvider),
                scope: scope);
        }
    }
}
