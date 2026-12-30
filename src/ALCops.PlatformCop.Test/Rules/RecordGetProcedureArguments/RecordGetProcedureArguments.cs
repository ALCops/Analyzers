using RoslynTestKit;

namespace ALCops.PlatformCop.Test;

public class RecordGetProcedureArguments : NavCodeAnalysisBase
{
    private AnalyzerTestFixture _fixture;
    private static readonly Analyzers.RecordGetProcedureArguments _analyzer = new();
    private string _testCasePath;

    [SetUp]
    public void Setup()
    {
        _fixture = RoslynFixtureFactory.Create<Analyzers.RecordGetProcedureArguments>();

        _testCasePath = Path.Combine(
            Directory.GetParent(
                Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                "Rules", nameof(RecordGetProcedureArguments));
    }

    [Test]
    [TestCase("ImplicitConversionCodeToEnum")]
    [TestCase("ImplicitConversionEnumToAnotherEnum")]
    [TestCase("RecordGetCodeFieldLengthTooLong")]
    [TestCase("RecordGetEnum")]
    [TestCase("RecordGetGlobalVariable")]
    [TestCase("RecordGetLocalVariable")]
    [TestCase("RecordGetMethod")]
    [TestCase("RecordGetOptionMemberAccessCrossTable")]
    [TestCase("RecordGetOptionMemberAccessMismatchPrimaryKey")]
    [TestCase("RecordGetParameter")]
    [TestCase("RecordGetReportDataItem")]
    [TestCase("RecordGetReturnValue")]
    [TestCase("RecordGetSetupTableIncorrectArgumentsProvided")]
    [TestCase("RecordGetSetupTableNoArgumentsProvided")]
    [TestCase("RecordGetXmlPortTableElement")]
    [TestCase("GetRecSelf")]
    [TestCase("GetBareSelf")]
    [TestCase("GetThisSelf")]
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["GetThisSelf"],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.RecordGetProcedureArguments);
    }

    [Test]
    [TestCase("ImplicitConversionBigIntegerToInteger")]
    [TestCase("ImplicitConversionIntegerToEnumFromInteger")]
    [TestCase("ImplicitConversionIntegerToOption")]
    [TestCase("ImplicitConversionLabelToCode")]
    [TestCase("PrimaryKeyAsInteger")]
    [TestCase("RecordGetBuiltInMethodRecordId")]
    [TestCase("RecordGetCode10ToCode20")]
    [TestCase("RecordGetDecimalToInteger")]
    [TestCase("RecordGetEnum")]
    [TestCase("RecordGetEnumFieldAccessCrossTable")]
    [TestCase("RecordGetFieldRecordId")]
    [TestCase("RecordGetGlobalVariable")]
    [TestCase("RecordGetLocalVariable")]
    [TestCase("RecordGetLocalVariableRecordId")]
    [TestCase("RecordGetMethod")]
    [TestCase("RecordGetMethodRecordId")]
    [TestCase("RecordGetOptionMemberAccessMatchesPrimaryKey")]
    [TestCase("RecordGetParameter")]
    [TestCase("RecordGetParameterRecordId")]
    [TestCase("RecordGetReportDataItem")]
    [TestCase("RecordGetReturnValue")]
    [TestCase("RecordGetReturnValueRecordId")]
    [TestCase("RecordGetSetupTableCorrectArgumentsProvided")]
    [TestCase("RecordGetSetupTableNoArgumentsProvided")]
    [TestCase("RecordGetXmlPortTableElement")]
    [TestCase("IsolatedStorageGetInTableProcedure")]
    [TestCase("IsolatedStorageGetInTableTrigger")]
    [TestCase("IsolatedStorageGetInTableExtension")]
    public async Task NoDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["IsolatedStorageGetInTableExtension"],
            testCase,
            "13.0",
            "AL 12 rejects a tableextension whose target is in the same module (AL0334).");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.RecordGetProcedureArguments);
    }
}
