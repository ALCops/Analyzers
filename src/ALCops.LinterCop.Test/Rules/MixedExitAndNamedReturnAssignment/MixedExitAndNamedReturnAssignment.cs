using RoslynTestKit;

namespace ALCops.LinterCop.Test;

public class MixedExitAndNamedReturnAssignment : NavCodeAnalysisBase
{
    private AnalyzerTestFixture _fixture;
    private string _testCasePath;

    [SetUp]
    public void Setup()
    {
        _testCasePath = Path.Combine(
            Directory.GetParent(
                Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
            "Rules", nameof(MixedExitAndNamedReturnAssignment));

        _fixture = RoslynFixtureFactory.Create<Analyzers.MixedExitAndNamedReturnAssignment>(
            new AnalyzerTestFixtureConfig
            {
                RuleSetPath = Path.Combine(_testCasePath, $"{nameof(MixedExitAndNamedReturnAssignment)}.ruleset.json")
            });
    }

    [Test]
    [TestCase("NamedSimpleAssignmentAndExitCases")]
    [TestCase("NamedBranchAssignmentAndExitCases")]
    [TestCase("ReturnVariableShadowsFieldBareSelf")]
    [TestCase("ReturnVariableShadowsFieldBareSelfInTableExtension")]
    [TestCase("ReturnVariableShadowsFieldPageBareSelf")]
    [TestCase("ReturnVariableShadowsFieldPageExtensionBareSelf")]
    [TestCase("ReturnVariableShadowsFieldRequestPageBareSelf")]
    [TestCase("ReturnVariableShadowsFieldXmlportRequestPageBareSelf")]
    [TestCase("NamedReturnInPageTrigger")]
    [TestCase("CompoundAssignmentNamedReturn")]
    [TestCase("TextIndexWriteNamedReturn")]
    [TestCase("ArrayElementWriteNamedReturn")]
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["ReturnVariableShadowsFieldBareSelfInTableExtension",
             "ReturnVariableShadowsFieldPageExtensionBareSelf"],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.MixedExitAndNamedReturnAssignment);
    }

    [Test]
    [TestCase("NamedOnlyAssignment")]
    [TestCase("NamedOnlyExit")]
    [TestCase("UnnamedExitAndLocalAssignment")]
    [TestCase("TryFunctionExcluded")]
    [TestCase("NamedCaseOnlyAssignments")]
    [TestCase("NamedIfElseIfElseOnlyExit")]
    [TestCase("NamedNestedIfElseIfOnlyAssignments")]
    [TestCase("TriggerOnlyExitCases")]
    [TestCase("NamedFieldSameNameOnlyExit")]
    [TestCase("FieldSameNameRecSelf")]
    [TestCase("FieldSameNameRecSelfInTableExtension")]
    [TestCase("FieldSameNameThisSelf")]
    [TestCase("FieldSameNameThisSelfInTableExtension")]
    [TestCase("FieldSameNamePageRec")]
    [TestCase("FieldSameNamePageExtensionRec")]
    [TestCase("FieldSameNameRequestPageRec")]
    [TestCase("FieldSameNameXmlportRequestPageRec")]
    [TestCase("FieldSameNamePageThisRec")]
    [TestCase("FieldSameNameRequestPageThisRec")]
    [TestCase("FieldSameNameXmlportRequestPageThisRec")]
    [TestCase("FieldSameNameReportDataItem")]
    [TestCase("FieldSameNameReportExtension")]
    [TestCase("FieldSameNameXmlportElement")]
    [TestCase("FieldSameNameNamespaced")]
    [TestCase("FieldSameNameWithStatement")]
    [TestCase("GlobalVariableSameNameThisSelf")]
    [TestCase("SetterCallSameNameNamedVariable")]
    [TestCase("SetterCallSameNameThisSelf")]
    [TestCase("ReturnRecordFieldWriteNamedVariable")]
    [TestCase("CompoundAssignmentFieldSameNameRecSelf")]
    [TestCase("LoopVariableNamedReturn")]
    [TestCase("TextIndexWriteFieldSameNameRecSelf")]
    [TestCase("TextIndexReadNamedReturn")]
    [TestCase("ArrayElementWriteGlobalVariableThisSelf")]
    [TestCase("ArrayElementFieldWriteNamedReturn")]
    public async Task NoDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["FieldSameNameRecSelfInTableExtension",
             "FieldSameNamePageExtensionRec",
             "FieldSameNameReportExtension"],
            testCase,
            "13.0",
            "No support for extensions when the target itself is declared in the same module");

        SkipTestIfVersionIsTooLow(
            ["FieldSameNameThisSelf",
             "FieldSameNameThisSelfInTableExtension",
             "FieldSameNamePageThisRec",
             "FieldSameNameRequestPageThisRec",
             "FieldSameNameXmlportRequestPageThisRec",
             "GlobalVariableSameNameThisSelf",
             "ArrayElementWriteGlobalVariableThisSelf",
             "SetterCallSameNameThisSelf"],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.MixedExitAndNamedReturnAssignment);
    }
}