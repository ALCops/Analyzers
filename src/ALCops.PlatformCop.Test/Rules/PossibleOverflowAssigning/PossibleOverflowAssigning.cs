using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class PossibleOverflowAssigning : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.PossibleOverflowAssigning _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.PossibleOverflowAssigning>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(PossibleOverflowAssigning));
        }

        [Test]
        [TestCase("AssignLabel")]
        [TestCase("ExitStatementLabel")]
        [TestCase("GetMethodBigIntegerToInteger")]
        [TestCase("GetMethodStringLiteral")]
        [TestCase("GetMethodStrSubstNo")]
        [TestCase("GetMethodXmlPortTextElement")]
        [TestCase("SetFilterFieldCode")]
        [TestCase("SetFilterFieldCodeXmlPortTextElement")]
        [TestCase("ValidateFieldCode")]
        [TestCase("ValidateFieldCodeXmlPortTextElement")]
        [TestCase("GetMethodRecSelf")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("GetMethodBareSelf")]
        [TestCase("GetMethodThisSelf")]
        [TestCase("GetMethodBigIntegerRecSelf")]
        [TestCase("GetMethodBigIntegerBareSelf")]
        [TestCase("GetMethodBigIntegerThisSelf")]
        [TestCase("GetMethodParenthesizedValue")]
        [TestCase("LabelParenthesizedValue")]
        [TestCase("RecordAccessArrayElementNamedVariable")]
        [TestCase("RecordAccessBareSelf")]
        [TestCase("RecordAccessBareSelfInTableExtension")]
        [TestCase("RecordAccessNamedVariable")]
        [TestCase("RecordAccessNamespacedQualifiedRecordVariable")]
        [TestCase("RecordAccessOnRunBareSelf")]
        [TestCase("RecordAccessOnRunRec")]
        [TestCase("RecordAccessPageBareSelf")]
        [TestCase("RecordAccessPageExtensionBareSelf")]
        [TestCase("RecordAccessPageExtensionRec")]
        [TestCase("RecordAccessPageRec")]
        [TestCase("RecordAccessPageThisRec")]
        [TestCase("RecordAccessRecSelf")]
        [TestCase("RecordAccessRecSelfInTableExtension")]
        [TestCase("RecordAccessReportDataItemBareSelf")]
        [TestCase("RecordAccessReportDataItemNamed")]
        [TestCase("RecordAccessReportExtensionDataItemBareSelf")]
        [TestCase("RecordAccessReportExtensionDataItemNamed")]
        [TestCase("RecordAccessRequestPageBareSelf")]
        [TestCase("RecordAccessRequestPageRec")]
        [TestCase("RecordAccessRequestPageThisRec")]
        [TestCase("RecordAccessThisSelf")]
        [TestCase("RecordAccessThisSelfInTableExtension")]
        [TestCase("RecordAccessWithStatement")]
        [TestCase("RecordAccessXmlportElementNamed")]
        [TestCase("SetFilterParenthesizedValue")]
        [TestCase("SetFilterQueryColumn")]
        [TestCase("SetFilterQueryColumnBareSelf")]
        [TestCase("ValidateParenthesizedValue")]
        [TestCase("SetFilterPlaceholderAfterUnmeasurableValue")]
        [TestCase("SetFilterParenthesizedFilter")]
        [TestCase("GetMethodParenthesizedLengthArgument")]
        [TestCase("GetMethodLengthFromCall")]
        [TestCase("GetMethodParenthesizedLengthFromCall")]
        [TestCase("ValidateNestedTextBuiltInsInConcatenation")]
        [TestCase("ValidateTextBuiltInArguments")]
        [TestCase("LengthFromStrLenBareSelf")]
        [TestCase("LengthFromStrLenInConcatenation")]
        [TestCase("LengthFromStrLenWithOperator")]
        [TestCase("LengthFromMaxStrLenWithOperator")]
        [TestCase("LengthFromChainedSubtraction")]
        [TestCase("SourceTextWithoutLengthArgument")]
        [TestCase("LengthNotCappedBySourceText")]
        [TestCase("ConcatenationWithSeveralUnboundedOperands")]
        [TestCase("GetMethodConcatenationWithUnboundedText")]
        [TestCase("LengthFromStrLenNamedVariable")]
        [TestCase("LengthFromStrLenRecSelf")]
        [TestCase("LengthFromStrLenThisSelf")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["RecordAccessBareSelfInTableExtension",
                 "RecordAccessPageExtensionBareSelf",
                 "RecordAccessPageExtensionRec",
                 "RecordAccessRecSelfInTableExtension",
                 "RecordAccessReportExtensionDataItemBareSelf",
                 "RecordAccessReportExtensionDataItemNamed",
                 "RecordAccessThisSelfInTableExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["GetMethodBigIntegerThisSelf",
                 "GetMethodThisSelf",
                 "LengthFromStrLenThisSelf",
                 "RecordAccessPageThisRec",
                 "RecordAccessRequestPageThisRec",
                 "RecordAccessThisSelf",
                 "RecordAccessThisSelfInTableExtension"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("AssignLabel")]
        [TestCase("ExitStatementLabel")]
        [TestCase("ExitStatementLabelWithLocked")]
        [TestCase("ExitStatementLabelWithMaxLength")]
        [TestCase("GetMethodBigIntegerConstant")]
        [TestCase("GetMethodCompanyName")]
        [TestCase("GetMethodIntegerToBigInteger")]
        [TestCase("GetMethodStringLiteral")]
        [TestCase("GetMethodStrSubstNo")]
        [TestCase("GetMethodUserId")]
        [TestCase("SetFilterFieldRef")]
        [TestCase("ValidateFieldCode")]
        [TestCase("ParenthesizedValue")]
        [TestCase("RecordAccessFittingValueBareSelf")]
        [TestCase("RecordAccessFittingValueRecSelf")]
        [TestCase("RecordAccessFittingValueThisSelf")]
        [TestCase("SetFilterFieldRefFilterVariable")]
        [TestCase("ParenthesizedLengthArgument")]
        [TestCase("NestedTextBuiltIns")]
        [TestCase("LengthCappedBySourceText")]
        [TestCase("LengthFromStrLenMinusLiteral")]
        [TestCase("LengthFromMaxStrLenMinusLiteral")]
        [TestCase("LengthFromChainedSubtraction")]
        [TestCase("SourceTextWithoutLengthArgument")]
        [TestCase("LengthFromStrLenBareSelf")]
        [TestCase("LengthFromStrLenNamedVariable")]
        [TestCase("LengthFromStrLenRecSelf")]
        [TestCase("LengthFromStrLenThisSelf")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["LengthFromStrLenThisSelf",
                 "RecordAccessFittingValueThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("GetMethodTableWithoutFields")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.PossibleOverflowAssigning>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            // An analyzer that throws reports nothing under its own ID, so the marker assertion alone would pass
            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("AssignmentStatement")]
        [TestCase("ExitStatement")]
        [TestCase("ValidateStatement")]
        [TestCase("AssignmentBareSelf")]
        [TestCase("AssignmentRecSelf")]
        [TestCase("AssignmentThisSelf")]
        [TestCase("AssignmentWithComments")]
        [TestCase("SetFilterBareSelf")]
        [TestCase("SetFilterNamedVariable")]
        [TestCase("SetFilterRecSelf")]
        [TestCase("SetFilterThisSelf")]
        [TestCase("ValidateArrayElementNamedVariable")]
        [TestCase("ValidateBareSelf")]
        [TestCase("ValidateBareSelfInTableExtension")]
        [TestCase("ValidateExtensionFieldBareSelfInTableExtension")]
        [TestCase("ValidateExtensionFieldRecSelfInTableExtension")]
        [TestCase("ValidateOnRunRec")]
        [TestCase("ValidatePageBareSelf")]
        [TestCase("ValidatePageRec")]
        [TestCase("ValidatePageThisRec")]
        [TestCase("ValidateParenthesizedValue")]
        [TestCase("ValidateQualifiedFieldBareSelf")]
        [TestCase("ValidateQualifiedFieldNamedVariable")]
        [TestCase("ValidateQualifiedFieldRecSelf")]
        [TestCase("ValidateQualifiedFieldThisSelf")]
        [TestCase("ValidateRecSelf")]
        [TestCase("ValidateRecSelfInTableExtension")]
        [TestCase("ValidateThisSelf")]
        [TestCase("ValidateThisSelfInTableExtension")]
        [TestCase("ValidateWithComments")]
        [TestCase("ValidateWithPragma")]
        [TestCase("ValidateQuotedMethodName")]
        [TestCase("SetFilterQuotedMethodName")]
        [TestCase("ValidateWithActiveIfDirective")]
        [TestCase("ValidateWithInactiveIfDirective")]
        [TestCase("ValidateWithRegion")]
        [TestCase("ValidateCommentAfterReceiver")]
        [TestCase("ValidateCommentInQualifiedField")]
        [TestCase("AssignmentCommentInTarget")]
        [TestCase("ValidateCommentInArrayIndex")]
        [TestCase("ValidateLineCommentAfterReceiver")]
        public async Task HasFixCopyStr(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ValidateBareSelfInTableExtension",
                 "ValidateExtensionFieldBareSelfInTableExtension",
                 "ValidateExtensionFieldRecSelfInTableExtension",
                 "ValidateRecSelfInTableExtension",
                 "ValidateThisSelfInTableExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["AssignmentThisSelf",
                 "SetFilterThisSelf",
                 "ValidatePageThisRec",
                 "ValidateQualifiedFieldThisSelf",
                 "ValidateThisSelf",
                 "ValidateThisSelfInTableExtension"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixCopyStr), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixCopyStr), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PossibleOverflowAssigningApplyCopyStrCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            // TestCodeFix creates the diagnostic at the marker itself when the analyzer reports none
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.PossibleOverflowAssigning);
            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("SetFilterTwoPlaceholders")]
        [TestCase("SetFilterValidateAndAssignment")]
        public async Task HasFixAll(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PossibleOverflowAssigningApplyCopyStrCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.PossibleOverflowAssigning,
                equivalenceKey: "PossibleOverflowAssigningApplyCopyStrCodeAction");
        }

        [Test]
        [TestCase("AcrossDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PossibleOverflowAssigningApplyCopyStrCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.PossibleOverflowAssigning,
                equivalenceKey: "PossibleOverflowAssigningApplyCopyStrCodeAction",
                scope: FixAllScope.Project);
        }

        [Test]
        [TestCase("AssignmentStatement")]
        [TestCase("ExitStatement")]
        [TestCase("ExitStatementWithComment")]
        [TestCase("ValidateStatement")]
        [TestCase("ValidateBareSelf")]
        [TestCase("ValidateParenthesizedValue")]
        [TestCase("ValidateRecSelf")]
        [TestCase("ValidateThisSelf")]
        public async Task HasFixMaxLength(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ValidateThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixMaxLength), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixMaxLength), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PossibleOverflowAssigningAppendMaxLengthToLabelCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            // TestCodeFix creates the diagnostic at the marker itself when the analyzer reports none
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.PossibleOverflowAssigning);
            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("GetMethodBigIntegerToInteger")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var config = new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            };

            RoslynFixtureFactory.Create<PossibleOverflowAssigningApplyCopyStrCodeFixProvider>(config)
                .NoCodeFix(code, DiagnosticIds.PossibleOverflowAssigning);
            RoslynFixtureFactory.Create<PossibleOverflowAssigningAppendMaxLengthToLabelCodeFix>(config)
                .NoCodeFix(code, DiagnosticIds.PossibleOverflowAssigning);
        }

        [Test]
        [TestCase("GetMethodCompositeKey")]
        [TestCase("GetMethodInAssignment")]
        [TestCase("GetMethodInExit")]
        [TestCase("GetMethodQualifiedKeyValue")]
        [TestCase("GetMethodSingleKeyField")]
        public async Task NoFixCopyStr(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFixCopyStr), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PossibleOverflowAssigningApplyCopyStrCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PossibleOverflowAssigning);
            fixture.NoCodeFix(code, DiagnosticIds.PossibleOverflowAssigning);
        }
    }
}