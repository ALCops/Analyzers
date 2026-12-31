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
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["ThisQualifiedGlobalVariable"],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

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
    public async Task NoDiagnostic(string testCase)
    {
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
    public async Task HasFix(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["ThisQualifiedGlobalVariable"],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
            .ConfigureAwait(false);

        var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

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
    public async Task NoFix(string testCase)
    {
        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
            .ConfigureAwait(false);

        var fixture = RoslynFixtureFactory.Create<UseSetAutoCalcFieldsForLoopsCodeFixProvider>(
            new CodeFixTestFixtureConfig
            {
                AdditionalAnalyzers = [_analyzer]
            });

        fixture.NoCodeFix(code, DiagnosticDescriptors.UseSetAutoCalcFieldsForLoops);
    }
}
