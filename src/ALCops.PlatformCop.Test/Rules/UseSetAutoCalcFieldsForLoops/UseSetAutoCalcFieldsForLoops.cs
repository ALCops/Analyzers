using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test;

public class UseSetAutoCalcFieldsForLoops : NavCodeAnalysisBase
{
    private AnalyzerTestFixture _fixture;
    private static readonly Analyzers.UseSetAutoCalcFieldsForLoops _analyzer = new();
    private string _testCasePath;

    [SetUp]
    public void Setup()
    {
        _fixture = RoslynFixtureFactory.Create<Analyzers.UseSetAutoCalcFieldsForLoops>();

        _testCasePath = Path.Combine(
            Directory.GetParent(
                Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                "Rules", nameof(UseSetAutoCalcFieldsForLoops));
    }

    [Test]
    [TestCase("FindSetRepeatUntil")]
    [TestCase("FindRepeatUntil")]
    [TestCase("WhileLoop")]
    [TestCase("ReportOnAfterGetRecord")]
    [TestCase("MultipleCalcFields")]
    [TestCase("NestedLoop")]
    [TestCase("NestedLoopInConditional")]
    [TestCase("ThisQualifiedGlobalVariable")]
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("BareSelfInTableExtensionFieldTrigger")]
    [TestCase("NamedVariableInTable")]
    [TestCase("NamedVariableInTableExtension")]
    [TestCase("NamedVariableInPage")]
    [TestCase("NamedVariableInPageExtension")]
    [TestCase("NamedVariableInRequestPage")]
    [TestCase("NamedVariableInDataItem")]
    [TestCase("NamedVariableInXmlPortElement")]
    [TestCase("GlobalVariable")]
    [TestCase("ParameterVariable")]
    [TestCase("ReturnValueVariable")]
    [TestCase("ParenthesizedReceiver")]
    [TestCase("NamespacedTableReference")]
    [TestCase("RecSelf")]
    [TestCase("BareSelf")]
    [TestCase("BareSelfInFieldTrigger")]
    [TestCase("ThisSelf")]
    [TestCase("MixedSelfForms")]
    [TestCase("MixedSelfFormsWithThis")]
    [TestCase("RecSelfInTableExtension")]
    [TestCase("BareSelfInTableExtension")]
    [TestCase("ThisSelfInTableExtension")]
    [TestCase("OnRunRec")]
    [TestCase("OnRunRecBare")]
    [TestCase("OnRunRecMixedForms")]
    [TestCase("OnRunRecNamespaced")]
    [TestCase("PageRec")]
    [TestCase("PageRecBare")]
    [TestCase("PageThisRec")]
    [TestCase("PageExtensionRec")]
    [TestCase("PageExtensionRecBare")]
    [TestCase("RequestPageRec")]
    [TestCase("RequestPageRecBare")]
    [TestCase("RequestPageThisRec")]
    [TestCase("ReportBodyRec")]
    [TestCase("XmlPortRequestPageRec")]
    [TestCase("DataItemBare")]
    [TestCase("DataItemThis")]
    [TestCase("DataItemLoopNamed")]
    [TestCase("DataItemLoopBare")]
    [TestCase("ReportExtensionDataItemNamed")]
    [TestCase("ReportExtensionDataItemBare")]
    [TestCase("XmlPortElement")]
    [TestCase("WithBlockBare")]
    [TestCase("ThisQualifiedGlobalBesideLocal")]
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "DataItemThis",
                "MixedSelfFormsWithThis",
                "PageThisRec",
                "ParenthesizedReceiver",
                "RequestPageThisRec",
                "ThisQualifiedGlobalBesideLocal",
                "ThisQualifiedGlobalVariable",
                "ThisSelf",
                "ThisSelfInTableExtension"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "BareSelfInTableExtension",
                "BareSelfInTableExtensionFieldTrigger",
                "NamedVariableInPageExtension",
                "NamedVariableInTableExtension",
                "PageExtensionRec",
                "PageExtensionRecBare",
                "RecSelfInTableExtension",
                "ReportExtensionDataItemBare",
                "ReportExtensionDataItemNamed",
                "ThisSelfInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseSetAutoCalcFieldsForLoops);
    }

    [Test]
    [TestCase("DifferentVariable")]
    [TestCase("CalcFieldsOutsideLoop")]
    [TestCase("CrossMethodCall")]
    [TestCase("SingleRecord")]
    [TestCase("CalcFieldsInIfBlock")]
    [TestCase("CalcFieldsInCaseBlock")]
    [TestCase("CalcFieldsInIfElseBlock")]
    [TestCase("TemporaryVariable")]
    [TestCase("TemporaryTableType")]
    [TestCase("ReportTemporaryTableType")]
    [TestCase("TemporaryXmlPortElement")]
    [TestCase("TemporaryDataItemBare")]
    [TestCase("ThisQualifiedGlobalLoopLocalCalcFields")]
    [TestCase("DataItemLocalNamedLikeDataItem")]
    [TestCase("SelfFormsInLoopOverOtherRecord")]
    [TestCase("ThisSelfInLoopOverOtherRecord")]
    [TestCase("OtherRecordInSelfLoop")]
    [TestCase("TemporaryTableTypeSelfForms")]
    [TestCase("TemporaryTableTypeThisSelf")]
    [TestCase("TemporaryPageRec")]
    [TestCase("StaticNextInSelfLoop")]
    [TestCase("ArrayElement")]
    [TestCase("XmlPortElementOnAfterGetRecord")]
    [TestCase("ReportExtensionModifiedDataItem")]
    public async Task NoDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "TemporaryTableTypeThisSelf",
                "ThisQualifiedGlobalLoopLocalCalcFields",
                "ThisSelfInLoopOverOtherRecord"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "ReportExtensionModifiedDataItem"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseSetAutoCalcFieldsForLoops);
    }

    [Test]
    [TestCase("FindSetRepeatUntil")]
    [TestCase("MultipleFields")]
    [TestCase("IfFindSetRepeatUntil")]
    [TestCase("IfFindSetBeginRepeatUntil")]
    [TestCase("ThisQualifiedGlobalVariable")]
    [TestCase("UnblockedThenBranch")]
    [TestCase("UnblockedThenBranchBeforeElse")]
    [TestCase("UnblockedThenBranchJoinsElse")]
    [TestCase("ReporterShape")]
    [TestCase("CommentAbove")]
    [TestCase("TrailingComment")]
    [TestCase("CalcFieldsLastInLoop")]
    [TestCase("SameLineBeforeNextStatement")]
    [TestCase("SameLineAfterPreviousStatement")]
    [TestCase("ExistingCallAppend")]
    [TestCase("ExistingCallInOuterBlock")]
    [TestCase("ExistingCallCleared")]
    [TestCase("ExistingCallSameField")]
    [TestCase("ExistingCallOtherVariable")]
    [TestCase("ExistingCallInBranch")]
    [TestCase("ExistingCallQuotedField")]
    [TestCase("ExistingCallWithDirective")]
    [TestCase("ExistingCallInsideConditionalDirective")]
    [TestCase("ExistingCallThenClear")]
    [TestCase("ExistingCallThenAssignment")]
    [TestCase("ExistingCallThenConditionalClear")]
    [TestCase("ExistingCallThenClearWithoutParentheses")]
    [TestCase("ExistingCallThenOtherVariableCleared")]
    [TestCase("ExistingCallThenClearInOuterLoop")]
    [TestCase("ExistingCallOuterLoopClearsOtherVariable")]
    [TestCase("IfWithoutFindAroundLoop")]
    [TestCase("IfWithFindOnOtherVariable")]
    [TestCase("StatementBetweenFindAndLoop")]
    [TestCase("IfConditionFindsInProcedure")]
    [TestCase("FetchThroughProcedureInSibling")]
    [TestCase("TwoProcedureCallsBeforeLoop")]
    [TestCase("ProcedureCallThenConditionProcedure")]
    [TestCase("LocalFetchedByOwnProcedure")]
    [TestCase("OnRunRecFetchAfterBranch")]
    [TestCase("LocalAssignedBeforeFetch")]
    [TestCase("LocalPositionedBeforeFetch")]
    [TestCase("OtherRecordPositionedBeforeOwnProcedure")]
    [TestCase("LocalFetchInConditionalExpression")]
    [TestCase("FetchTwoLevelsUp")]
    [TestCase("FetchBeforeEnclosingBlock")]
    [TestCase("FetchInsideBranchOfSibling")]
    [TestCase("FetchBeforeConditionalFetch")]
    [TestCase("FetchBeforeProcedureCall")]
    [TestCase("OuterLoopVariableInInnerLoop")]
    [TestCase("TwoBranchFetchesBeforeLoop")]
    [TestCase("IfFindSetWithoutParentheses")]
    [TestCase("MultiLineArgumentsWithComments")]
    [TestCase("ExistingCallAppendMultiLineArguments")]
    [TestCase("LoopAndCalcFieldsInsideSameIfBlock")]
    [TestCase("BlockCommentBeforeStatement")]
    [TestCase("BlockCommentBeforeSemicolon")]
    [TestCase("CommentAfterOpenParenAppended")]
    [TestCase("CommentsOnSharedLine")]
    [TestCase("OnRunRecBarePragma")]
    [TestCase("OnRunRecBareRegion")]
    [TestCase("PragmaAroundCalcFields")]
    [TestCase("RegionAroundCalcFields")]
    [TestCase("BlockCommentBelowStatement")]
    [TestCase("CommentBeforeNextStatementOnSameLine")]
    [TestCase("TrailingDocumentationComment")]
    [TestCase("CommentInsideBelowDirective")]
    [TestCase("CommentInsideBetweenStatements")]
    [TestCase("CommentInsideBelowDocumentationComment")]
    [TestCase("DocumentationCommentInside")]
    [TestCase("ActiveConditionalBlockBeforeCalcFields")]
    [TestCase("CommentInsideAfterPreviousStatement")]
    [TestCase("TwoCalcFieldsFixOne")]
    [TestCase("OnRunRecBareWithoutParentheses")]
    [TestCase("OnRunRecMixedForms")]
    [TestCase("OnRunRecBareEmbedded")]
    [TestCase("OnRunRecBareExistingCallAppend")]
    [TestCase("OnRunRecExistingBareCallAppend")]
    [TestCase("OnRunRecBareExistingCallThenClear")]
    [TestCase("OnRunRecBareExistingCallThenClearWithoutParentheses")]
    [TestCase("OnRunRecBareActiveDirectiveBeforeTarget")]
    [TestCase("OnRunRecBareInactiveDirectiveBeforeTarget")]
    [TestCase("OnRunRecBarePragmaBeforeTarget")]
    [TestCase("OnRunRecBareRegionBeforeTarget")]
    [TestCase("TableProcedureNamedLikeBuiltIn")]
    [TestCase("OnRunRecFetchAfterOwnProcedure")]
    [TestCase("OwnProcedureBeforeConditionalFetch")]
    [TestCase("OwnProcedurePropertySyntaxBeforeConditionalFetch")]
    [TestCase("VarParameterPropertySyntaxBeforeConditionalFetch")]
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("EventReceivesRecordAsVar")]
    [TestCase("OnRunRec")]
    [TestCase("OnRunRecBare")]
    [TestCase("PageRec")]
    [TestCase("PageRecBare")]
    [TestCase("PageThisRec")]
    [TestCase("DataItemLoopNamed")]
    [TestCase("DataItemLoopBare")]
    [TestCase("XmlPortElement")]
    [TestCase("ParenthesizedReceiver")]
    [TestCase("NamespacedTableReference")]
    [TestCase("WithBlockBare")]
    [TestCase("ThisQualifiedGlobalBesideLocalExistingCall")]
    public async Task HasFix(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "LocalFetchInConditionalExpression",
                "PageThisRec",
                "ParenthesizedReceiver",
                "ThisQualifiedGlobalBesideLocalExistingCall",
                "ThisQualifiedGlobalVariable"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword and conditional expressions require runtime version 14.0 (BC 2024 wave 2).");

        var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
            .ConfigureAwait(false);

        var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

        // TestCodeFix creates the diagnostic itself when the analyzer reports none, so assert it before the fix is applied.
        _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.UseSetAutoCalcFieldsForLoops);
        fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops);
    }

    [Test]
    [TestCase("ReporterShape")]
    [TestCase("TwoCalcFieldsSameLoop")]
    [TestCase("TwoLoops")]
    [TestCase("ExistingCallTwoCalcFields")]
    [TestCase("ExistingCallTwoLoops")]
    [TestCase("ExistingCallThenClearTwoCalcFields")]
    [TestCase("CommentsInMergedArguments")]
    [TestCase("DuplicateFieldCommentKept")]
    [TestCase("NestedLoops")]
    [TestCase("CalcFieldsBeforeInnerFetch")]
    [TestCase("EmbeddedTargetTwoCalcFields")]
    [TestCase("OnlyRemovableCallsOnLine")]
    [TestCase("CommentInsideSecondCallOnLine")]
    [TestCase("OnRunRecBareTwoCalcFields")]
    [TestCase("OnRunRecMixedForms")]
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("OnRunRecBareTwoLoops")]
    public async Task HasFixAll(string testCase)
    {
        var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
            .ConfigureAwait(false);

        var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

        fixture.TestFixAll(
            currentCode,
            expectedCode,
            DiagnosticIds.UseSetAutoCalcFieldsForLoops,
            codeFixIndex: 0,
            equivalenceKey: nameof(UseSetAutoCalcFieldsForLoopsCodeFixProvider));
    }

    [Test]
    [TestCase("ReporterShape")]
    [TestCase("TwoCalcFieldsSameLoop")]
    [TestCase("TwoLoops")]
    [TestCase("ExistingCallTwoCalcFields")]
    [TestCase("ExistingCallTwoLoops")]
    [TestCase("ExistingCallThenClearTwoCalcFields")]
    [TestCase("CommentsInMergedArguments")]
    [TestCase("DuplicateFieldCommentKept")]
    [TestCase("NestedLoops")]
    [TestCase("CalcFieldsBeforeInnerFetch")]
    [TestCase("EmbeddedTargetTwoCalcFields")]
    [TestCase("OnRunRecBareTwoCalcFields")]
    [TestCase("OnRunRecMixedForms")]
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("OnRunRecBareTwoLoops")]
    public async Task HasFixAllInProject(string testCase)
    {
        var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
            .ConfigureAwait(false);

        var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

        fixture.TestFixAll(
            currentCode,
            expectedCode,
            DiagnosticIds.UseSetAutoCalcFieldsForLoops,
            codeFixIndex: 0,
            equivalenceKey: nameof(UseSetAutoCalcFieldsForLoopsCodeFixProvider),
            scope: FixAllScope.Project);
    }

    [Test]
    [TestCase("IfNotCleanDirectiveAroundCalcFields")]
    [TestCase("ConditionalDirectiveBeforeTarget")]
    [TestCase("InactiveConditionalDirectiveBeforeTarget")]
    [TestCase("PragmaBeforeTarget")]
    [TestCase("RegionBeforeTarget")]
    [TestCase("CalcFieldsAsLoopBody")]
    [TestCase("CalcFieldsResultAssigned")]
    [TestCase("CalcFieldsSecondInIfBlock")]
    [TestCase("ExistingCallOutsideIfBlock")]
    [TestCase("ResetAndFindInSameStatement")]
    [TestCase("ResetBetweenReadAndLoop")]
    [TestCase("ResetAfterFetchInBlock")]
    [TestCase("NoFetchInMethod")]
    [TestCase("ResetInLoopAroundTarget")]
    [TestCase("ResetInWhileBody")]
    [TestCase("ExistingCallBeforeWhileWithReset")]
    [TestCase("RecSelf")]
    [TestCase("BareSelf")]
    [TestCase("ThisSelf")]
    [TestCase("RecSelfInTableExtension")]
    [TestCase("BareSelfInTableExtension")]
    [TestCase("ThisSelfInTableExtension")]
    [TestCase("BareSelfInFieldTrigger")]
    [TestCase("BareSelfInTableExtensionFieldTrigger")]
    [TestCase("PageExtensionRecBare")]
    [TestCase("RequestPageRecBare")]
    [TestCase("PageExtensionRec")]
    [TestCase("RequestPageRec")]
    [TestCase("RequestPageThisRec")]
    [TestCase("ReportBodyRec")]
    [TestCase("XmlPortRequestPageRec")]
    [TestCase("PageExtensionRecTemporary")]
    [TestCase("RequestPageRecTemporary")]
    [TestCase("OnRunRecBareResetBetweenReadAndLoop")]
    [TestCase("OnRunRecBareNoFetchInMethod")]
    [TestCase("OnRunRecBareActiveDirective")]
    [TestCase("OnRunRecOwnProcedureBeforeLoop")]
    [TestCase("OnRunRecBareOwnProcedureBeforeLoop")]
    [TestCase("ParameterOwnProcedureBeforeLoop")]
    [TestCase("ParameterFetchInVarProcedureBeforeLoop")]
    [TestCase("ParameterFetchedByOwnProcedure")]
    [TestCase("OnRunRecFetchInBranch")]
    [TestCase("OnRunRecFetchInCaseBranch")]
    [TestCase("ParameterFetchInConditionalExpression")]
    [TestCase("GlobalFetchInBranch")]
    [TestCase("LocalAssignedBeforeOwnProcedure")]
    [TestCase("LocalCopiedBeforeOwnProcedure")]
    [TestCase("LocalSetTableBeforeOwnProcedure")]
    [TestCase("LocalGetRecordBeforeOwnProcedure")]
    [TestCase("LocalGetRecordFromPageVariableBeforeOwnProcedure")]
    [TestCase("LocalGetRecordFromSubpageBeforeOwnProcedure")]
    [TestCase("LocalSetPositionBeforeOwnProcedure")]
    [TestCase("LocalSetPositionInLoopAroundTarget")]
    [TestCase("LocalSetPositionInWithBlock")]
    [TestCase("LocalSetPositionParenthesizedReceiver")]
    [TestCase("LocalTransferFieldsBeforeOwnProcedure")]
    [TestCase("LocalTransferFieldsInWithBlock")]
    [TestCase("ParameterSetPositionAfterFetch")]
    [TestCase("OnRunRecSetPositionAfterFetch")]
    [TestCase("PageRecSetPositionAfterFetch")]
    [TestCase("LocalAssignedBeforeConditionalFetch")]
    [TestCase("LocalAssignedInLoopAroundTarget")]
    [TestCase("ParameterOwnProcedurePropertySyntaxBeforeLoop")]
    [TestCase("ThisSelfOwnProcedureBeforeLoop")]
    [TestCase("BareSelfOwnProcedureBeforeLoop")]
    [TestCase("OnRunRecEventBeforeLoop")]
    [TestCase("WithBlockInsideFetch")]
    [TestCase("DirectiveInsideStatement")]
    [TestCase("IfCleanDirectiveAroundCalcFields")]
    [TestCase("OnRunRecBareInactiveDirective")]
    [TestCase("InactiveBranchResetsBeforeCalcFields")]
    [TestCase("InactiveElseBranchBeforeCalcFields")]
    [TestCase("DataItemBareOnAfterGetRecord")]
    public async Task NoFix(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "LocalSetPositionParenthesizedReceiver",
                "ParameterFetchInConditionalExpression",
                "RequestPageThisRec",
                "ThisSelf",
                "ThisSelfInTableExtension",
                "ThisSelfOwnProcedureBeforeLoop"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword and conditional expressions require runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "BareSelfInTableExtension",
                "BareSelfInTableExtensionFieldTrigger",
                "PageExtensionRec",
                "PageExtensionRecBare",
                "PageExtensionRecTemporary",
                "RecSelfInTableExtension",
                "ThisSelfInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

        // NoCodeFix also passes when the analyzer reports nothing.
        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseSetAutoCalcFieldsForLoops);
        fixture.NoCodeFix(code, DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops);
    }
}
