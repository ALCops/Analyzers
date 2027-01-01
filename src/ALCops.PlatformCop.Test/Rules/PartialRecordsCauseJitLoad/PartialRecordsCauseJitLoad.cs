using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class PartialRecordsCauseJitLoad : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.PartialRecordsCauseJitLoad _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.PartialRecordsCauseJitLoad>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(PartialRecordsCauseJitLoad));
        }

        [Test]
        [TestCase("SetLoadFieldsThenDelete")]
        [TestCase("SetLoadFieldsThenRename")]
        [TestCase("SetLoadFieldsThenTransferFields")]
        [TestCase("SetLoadFieldsThenCopy")]
        [TestCase("QualifiedSetLoadFields")]
        [TestCase("RepeatUntilWithWrite")]
        [TestCase("VarPassedInBranchBetweenPartialReadAndWrite")]
        [TestCase("ByValuePassedBetweenPartialReadAndWrite")]
        [TestCase("VarPassedAfterWrite")]
        [TestCase("ClearAfterWrite")]
        [TestCase("ResetAfterWrite")]
        [TestCase("SetLoadFieldsNoArgsAfterWrite")]
        [TestCase("NewSetLoadFieldsAfterHandOff")]
        [TestCase("PartialDeleteNamedVariableInTable")]
        [TestCase("PartialDeleteNamedVariableInTableExtension")]
        [TestCase("PartialDeleteNamedVariableInPage")]
        [TestCase("PartialDeleteNamedVariableInPageExtension")]
        [TestCase("PartialDeleteNamedVariableInRequestPage")]
        [TestCase("PartialDeleteNamedVariableInDataItem")]
        [TestCase("PartialDeleteNamedVariableInReportExtensionDataItem")]
        [TestCase("PartialDeleteNamedVariableInXmlPortElement")]
        [TestCase("PartialDeleteRecordRefVariable")]
        [TestCase("PartialDeleteOnRunRec")]
        [TestCase("PartialDeleteOnRunRecBare")]
        [TestCase("PartialDeleteOnRunRecBareWithoutParentheses")]
        [TestCase("PartialDeleteOnRunRecMixedForms")]
        [TestCase("PartialDeleteWithBlockBare")]
        [TestCase("PartialDeleteNamespacedNamedVariable")]
        [TestCase("PartialDeleteOnRunRecNamespaced")]
        [TestCase("PartialDeleteOnRunRecBareNamespaced")]
        [TestCase("PartialDeleteWithBlockFieldNamedLikeLocal")]
        [TestCase("PartialDeleteFieldNamedLikeLocalInLoadFields")]
        [TestCase("PartialDeleteFieldNamedLikeLocalInFilter")]
        [TestCase("PartialDeleteOnRunFieldNamedLikeLocalPassed")]
        [TestCase("PartialDeleteRecordRefSetLoadFieldsAfterReopen")]
        [TestCase("PartialDeleteRecordRefReopenedAfterDelete")]
        [TestCase("PartialDeleteRecordAssigned")]
        [TestCase("PartialDeleteRecordRefAssignedToOtherAfterDelete")]
        [TestCase("PartialDeleteRecordRefForeachOtherVariable")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["PartialDeleteRecordRefForeachOtherVariable"],
                testCase,
                "16.0",
                "A List of [RecordRef] requires runtime version 16.0 (BC 2025 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["PartialDeleteNamedVariableInTableExtension", "PartialDeleteNamedVariableInPageExtension", "PartialDeleteNamedVariableInReportExtensionDataItem"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsCauseJitLoad);
        }

        [Test]
        [TestCase("SetLoadFieldsReadOnly")]
        [TestCase("NoSetLoadFieldsModify")]
        [TestCase("ModifyAll")]
        [TestCase("DeleteAll")]
        [TestCase("Init")]
        [TestCase("TemporaryTable")]
        [TestCase("ClearBetweenSetLoadFieldsAndModify")]
        [TestCase("WriteThenSetLoadFields")]
        [TestCase("WriteAfterSetLoadFieldsBeforePartialRead")]
        [TestCase("SetLoadFieldsNoArgsResetsPartialRead")]
        [TestCase("SetLoadFieldsThenInsert")]
        [TestCase("SetLoadFieldsThenModify")]
        [TestCase("AddLoadFieldsThenModify")]
        [TestCase("SetBaseLoadFieldsThenModify")]
        [TestCase("SetLoadFieldsThenGetBySystemIdThenModify")]
        [TestCase("AssignmentBeforePartialRead")]
        [TestCase("AssignmentAfterPartialRead")]
        [TestCase("WriteInNotFoundBranch")]
        [TestCase("BranchWithWrite")]
        [TestCase("WriteInFoundBranch")]
        [TestCase("GetAsConditionThenDelete")]
        [TestCase("FindOrCreate")]
        [TestCase("ThisQualifiedGlobalWriteAfterLocalPartialRead")]
        [TestCase("VarPassedBetweenPartialReadAndWrite")]
        [TestCase("TableProcedureBetweenPartialReadAndWrite")]
        [TestCase("PassedToCodeunitRunBetweenPartialReadAndWrite")]
        [TestCase("EventPublisherBetweenPartialReadAndWrite")]
        [TestCase("NamespacedVarPassedBetweenPartialReadAndWrite")]
        [TestCase("FirstSetLoadFieldsBeforeHandOff")]
        [TestCase("SecondSetLoadFieldsAfterHandOffWithoutWrite")]
        [TestCase("SecondSetLoadFieldsAfterWriteWithoutWrite")]
        [TestCase("RecordRefByValuePassedBetweenPartialReadAndWrite")]
        [TestCase("PassedToGetTableBetweenPartialReadAndWrite")]
        [TestCase("PartialDeleteRecSelf")]
        [TestCase("PartialDeleteBareSelf")]
        [TestCase("PartialDeleteThisSelf")]
        [TestCase("PartialDeleteRecSelfInTableExtension")]
        [TestCase("PartialDeleteBareSelfInTableExtension")]
        [TestCase("PartialDeleteThisSelfInTableExtension")]
        [TestCase("PartialDeletePageRec")]
        [TestCase("PartialDeletePageRecBare")]
        [TestCase("PartialDeletePageThisRec")]
        [TestCase("PartialDeletePageExtensionRec")]
        [TestCase("PartialDeletePageExtensionRecBare")]
        [TestCase("PartialDeleteRequestPageRec")]
        [TestCase("PartialDeleteRequestPageRecBare")]
        [TestCase("PartialDeleteRequestPageThisRec")]
        [TestCase("PartialDeleteReportBodyRec")]
        [TestCase("PartialDeleteXmlPortRequestPageRec")]
        [TestCase("PartialDeletePageRecBareBesideLocalNamedRec")]
        [TestCase("PartialDeleteDataItemNamed")]
        [TestCase("PartialDeleteDataItemBare")]
        [TestCase("PartialDeleteDataItemBareBesideLocalNamedLikeDataItem")]
        [TestCase("PartialDeleteReportExtensionDataItemNamed")]
        [TestCase("PartialDeleteReportExtensionDataItemBare")]
        [TestCase("PartialDeleteXmlPortElement")]
        [TestCase("PartialDeleteGlobalVariable")]
        [TestCase("PartialDeleteThisGlobalVariable")]
        [TestCase("PartialDeleteParameterVariable")]
        [TestCase("PartialDeleteArrayElement")]
        [TestCase("PartialDeleteParenthesizedRecordRefArgument")]
        [TestCase("PartialDeleteParenthesizedGetTableArgument")]
        [TestCase("PartialDeleteWithBlockLocalPassed")]
        [TestCase("PartialDeleteOnRunRecBarePassed")]
        [TestCase("PartialDeleteOnRunRecBareReset")]
        [TestCase("PartialDeleteOnRunRecBareResetWithoutParentheses")]
        [TestCase("PartialDeleteOnRunRecBareTableProcedure")]
        [TestCase("PartialDeleteOnRunRecBareSetterPropertySyntax")]
        [TestCase("PartialDeleteOnRunRecBareModify")]
        [TestCase("PartialDeleteRecordRefReopened")]
        [TestCase("PartialDeleteRecordRefOpened")]
        [TestCase("PartialDeleteRecordRefClosed")]
        [TestCase("PartialDeleteRecordRefGetTable")]
        [TestCase("PartialDeleteRecordRefAssigned")]
        [TestCase("PartialDeleteRecordRefAliasReset")]
        [TestCase("PartialDeleteRecordRefAssignedToOther")]
        [TestCase("PartialDeleteRecordRefVariantAliasReset")]
        [TestCase("PartialDeleteRecordRefForeachVariable")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["PartialDeleteRecordRefForeachVariable"],
                testCase,
                "16.0",
                "A List of [RecordRef] requires runtime version 16.0 (BC 2025 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["PartialDeleteRecSelfInTableExtension", "PartialDeleteBareSelfInTableExtension", "PartialDeleteThisSelfInTableExtension", "PartialDeletePageExtensionRec", "PartialDeletePageExtensionRecBare", "PartialDeleteReportExtensionDataItemNamed", "PartialDeleteReportExtensionDataItemBare"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module.");

            SkipTestIfVersionIsTooLow(
                ["ThisQualifiedGlobalWriteAfterLocalPartialRead", "PartialDeleteThisSelf", "PartialDeleteThisSelfInTableExtension", "PartialDeletePageThisRec", "PartialDeleteRequestPageThisRec", "PartialDeleteThisGlobalVariable"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsCauseJitLoad);
        }

        [Test]
        [TestCase("RemoveSetLoadFields")]
        [TestCase("RemoveAddLoadFields")]
        [TestCase("RemoveSetBaseLoadFields")]
        [TestCase("OnRunRec")]
        [TestCase("OnRunRecBare")]
        [TestCase("OnRunRecBareWithoutParentheses")]
        [TestCase("OnRunRecNamespaced")]
        [TestCase("WithBlockBare")]
        [TestCase("OnRunRecBareDirectivesOnNextStatement")]
        [TestCase("OnRunRecBareWithoutSemicolonInBlock")]
        [TestCase("CommentAbove")]
        [TestCase("BlankLineAndCommentAbove")]
        [TestCase("TrailingComment")]
        [TestCase("CommentAndPragmaAround")]
        [TestCase("AfterStatementOnSameLine")]
        [TestCase("BeforeStatementOnSameLine")]
        [TestCase("BlockCommentBeforeStatement")]
        [TestCase("BlockCommentEndingOnStatementLine")]
        [TestCase("BlockCommentBelowStatement")]
        [TestCase("CommentBeforeNextStatementOnSameLine")]
        [TestCase("TrailingDocumentationComment")]
        [TestCase("TrailingDelimitedDocumentationComment")]
        [TestCase("OnRunRecBareInConditionalDirective")]
        [TestCase("OnRunRecBareAfterInactiveConditionalDirective")]
        [TestCase("OnRunRecBareInPragma")]
        [TestCase("OnRunRecBareInRegion")]
        public async Task HasFix(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsCauseJitLoadCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            // TestCodeFix creates the diagnostic itself when the analyzer reports none.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.PartialRecordsCauseJitLoad);
            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.PartialRecordsCauseJitLoad);
        }

        [Test]
        [TestCase("OnRunRecBareAdjacentCalls")]
        [TestCase("CommentsAroundTwoCalls")]
        [TestCase("TwoCallsOnSameLine")]
        [TestCase("OnlyRemovableCallsOnLine")]
        public Task HasFixAll(string testCase) => TestFixAllAsync(testCase, FixAllScope.Document);

        [Test]
        [TestCase("OnRunRecBareTwoDocuments")]
        public Task HasFixAllInProject(string testCase) => TestFixAllAsync(testCase, FixAllScope.Project);

        [Test]
        [TestCase("OnRunRecBareEmbeddedInIfElse")]
        [TestCase("OnRunRecBareEmbeddedInCaseLine")]
        [TestCase("OnRunRecBareCallUsedAsCondition")]
        [TestCase("OnRunRecBareCallUsedAsArgument")]
        [TestCase("DirectiveInsideStatement")]
        [TestCase("OnRunRecBareSingleStatementOfAssertError")]
        [TestCase("SingleStatementOfWithBlock")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsCauseJitLoadCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsCauseJitLoad);
            fixture.NoCodeFix(code, DiagnosticDescriptors.PartialRecordsCauseJitLoad);
        }

        private async Task TestFixAllAsync(string testCase, FixAllScope scope)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsCauseJitLoadCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.PartialRecordsCauseJitLoad,
                equivalenceKey: nameof(PartialRecordsCauseJitLoadCodeFixProvider),
                scope: scope);
        }
    }
}
