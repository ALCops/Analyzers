using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class OperatorAndPlaceholderInFilterExpression : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.OperatorAndPlaceholderInFilterExpression _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.OperatorAndPlaceholderInFilterExpression>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(OperatorAndPlaceholderInFilterExpression));
        }

        [Test]
        [TestCase("SetFilter")]
        [TestCase("BareSelf")]
        [TestCase("BareSelfInTableExtension")]
        [TestCase("DataItemBareSelf")]
        [TestCase("DataItemNamed")]
        [TestCase("Namespaced")]
        [TestCase("NoValueArgument")]
        [TestCase("OnRunBareSelf")]
        [TestCase("OnRunRec")]
        [TestCase("PageBareSelf")]
        [TestCase("PageExtensionBareSelf")]
        [TestCase("PageExtensionRec")]
        [TestCase("PageRec")]
        [TestCase("PageThisRec")]
        [TestCase("ParenthesizedLiteral")]
        [TestCase("QueryVariable")]
        [TestCase("RecSelf")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("ReportExtension")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageThisRec")]
        [TestCase("ThisSelf")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("XmlPortElement")]
        [TestCase("XmlPortRequestPageBareSelf")]
        [TestCase("XmlPortRequestPageRec")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["BareSelfInTableExtension",
                 "PageExtensionBareSelf",
                 "PageExtensionRec",
                 "RecSelfInTableExtension",
                 "ReportExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["PageThisRec",
                 "RequestPageThisRec",
                 "ThisSelf",
                 "ThisSelfInTableExtension"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.OperatorAndPlaceholderInFilterExpression);
        }

        [Test]
        [TestCase("SetFilter")]
        [TestCase("CommentBesideLiteral")]
        [TestCase("FieldRefFilterArgument")]
        [TestCase("FieldRefValueArgument")]
        [TestCase("ParenthesizedLiteral")]
        [TestCase("UserDefinedProcedure")]
        [TestCase("UserDefinedProcedureThisSelf")]
        [TestCase("ValueArgument")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["UserDefinedProcedureThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.OperatorAndPlaceholderInFilterExpression);
        }

        [Test]
        [TestCase("SetFilter")]
        [TestCase("ActiveConditionalDirectiveAroundStatement")]
        [TestCase("BareSelf")]
        [TestCase("BareSelfWithoutSemicolon")]
        [TestCase("CommentsInsideCall")]
        [TestCase("InactiveConditionalDirectiveAroundStatement")]
        [TestCase("MultiLineCall")]
        [TestCase("MultipleValues")]
        [TestCase("Namespaced")]
        [TestCase("OnRunRec")]
        [TestCase("PageBareSelf")]
        [TestCase("ParenthesizedLiteral")]
        [TestCase("ParenthesizedLiteralNested")]
        [TestCase("ParenthesizedLiteralWithComments")]
        [TestCase("PragmaAroundStatement")]
        [TestCase("QuotedMethodName")]
        [TestCase("RecSelf")]
        [TestCase("RegionAroundStatement")]
        [TestCase("ThisSelf")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            // TestCodeFix fabricates a diagnostic at the marker when the analyzer reports none.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.OperatorAndPlaceholderInFilterExpression);

            var fixture = RoslynFixtureFactory.Create<OperatorAndPlaceholderInFilterExpressionCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.OperatorAndPlaceholderInFilterExpression);
        }

        [Test]
        [TestCase("OneDocument")]
        public Task HasFixAll(string testCase) => TestFixAllAsync(testCase, FixAllScope.Document);

        [Test]
        [TestCase("TwoDocuments")]
        public Task HasFixAllInProject(string testCase) => TestFixAllAsync(testCase, FixAllScope.Project);

        [Test]
        [TestCase("ActiveConditionalDirectiveInsideCall")]
        [TestCase("InactiveConditionalDirectiveInsideCall")]
        [TestCase("NoValueArgument")]
        [TestCase("PragmaInsideCall")]
        [TestCase("RegionInsideCall")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.OperatorAndPlaceholderInFilterExpression);

            var fixture = RoslynFixtureFactory.Create<OperatorAndPlaceholderInFilterExpressionCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.OperatorAndPlaceholderInFilterExpression);
        }

        private async Task TestFixAllAsync(string testCase, FixAllScope scope)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<OperatorAndPlaceholderInFilterExpressionCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.OperatorAndPlaceholderInFilterExpression,
                equivalenceKey: nameof(OperatorAndPlaceholderInFilterExpressionCodeFix),
                scope: scope);
        }
    }
}
