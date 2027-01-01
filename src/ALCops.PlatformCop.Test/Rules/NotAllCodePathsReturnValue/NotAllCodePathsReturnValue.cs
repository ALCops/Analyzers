using RoslynTestKit;

namespace ALCops.PlatformCop.Test;

public class NotAllCodePathsReturnValue : NavCodeAnalysisBase
{
    private const string DefaultInterfaceMethodGateReason =
        "Default interface method bodies need runtime 18.0; the harness compiles at the SDK's current release.";

    private AnalyzerTestFixture _fixture;
    private AnalyzerTestFixture _errorTolerantFixture;
    private string _testCasePath;

    [SetUp]
    public void Setup()
    {
        _fixture = RoslynFixtureFactory.Create<Analyzers.NotAllCodePathsReturnValue>();

        _errorTolerantFixture = RoslynFixtureFactory.Create<Analyzers.NotAllCodePathsReturnValue>(
            new AnalyzerTestFixtureConfig
            {
                ThrowsWhenInputDocumentContainsError = false
            });

        _testCasePath = Path.Combine(
            Directory.GetParent(
                Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
            "Rules", nameof(NotAllCodePathsReturnValue));
    }

    [Test]
    [TestCase("UnnamedNoExit")]
    [TestCase("UnnamedIfWithoutElse")]
    [TestCase("NamedAssignedOnlyInIf")]
    [TestCase("NamedLoopMayNotAssign")]
    [TestCase("UnnamedCaseWithoutElse")]
    [TestCase("UnnamedIfElseIfElseMissingReturn")]
    [TestCase("NamedNestedIfElseIfMissingAssignment")]
    [TestCase("NamedPassedAsByValueArgument")]
    [TestCase("NamedNotAssignedFieldSameName")]
    [TestCase("NamedIfConditionShortCircuit")]
    [TestCase("NamedWhileConditionShortCircuit")]
    [TestCase("NamedAssignedInIncompleteEnumCase")]
    [TestCase("NamedAssignedInExtensibleEnumCase")]
    [TestCase("NamedRepeatUntilBreakSkipsCondition")]
    [TestCase("UnnamedCaseTrueWithoutElse")]
    [TestCase("UnnamedUserDefinedFieldErrorNotTerminating")]
    [TestCase("NamedRecordEmptyBody")]
    [TestCase("NamedRecordFieldAssignedOnlyInIf")]
    [TestCase("NamedRecordOtherFieldAssigned")]
    [TestCase("NamedRecordFieldReadOnly")]
    [TestCase("NamedRecordFieldInvocationOnlyInIf")]
    [TestCase("NamedRecordOtherFieldInvocations")]
    [TestCase("NamedRecordFieldPassedByValue")]
    [TestCase("NamedArrayElementAssignedOnlyInIf")]
    [TestCase("NamedIndexOrElementOnlyRead")]
    [TestCase("NamedRecordOwnRecordBareSelf")]
    [TestCase("NamedRecordOwnRecordBareSelfInTableExtension")]
    [TestCase("NamedRecordOwnRecordPageBareSelf")]
    [TestCase("NamedRecordOwnRecordPageRec")]
    [TestCase("NamedRecordOwnRecordRecSelf")]
    [TestCase("NamedRecordOwnRecordRecSelfInTableExtension")]
    [TestCase("NamedRecordOwnRecordThisSelf")]
    [TestCase("NamedRecordOwnRecordThisSelfInTableExtension")]
    [TestCase("NamedNestedCallReadsByValue")]
    [TestCase("NamedNestedCallShortCircuit")]
    [TestCase("NamedRecordDataItemNamed")]
    [TestCase("NamedRecordOwnRecordPageThisRec")]
    [TestCase("NamedRecordOwnRecordRequestPageThisRec")]
    [TestCase("NamedRecordXmlPortElement")]
    [TestCase("NamedLaterCaseLabelMayNotRun")]
    [TestCase("NamedRecordWithStatementOtherRecord")]
    [TestCase("NamedShortCircuitUnderOtherOperator")]
    [TestCase("UnnamedWithStatementBareExit")]
    [TestCase("UnnamedWithStatementMissingReturn")]
    [TestCase("NamedAccessOperandShortCircuit")]
    [TestCase("NamedForEachLoopVariable")]
    [TestCase("NamedInListLaterItem")]
    [TestCase("NamedInterfaceTypeTestOperand")]
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["NamedAssignedInExtensibleEnumCase"],
            testCase,
            "13.0",
            "Extending an enum declared in the same module requires runtime version 13.0.");

        SkipTestIfVersionIsTooLow(
            [
                "NamedRecordOwnRecordBareSelfInTableExtension",
                "NamedRecordOwnRecordRecSelfInTableExtension",
                "NamedRecordOwnRecordThisSelfInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        SkipTestIfVersionIsTooLow(
            [
                "NamedRecordOwnRecordPageThisRec",
                "NamedRecordOwnRecordRequestPageThisRec",
                "NamedRecordOwnRecordThisSelf",
                "NamedRecordOwnRecordThisSelfInTableExtension"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            ["NamedInterfaceTypeTestOperand"],
            testCase,
            "14.0",
            "The 'is' and 'as' operators on interfaces require runtime version 14.0.");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
    }

    [Test]
    [TestCase("UnnamedImmediateExit")]
    [TestCase("UnnamedIfElseBothExit")]
    [TestCase("NamedDirectAssignment")]
    [TestCase("NamedAssignmentInBothBranches")]
    [TestCase("NamedAssignedBeforeConditional")]
    [TestCase("TryFunctionExcluded")]
    [TestCase("NamedCaseAllBranchesAssigned")]
    [TestCase("UnnamedIfElseIfElseAllReturn")]
    [TestCase("NamedNestedIfElseIfAssigned")]
    [TestCase("TriggerCases")]
    [TestCase("UnnamedIfElseErrorTerminates")]
    [TestCase("UnnamedIfElseFieldErrorTerminates")]
    [TestCase("NamedIfElseErrorTerminates")]
    [TestCase("NamedIfElseFieldErrorTerminates")]
    [TestCase("UnnamedCaseElseErrorTerminates")]
    [TestCase("UnnamedCaseElseFieldErrorTerminates")]
    [TestCase("UnnamedCaseElseExitTerminates")]
    [TestCase("UnnamedCaseTrueElseExitTerminates")]
    [TestCase("UnnamedGuardClauseErrorFirst")]
    [TestCase("UnnamedGuardClauseFieldErrorFirst")]
    [TestCase("UnnamedIfElseFieldRefFieldErrorTerminates")]
    [TestCase("NamedInitializedByVarArgument")]
    [TestCase("NamedInitializedByVarArgumentInCondition")]
    [TestCase("NamedIfConditionGuaranteedLeft")]
    [TestCase("NamedInitializedByReceiverCall")]
    [TestCase("NamedInitializedByJsonObjectGet")]
    [TestCase("NamedInitializedByIsolatedStorage")]
    [TestCase("NamedInitializedByCaseSelector")]
    [TestCase("NamedInitializedByWhileCondition")]
    [TestCase("NamedWhileConditionGuaranteedLeft")]
    [TestCase("NamedInitializedByRepeatUntilCondition")]
    [TestCase("NamedInitializedByForBounds")]
    [TestCase("NamedInitializedByForEachCollection")]
    [TestCase("NamedAssignedInExhaustiveTextEncodingCase")]
    [TestCase("NamedIfConditionParenthesizedGuaranteedLeft")]
    [TestCase("NamedInitializedByTernaryCondition")]
    [TestCase("NamedRecordFieldAssignment")]
    [TestCase("NamedRecordFieldAssignedAndInserted")]
    [TestCase("NamedRecordFieldAssignedInBothBranches")]
    [TestCase("NamedTemporaryRecordPassedAsVarArgument")]
    [TestCase("NamedTemporaryRecordPassedToNonTemporaryVarArgument")]
    [TestCase("NamedRecordFilteredOnly")]
    [TestCase("NamedRecordClearedThenFieldAssigned")]
    [TestCase("NamedRecordClearedOnly")]
    [TestCase("NamedRecordInitOnly")]
    [TestCase("NamedRecordViewConfiguredOnly")]
    [TestCase("NamedRecordReadIsolationAssignment")]
    [TestCase("NamedRecordFieldInitializedByVarArgument")]
    [TestCase("NamedRecordFieldInitializedByReceiver")]
    [TestCase("NamedArrayElementWrite")]
    [TestCase("NamedRecordArrayElementWrite")]
    [TestCase("NamedRecordInitializedByUserProcedure")]
    [TestCase("NamedRecordNamespaced")]
    [TestCase("NamedTextIndexWrite")]
    [TestCase("UnnamedFieldErrorBareSelf")]
    [TestCase("UnnamedFieldErrorBareSelfInTableExtension")]
    [TestCase("UnnamedFieldErrorDataItemNamed")]
    [TestCase("UnnamedFieldErrorNamedVariable")]
    [TestCase("UnnamedFieldErrorNamespaced")]
    [TestCase("UnnamedFieldErrorPageBareSelf")]
    [TestCase("UnnamedFieldErrorPageBareSelfInPageExtension")]
    [TestCase("UnnamedFieldErrorPageRec")]
    [TestCase("UnnamedFieldErrorPageRecInPageExtension")]
    [TestCase("UnnamedFieldErrorPageThisRec")]
    [TestCase("UnnamedFieldErrorRecSelf")]
    [TestCase("UnnamedFieldErrorRecSelfInTableExtension")]
    [TestCase("UnnamedFieldErrorRequestPageBareSelf")]
    [TestCase("UnnamedFieldErrorRequestPageRec")]
    [TestCase("UnnamedFieldErrorRequestPageThisRec")]
    [TestCase("UnnamedFieldErrorThisSelf")]
    [TestCase("UnnamedFieldErrorThisSelfInTableExtension")]
    [TestCase("UnnamedFieldErrorXmlPortElement")]
    [TestCase("UnnamedFieldRefFieldErrorWithoutParentheses")]
    [TestCase("NamedInitializedInAssignmentValue")]
    [TestCase("NamedInitializedInNestedArgument")]
    [TestCase("NamedInitializedByFirstCaseLabel")]
    [TestCase("NamedInitializedInBareCallArgumentPageBareSelf")]
    [TestCase("NamedInitializedInTargetIndex")]
    [TestCase("NamedInitializedUnderOtherOperator")]
    [TestCase("NamedRecordWithStatement")]
    [TestCase("UnnamedWithStatementExit")]
    [TestCase("NamedForLoopVariable")]
    [TestCase("NamedInListGuaranteedItem")]
    [TestCase("NamedInitializedInAccessOperand")]
    public async Task NoDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["NamedInitializedByIsolatedStorage"],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            ["NamedInitializedByTernaryCondition"],
            testCase,
            "14.0",
            "The ternary conditional expression requires runtime version 14.0.");

        SkipTestIfVersionIsTooLow(
            ["NamedRecordReadIsolationAssignment"],
            testCase,
            "11.0",
            "The ReadIsolation record property requires runtime version 11.0.");

        SkipTestIfVersionIsTooLow(
            [
                "UnnamedFieldErrorBareSelfInTableExtension",
                "UnnamedFieldErrorPageBareSelfInPageExtension",
                "UnnamedFieldErrorPageRecInPageExtension",
                "UnnamedFieldErrorRecSelfInTableExtension",
                "UnnamedFieldErrorThisSelfInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        SkipTestIfVersionIsTooLow(
            [
                "UnnamedFieldErrorPageThisRec",
                "UnnamedFieldErrorRequestPageThisRec",
                "UnnamedFieldErrorThisSelf",
                "UnnamedFieldErrorThisSelfInTableExtension"
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
        _fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
    }

    // An interface method with a default body (runtime 18.0) is analyzed like a codeunit method,
    // including an empty body; an abstract member has no body and is never reported.
    [Test]
    [TestCase("InterfaceDefaultBodyMissingReturn")]
    [TestCase("InterfaceDefaultBodyEmpty")]
    public async Task HasDiagnosticInterface(string testCase)
    {
        RequireMinimumVersion("18.0", DefaultInterfaceMethodGateReason);

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
    }

    [Test]
    [TestCase("InterfaceDefaultBodyAllPathsReturn")]
    [TestCase("InterfaceAbstractWithReturnType")]
    public async Task NoDiagnosticInterface(string testCase)
    {
        RequireMinimumVersion("18.0", DefaultInterfaceMethodGateReason);

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
        _fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
    }

    [Test]
    [TestCase("UnnamedIfElseErrorUnboundArgumentTerminates")]
    [TestCase("UnnamedIfElseFieldErrorUnboundArgumentTerminates")]
    [TestCase("UnnamedIfElseFieldRefFieldErrorUnboundArgumentTerminates")]
    [TestCase("UnnamedFieldErrorBareSelfUnboundArgument")]
    [TestCase("UnnamedFieldErrorBareSelfUnboundArgumentInTableExtension")]
    public async Task NoDiagnosticInDocumentWithErrors(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            [
                "UnnamedFieldErrorBareSelfUnboundArgumentInTableExtension"
            ],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _errorTolerantFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
    }

    [Test]
    [TestCase("UnnamedUserDefinedErrorUnboundArgumentNotTerminating")]
    public async Task HasDiagnosticInDocumentWithErrors(string testCase)
    {
        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _errorTolerantFixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.NotAllCodePathsReturnValue);
    }
}