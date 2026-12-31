using ALCops.FormattingCop.CodeFixes;
using RoslynTestKit;

namespace ALCops.FormattingCop.Test
{
    public class CasingMismatchBuiltInMethod : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.CasingMismatchIdentifier _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.CasingMismatchIdentifier>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(CasingMismatchBuiltInMethod));
        }

        [Test]
        [TestCase("FieldAccess")]
        [TestCase("GlobalReferenceExpression")]
        [TestCase("InvocationExpression")]
        [TestCase("LocalReferenceExpression")]
        [TestCase("ParameterReferenceExpression")]
        [TestCase("ReturnValueReferenceExpression")]
        [TestCase("XmlPortDataItemAccess")]
        [TestCase("FieldArgumentNamedVariable")]
        [TestCase("FieldArgumentNamespaced")]
        [TestCase("FieldArgumentRecSelf")]
        [TestCase("FieldArgumentBareSelf")]
        [TestCase("FieldArgumentThisSelf")]
        [TestCase("FieldArgumentRecSelfInTableExtension")]
        [TestCase("FieldArgumentBareSelfInTableExtension")]
        [TestCase("FieldArgumentThisSelfInTableExtension")]
        [TestCase("FieldArgumentOnRunRec")]
        [TestCase("FieldArgumentOnRunBare")]
        [TestCase("FieldArgumentPageRec")]
        [TestCase("FieldArgumentPageBare")]
        [TestCase("FieldArgumentPageThisRec")]
        [TestCase("FieldArgumentPageExtensionRec")]
        [TestCase("FieldArgumentPageExtensionBare")]
        [TestCase("FieldArgumentRequestPageRec")]
        [TestCase("FieldArgumentRequestPageBare")]
        [TestCase("FieldArgumentRequestPageThisRec")]
        [TestCase("FieldArgumentDataItemNamed")]
        [TestCase("FieldArgumentDataItemBare")]
        [TestCase("FieldArgumentXmlPortElement")]
        [TestCase("RecordMethodNamedVariable")]
        [TestCase("RecordMethodNamespaced")]
        [TestCase("RecordMethodRecSelf")]
        [TestCase("RecordMethodBareSelf")]
        [TestCase("RecordMethodThisSelf")]
        [TestCase("RecordMethodRecSelfInTableExtension")]
        [TestCase("RecordMethodBareSelfInTableExtension")]
        [TestCase("RecordMethodThisSelfInTableExtension")]
        [TestCase("RecordMethodOnRunRec")]
        [TestCase("RecordMethodOnRunBare")]
        [TestCase("RecordMethodPageRec")]
        [TestCase("RecordMethodPageBare")]
        [TestCase("RecordMethodPageThisRec")]
        [TestCase("RecordMethodPageExtensionRec")]
        [TestCase("RecordMethodPageExtensionBare")]
        [TestCase("RecordMethodRequestPageRec")]
        [TestCase("RecordMethodRequestPageBare")]
        [TestCase("RecordMethodRequestPageThisRec")]
        [TestCase("RecordMethodDataItemNamed")]
        [TestCase("RecordMethodDataItemBare")]
        [TestCase("RecordMethodXmlPortElement")]
        [TestCase("RecordMethodAfterNotBareSelf")]
        [TestCase("RecordMethodAfterNotBareSelfInTableExtension")]
        [TestCase("RecordMethodAfterNotDataItemBare")]
        [TestCase("RecordMethodAfterNotPageBare")]
        [TestCase("FieldArgumentMethods")]
        [TestCase("FieldArgumentNamedAfterVariable")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "FieldArgumentThisSelf",
                    "FieldArgumentThisSelfInTableExtension",
                    "FieldArgumentPageThisRec",
                    "FieldArgumentRequestPageThisRec",
                    "RecordMethodThisSelf",
                    "RecordMethodThisSelfInTableExtension",
                    "RecordMethodPageThisRec",
                    "RecordMethodRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "FieldArgumentRecSelfInTableExtension",
                    "FieldArgumentBareSelfInTableExtension",
                    "FieldArgumentThisSelfInTableExtension",
                    "FieldArgumentPageExtensionRec",
                    "FieldArgumentPageExtensionBare",
                    "RecordMethodRecSelfInTableExtension",
                    "RecordMethodBareSelfInTableExtension",
                    "RecordMethodAfterNotBareSelfInTableExtension",
                    "RecordMethodThisSelfInTableExtension",
                    "RecordMethodPageExtensionRec",
                    "RecordMethodPageExtensionBare"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("FieldAccess")]
        [TestCase("GlobalReferenceExpression")]
        [TestCase("InvocationExpression")]
        [TestCase("LocalReferenceExpression")]
        [TestCase("ParameterReferenceExpression")]
        [TestCase("ReturnValueReferenceExpression")]
        [TestCase("XmlPortDataItemAccess")]
        [TestCase("FieldArgumentNamedVariable")]
        [TestCase("FieldArgumentNamespaced")]
        [TestCase("FieldArgumentRecSelf")]
        [TestCase("FieldArgumentBareSelf")]
        [TestCase("FieldArgumentThisSelf")]
        [TestCase("FieldArgumentRecSelfInTableExtension")]
        [TestCase("FieldArgumentBareSelfInTableExtension")]
        [TestCase("FieldArgumentThisSelfInTableExtension")]
        [TestCase("FieldArgumentOnRunRec")]
        [TestCase("FieldArgumentOnRunBare")]
        [TestCase("FieldArgumentPageRec")]
        [TestCase("FieldArgumentPageBare")]
        [TestCase("FieldArgumentPageThisRec")]
        [TestCase("FieldArgumentPageExtensionRec")]
        [TestCase("FieldArgumentPageExtensionBare")]
        [TestCase("FieldArgumentRequestPageRec")]
        [TestCase("FieldArgumentRequestPageBare")]
        [TestCase("FieldArgumentRequestPageThisRec")]
        [TestCase("FieldArgumentDataItemNamed")]
        [TestCase("FieldArgumentDataItemBare")]
        [TestCase("FieldArgumentXmlPortElement")]
        [TestCase("RecordMethodNamedVariable")]
        [TestCase("RecordMethodNamespaced")]
        [TestCase("RecordMethodRecSelf")]
        [TestCase("RecordMethodBareSelf")]
        [TestCase("RecordMethodThisSelf")]
        [TestCase("RecordMethodRecSelfInTableExtension")]
        [TestCase("RecordMethodBareSelfInTableExtension")]
        [TestCase("RecordMethodThisSelfInTableExtension")]
        [TestCase("RecordMethodOnRunRec")]
        [TestCase("RecordMethodOnRunBare")]
        [TestCase("RecordMethodPageRec")]
        [TestCase("RecordMethodPageBare")]
        [TestCase("RecordMethodPageThisRec")]
        [TestCase("RecordMethodPageExtensionRec")]
        [TestCase("RecordMethodPageExtensionBare")]
        [TestCase("RecordMethodRequestPageRec")]
        [TestCase("RecordMethodRequestPageBare")]
        [TestCase("RecordMethodRequestPageThisRec")]
        [TestCase("RecordMethodDataItemNamed")]
        [TestCase("RecordMethodDataItemBare")]
        [TestCase("RecordMethodXmlPortElement")]
        [TestCase("RecordMethodAfterNotBareSelf")]
        [TestCase("RecordMethodAfterNotBareSelfInTableExtension")]
        [TestCase("RecordMethodAfterNotDataItemBare")]
        [TestCase("RecordMethodAfterNotPageBare")]
        [TestCase("FieldArgumentMethods")]
        [TestCase("FieldArgumentNamedAfterVariable")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "FieldArgumentThisSelf",
                    "FieldArgumentThisSelfInTableExtension",
                    "FieldArgumentPageThisRec",
                    "FieldArgumentRequestPageThisRec",
                    "RecordMethodThisSelf",
                    "RecordMethodThisSelfInTableExtension",
                    "RecordMethodPageThisRec",
                    "RecordMethodRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "FieldArgumentRecSelfInTableExtension",
                    "FieldArgumentBareSelfInTableExtension",
                    "FieldArgumentThisSelfInTableExtension",
                    "FieldArgumentPageExtensionRec",
                    "FieldArgumentPageExtensionBare",
                    "RecordMethodRecSelfInTableExtension",
                    "RecordMethodBareSelfInTableExtension",
                    "RecordMethodAfterNotBareSelfInTableExtension",
                    "RecordMethodThisSelfInTableExtension",
                    "RecordMethodPageExtensionRec",
                    "RecordMethodPageExtensionBare"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("FieldArgument")]
        [TestCase("RecordMethodAfterNotBareSelf")]
        [TestCase("RecordMethodBareSelf")]
        [TestCase("RecordMethodBareSelfWithoutParentheses")]
        [TestCase("RecordMethodThisSelf")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["RecordMethodThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<CasingMismatchCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.CasingMismatch);
        }
    }
}