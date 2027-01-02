using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class CognitiveComplexity : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.CognitiveComplexity>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(CognitiveComplexity));
        }

        [Test]
        [TestCase("ConditionalExpressionNested")] // ternary operator
        [TestCase("IfStatement")]
        [TestCase("IfStatementNested")]
        [TestCase("RecursionDirect")]
        [TestCase("RecursionIndirect")]
        [TestCase("RecursionDirectWithoutParentheses")]
        [TestCase("RecursionIndirectWithoutParentheses")]
        [TestCase("RecursionDirectPropertySyntax")]
        [TestCase("RecursionDirectPropertySyntaxThis")]
        [TestCase("RecursionIndirectPropertySyntax")]
        [TestCase("UserDefinedErrorMethodsAreNotGuardClauses")]
        [TestCase("InterfaceDefaultBody")]
        [TestCase("RecursionRecSelf")]
        [TestCase("RecursionRecSelfInTableExtension")]
        [TestCase("RecursionBareSelf")]
        [TestCase("RecursionBareSelfInTableExtension")]
        [TestCase("RecursionThisSelf")]
        [TestCase("RecursionThisSelfInTableExtension")]
        [TestCase("RecursionWithoutParenthesesAsReceiver")]
        [TestCase("RecursionIndirectWithoutParenthesesAsReceiver")]
        [TestCase("RecursionNamedVariable")]
        [TestCase("RecursionNamedVariableInTableExtension")]
        [TestCase("RecursionRecSelfPropertySyntax")]
        [TestCase("RecursionPageBareSelf")]
        [TestCase("RecursionPageThisSelf")]
        [TestCase("RecursionPageBareSelfInPageExtension")]
        [TestCase("RecursionRequestPageBareSelf")]
        [TestCase("RecursionIndirectPageRec")]
        [TestCase("RecursionNamespaced")]
        [TestCase("RecursionIndirectSameSignatureOnOtherObject")]
        [TestCase("UserDefinedSkipBareSelf")]
        [TestCase("UserDefinedSkipBareSelfWithoutParentheses")]
        [TestCase("UserDefinedQuitBareSelf")]
        [TestCase("UserDefinedQuitBareSelfWithoutParentheses")]
        [TestCase("UserDefinedBreakBareSelf")]
        [TestCase("UserDefinedBreakBareSelfWithoutParentheses")]
        [TestCase("UserDefinedContinueBareSelf")]
        [TestCase("UserDefinedContinueBareSelfWithoutParentheses")]
        [TestCase("UserDefinedFieldErrorBareSelf")]
        [TestCase("UserDefinedFieldErrorBareSelfWithoutParentheses")]
        [TestCase("UserDefinedFieldErrorNamedVariableWithoutParentheses")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RecursionRecSelfInTableExtension",
                    "RecursionBareSelfInTableExtension",
                    "RecursionNamedVariableInTableExtension",
                    "RecursionPageBareSelfInPageExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "RecursionThisSelf",
                    "RecursionThisSelfInTableExtension",
                    "RecursionPageThisSelf"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["InterfaceDefaultBody"],
                testCase,
                "18.0",
                "Default interface method bodies need runtime 18.0; the harness compiles at the SDK's current release.");

            SkipTestIfVersionIsTooLow(
                ["ConditionalExpressionNested"],
                testCase,
                "14.0",
                "This test requires .NET 8 or higher due to the use of Conditional Expressions.");

            SkipTestIfVersionIsTooLow(
                ["RecursionDirect", "RecursionIndirect", "RecursionDirectWithoutParentheses", "RecursionIndirectWithoutParentheses", "RecursionDirectPropertySyntaxThis"],
                testCase,
                "14.0",
                "The this keyword is not supported in versions prior to 14.0.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CognitiveComplexityThresholdExceeded);
        }

        // The callee lives in a second workspace project, so its declaring syntax belongs to another
        // compilation. NoException catches the analyzer crashing on that syntax.
        [Test]
        [TestCase("RecursionWithCallIntoDependencyProject")]
        public async Task HasDiagnosticWithDependencyProject(string testCase)
        {
            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CognitiveComplexity>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CognitiveComplexityThresholdExceeded);
        }

        [Test]
        [TestCase("CurrReportGuardClause")]
        [TestCase("CurrXMLportGuardClause")]
        [TestCase("IfStatement")]
        [TestCase("DiscountConsecutiveAndOperator")]
        [TestCase("IfStatementElseIf")]
        [TestCase("IfStatementGuardClause")]
        [TestCase("IfStatementGuardClauseBreak")]
        [TestCase("IfStatementGuardClauseContinue")]
        [TestCase("BuiltInFieldErrorGuardClauses")]
        [TestCase("NonRecursivePropertySyntax")]
        [TestCase("InterfaceDefaultBody")]
        [TestCase("SameSignatureOnOtherCodeunit")]
        [TestCase("SameSignatureOnOtherCodeunitWithoutParentheses")]
        [TestCase("SameSignatureOnOtherCodeunitPropertySyntax")]
        [TestCase("SameSignatureOnOtherTable")]
        [TestCase("SameSignatureOnSourceTable")]
        [TestCase("SameSignatureOnInterface")]
        [TestCase("SameSignatureIndirect")]
        [TestCase("SameSignatureNamespaced")]
        [TestCase("FieldErrorRecSelf")]
        [TestCase("FieldErrorRecSelfInTableExtension")]
        [TestCase("FieldErrorBareSelf")]
        [TestCase("FieldErrorBareSelfInTableExtension")]
        [TestCase("FieldErrorThisSelf")]
        [TestCase("FieldErrorThisSelfInTableExtension")]
        [TestCase("FieldErrorPageRec")]
        [TestCase("FieldErrorPageRecInPageExtension")]
        [TestCase("FieldErrorRequestPageRec")]
        [TestCase("FieldErrorPageBareSelf")]
        [TestCase("FieldErrorPageBareSelfInPageExtension")]
        [TestCase("FieldErrorRequestPageBareSelf")]
        [TestCase("FieldErrorPageThisRec")]
        [TestCase("FieldErrorRequestPageThisRec")]
        [TestCase("FieldErrorOnRunRec")]
        [TestCase("FieldErrorOnRunBareSelf")]
        [TestCase("FieldErrorDataItemNamed")]
        [TestCase("FieldErrorDataItemBareSelf")]
        [TestCase("FieldErrorXmlPortElement")]
        [TestCase("FieldErrorNamespaced")]
        [TestCase("FieldRefFieldError")]
        [TestCase("FieldRefFieldErrorWithoutParentheses")]
        [TestCase("CurrReportBreakWithoutParentheses")]
        [TestCase("CurrReportSkipWithoutParentheses")]
        [TestCase("CurrReportQuitWithoutParentheses")]
        [TestCase("CurrXMLportSkipWithoutParentheses")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "FieldErrorRecSelfInTableExtension",
                    "FieldErrorBareSelfInTableExtension",
                    "FieldErrorPageRecInPageExtension",
                    "FieldErrorPageBareSelfInPageExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "FieldErrorThisSelf",
                    "FieldErrorThisSelfInTableExtension",
                    "FieldErrorPageThisRec",
                    "FieldErrorRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["InterfaceDefaultBody"],
                testCase,
                "18.0",
                "Default interface method bodies need runtime 18.0; the harness compiles at the SDK's current release.");

            SkipTestIfVersionIsTooLow(
                ["IfStatementGuardClauseContinue"],
                testCase,
                "15.0",
                "The continue statement is not supported in versions prior to 15.0.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CognitiveComplexityThresholdExceeded);
        }
    }
}