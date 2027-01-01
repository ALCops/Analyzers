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
    [TestCase("FetchTwoLevelsUp")]
    [TestCase("FetchBeforeEnclosingBlock")]
    [TestCase("FetchThroughProcedureInSibling")]
    [TestCase("FetchInsideBranchOfSibling")]
    [TestCase("FetchBeforeConditionalFetch")]
    [TestCase("FetchBeforeProcedureCall")]
    [TestCase("OuterLoopVariableInInnerLoop")]
    [TestCase("TwoProcedureCallsBeforeLoop")]
    [TestCase("TwoBranchFetchesBeforeLoop")]
    [TestCase("ProcedureCallThenConditionProcedure")]
    [TestCase("IfFindSetWithoutParentheses")]
    [TestCase("MultiLineArgumentsWithComments")]
    [TestCase("ExistingCallAppendMultiLineArguments")]
    [TestCase("LoopAndCalcFieldsInsideSameIfBlock")]
    [TestCase("BlockCommentBeforeStatement")]
    [TestCase("BlockCommentBeforeSemicolon")]
    [TestCase("CommentAfterOpenParenAppended")]
    [TestCase("CommentsOnSharedLine")]
    [TestCase("CommentInsideAfterPreviousStatement")]
    [TestCase("TwoCalcFieldsFixOne")]
    [TestCase("FetchInVarParameterPropertySyntax")]
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("BareSelfFetchPropertySyntax")]
    [TestCase("ThisSelfFetchPropertySyntax")]
    [TestCase("NamedVariableFetchPropertySyntax")]
    [TestCase("EventReceivesRecordAsVar")]
    [TestCase("BareSelfInFieldTrigger")]
    [TestCase("BareSelfTableProcedureNamedLikeBuiltIn")]
    [TestCase("RecSelf")]
    [TestCase("BareSelf")]
    [TestCase("ThisSelf")]
    [TestCase("RecSelfInTableExtension")]
    [TestCase("BareSelfInTableExtension")]
    [TestCase("ThisSelfInTableExtension")]
    [TestCase("OnRunRec")]
    [TestCase("OnRunRecBare")]
    [TestCase("PageRec")]
    [TestCase("PageRecBare")]
    [TestCase("PageThisRec")]
    [TestCase("PageExtensionRecBare")]
    [TestCase("RequestPageRecBare")]
    [TestCase("DataItemLoopNamed")]
    [TestCase("DataItemLoopBare")]
    [TestCase("XmlPortElement")]
    [TestCase("ParenthesizedReceiver")]
    [TestCase("NamespacedTableReference")]
    [TestCase("WithBlockBare")]
    [TestCase("BareSelfWithoutParentheses")]
    [TestCase("BareSelfMixedForms")]
    [TestCase("BareSelfEmbedded")]
    [TestCase("BareSelfExistingCallAppend")]
    [TestCase("RecSelfExistingBareCallAppend")]
    [TestCase("BareSelfExistingCallThenClear")]
    [TestCase("BareSelfExistingCallThenClearWithoutParentheses")]
    [TestCase("ThisQualifiedGlobalBesideLocalExistingCall")]
    [TestCase("BareSelfFetchInTableProcedure")]
    [TestCase("ThisSelfFetchInTableProcedure")]
    [TestCase("BareSelfActiveDirectiveBeforeTarget")]
    [TestCase("BareSelfInactiveDirectiveBeforeTarget")]
    [TestCase("BareSelfPragmaBeforeTarget")]
    [TestCase("BareSelfRegionBeforeTarget")]
    public async Task HasFix(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "PageThisRec",
                "ThisQualifiedGlobalBesideLocalExistingCall",
                "ThisQualifiedGlobalVariable",
                "ThisSelf",
                "ThisSelfFetchInTableProcedure",
                "ThisSelfFetchPropertySyntax",
                "ThisSelfInTableExtension"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "BareSelfInTableExtension",
                "PageExtensionRecBare",
                "RecSelfInTableExtension",
                "ThisSelfInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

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
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("BareSelfTwoCalcFields")]
    [TestCase("MixedSelfForms")]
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
    [TestCase("UntilNextOnTwoRecords")]
    [TestCase("BareSelfTwoCalcFields")]
    [TestCase("MixedSelfForms")]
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
    [TestCase("IfCleanDirectiveAroundCalcFields")]
    [TestCase("PragmaAroundCalcFields")]
    [TestCase("RegionAroundCalcFields")]
    [TestCase("ConditionalDirectiveBeforeTarget")]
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
    [TestCase("BareSelfEventBeforeLoop")]
    [TestCase("RecSelfEventBeforeLoop")]
    [TestCase("ThisSelfEventBeforeLoop")]
    [TestCase("WithBlockInsideFetch")]
    [TestCase("BareSelfResetBetweenReadAndLoop")]
    [TestCase("BareSelfNoFetchInMethod")]
    [TestCase("DataItemBareOnAfterGetRecord")]
    [TestCase("BareSelfActiveDirective")]
    [TestCase("BareSelfPragma")]
    [TestCase("BareSelfRegion")]
    [TestCase("BareSelfInactiveDirective")]
    public async Task NoFix(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "ThisSelfEventBeforeLoop"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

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
