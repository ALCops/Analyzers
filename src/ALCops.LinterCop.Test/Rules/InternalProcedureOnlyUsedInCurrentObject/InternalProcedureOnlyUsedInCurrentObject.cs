using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class InternalProcedureOnlyUsedInCurrentObject : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.InternalProcedureNotReferenced>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(InternalProcedureOnlyUsedInCurrentObject));
        }

        [Test]
        [TestCase("CallBareSelf")]
        [TestCase("CallBareSelfInPage")]
        [TestCase("CallBareSelfInReportDataItem")]
        [TestCase("CallBareSelfInTableExtension")]
        [TestCase("CallBareSelfInXmlPort")]
        [TestCase("CallInWithRecStatement")]
        [TestCase("CallRecSelf")]
        [TestCase("CallRecSelfInTableExtension")]
        [TestCase("CallRecSelfParenthesized")]
        [TestCase("CallReportProcedureFromRequestPage")]
        [TestCase("CallThisSelf")]
        [TestCase("CallThisSelfInCodeunit")]
        [TestCase("CallThisSelfInPage")]
        [TestCase("CallThisSelfInTableExtension")]
        [TestCase("OnlyUsedInCurrentObject")]
        [TestCase("OnlyUsedInCurrentObjectInternalToInternal")]
        [TestCase("OnlyUsedInCurrentObjectMultipleCalls")]
        [TestCase("OnlyUsedInCurrentObjectPropertySyntax")]
        [TestCase("OnlyUsedInCurrentObjectPropertySyntaxThis")]
        [TestCase("OnlyUsedInCurrentObjectTrigger")]
        [TestCase("PropertySyntaxBareSelfInTable")]
        [TestCase("PropertySyntaxRecSelfInTable")]
        [TestCase("PropertySyntaxThisSelfInTable")]
        [TestCase("QuotedObjectName")]
        [TestCase("RecursiveCalledByOtherProcedure")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CallThisSelf",
                    "CallThisSelfInCodeunit",
                    "CallThisSelfInPage",
                    "CallThisSelfInTableExtension",
                    "OnlyUsedInCurrentObjectPropertySyntaxThis",
                    "PropertySyntaxThisSelfInTable"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["CallRecSelfParenthesized"],
                testCase,
                "14.0",
                "A parenthesized receiver is a syntax error (AL0104) on compilers older than runtime 14.0.");

            SkipTestIfVersionIsTooLow(
                [
                    "CallBareSelfInTableExtension",
                    "CallRecSelfInTableExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject);
        }

        [Test]
        [TestCase("CallArrayElementOfOwnTable")]
        [TestCase("CallBareAndNamedVariableOfOwnTable")]
        [TestCase("CallDataItemBareSelf")]
        [TestCase("CallDataItemNamed")]
        [TestCase("CalledOnlyByItself")]
        [TestCase("CalledOnlyByItselfOnAnotherInstance")]
        [TestCase("CallGlobalVariableOfOwnTable")]
        [TestCase("CallInWithStatementOfOwnTable")]
        [TestCase("CallNamedVariable")]
        [TestCase("CallNamedVariableOfOwnCodeunit")]
        [TestCase("CallNamedVariableOfOwnPage")]
        [TestCase("CallNamedVariableOfOwnQuery")]
        [TestCase("CallNamedVariableOfOwnReport")]
        [TestCase("CallNamedVariableOfOwnTable")]
        [TestCase("CallNamedVariableOfOwnTableInOwnBody")]
        [TestCase("CallNamedVariableOfOwnTablePropertySyntax")]
        [TestCase("CallNamedVariableOfOwnTableWithoutParentheses")]
        [TestCase("CallNamedVariableOfOwnXmlPort")]
        [TestCase("CallNamespacedNamedVariable")]
        [TestCase("CallNamespacedSelfVariable")]
        [TestCase("CallOnRunBareSelf")]
        [TestCase("CallOnRunRec")]
        [TestCase("CallPageBareSelf")]
        [TestCase("CallPageExtensionBareSelf")]
        [TestCase("CallPageExtensionRec")]
        [TestCase("CallPageRec")]
        [TestCase("CallPageThisRec")]
        [TestCase("CallParameterOfOwnTable")]
        [TestCase("CallReportExtensionDataItemNamed")]
        [TestCase("CallRequestPageBareSelf")]
        [TestCase("CallRequestPageRec")]
        [TestCase("CallReturnedRecordOfOwnTable")]
        [TestCase("CallTargetBareSelfInTableExtension")]
        [TestCase("CallTargetRecSelfInTableExtension")]
        [TestCase("CallTargetThisSelfInTableExtension")]
        [TestCase("CallTargetVariableInPageExtension")]
        [TestCase("CallTargetVariableInReportExtension")]
        [TestCase("CallTargetVariableInTableExtension")]
        [TestCase("CallVariableNamedRecOfOwnTable")]
        [TestCase("CallXmlPortElementNamed")]
        [TestCase("CallXRecInOwnTable")]
        [TestCase("ExcludedProcedureSharesName")]
        [TestCase("ObsoleteObject")]
        [TestCase("PublicInInternalObject")]
        [TestCase("TestAttribute")]
        [TestCase("UsedInBoth")]
        [TestCase("UsedInOtherObjectOnly")]
        [TestCase("UsedInOtherObjectOnlyPropertySyntax")]
        [TestCase("UsedInOtherObjectOnlyQuotedObjectName")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CallPageThisRec",
                    "CallTargetThisSelfInTableExtension"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "CallPageExtensionBareSelf",
                    "CallPageExtensionRec",
                    "CallReportExtensionDataItemNamed",
                    "CallTargetBareSelfInTableExtension",
                    "CallTargetRecSelfInTableExtension",
                    "CallTargetVariableInPageExtension",
                    "CallTargetVariableInReportExtension",
                    "CallTargetVariableInTableExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject);
        }

        [Test]
        [TestCase("SameNamedObjectInOtherNamespace")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            // Two same-named objects of one kind are compile error AL0197 inside one app, also in different
            // namespaces, but they still bind, which is the state the editor analyzes.
            var fixture = RoslynFixtureFactory.Create<Analyzers.InternalProcedureNotReferenced>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject);
            // The absence of LC0052 proves that the call binds to the procedure despite the compile error.
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureNotReferenced);
            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
        }
    }
}