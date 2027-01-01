using RoslynTestKit;

namespace ALCops.PlatformCop.Test;

public class RecordGetProcedureArguments : NavCodeAnalysisBase
{
    private AnalyzerTestFixture _fixture;
    private AnalyzerTestFixture _errorTolerantFixture;
    private static readonly Analyzers.RecordGetProcedureArguments _analyzer = new();
    private string _testCasePath;

    [SetUp]
    public void Setup()
    {
        _fixture = RoslynFixtureFactory.Create<Analyzers.RecordGetProcedureArguments>();

        _errorTolerantFixture = RoslynFixtureFactory.Create<Analyzers.RecordGetProcedureArguments>(
            new AnalyzerTestFixtureConfig
            {
                ThrowsWhenInputDocumentContainsError = false
            });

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
    [TestCase("BareSelfInFieldTrigger")]
    [TestCase("GetBareSelf")]
    [TestCase("GetThisSelf")]
    [TestCase("GetRecSelfInTableExtension")]
    [TestCase("GetBareSelfInTableExtension")]
    [TestCase("GetThisSelfInTableExtension")]
    [TestCase("GetTableNoOnRunRec")]
    [TestCase("GetTableNoOnRunBare")]
    [TestCase("GetPageRec")]
    [TestCase("GetPageBare")]
    [TestCase("GetPageThisRec")]
    [TestCase("GetPageExtensionRec")]
    [TestCase("GetPageExtensionBare")]
    [TestCase("GetRequestPageRec")]
    [TestCase("GetRequestPageBare")]
    [TestCase("GetRequestPageThisRec")]
    [TestCase("GetXmlPortRequestPageRec")]
    [TestCase("GetXmlPortRequestPageBareSelf")]
    [TestCase("GetXmlPortRequestPageThisRec")]
    [TestCase("GetRequestPageNamedVariableInReportExtension")]
    [TestCase("GetDataItemNamed")]
    [TestCase("GetDataItemBare")]
    [TestCase("GetDataItemNestedBare")]
    [TestCase("GetDataItemInReportExtension")]
    [TestCase("GetXmlPortElementNamed")]
    [TestCase("GetNamespacedNamedVariable")]
    [TestCase("GetWithoutParentheses")]
    [TestCase("OptionArgumentCrossTableSelf")]
    [TestCase("OptionArgumentOtherFieldTableNoOnRunRec")]
    [TestCase("OptionArgumentOtherFieldTableNoOnRunBare")]
    [TestCase("OptionArgumentOtherFieldPageRec")]
    [TestCase("OptionArgumentOtherFieldPageBare")]
    [TestCase("OptionArgumentOtherFieldPageThisRec")]
    [TestCase("OptionArgumentOtherFieldPageExtensionRec")]
    [TestCase("OptionArgumentOtherFieldPageExtensionBare")]
    [TestCase("OptionArgumentOtherFieldRequestPageRec")]
    [TestCase("OptionArgumentOtherFieldRequestPageBare")]
    [TestCase("OptionArgumentOtherFieldRequestPageThisRec")]
    [TestCase("OptionArgumentOtherFieldXmlPortRequestPageRec")]
    [TestCase("OptionArgumentOtherFieldXmlPortRequestPageBareSelf")]
    [TestCase("OptionArgumentOtherFieldXmlPortRequestPageThisRec")]
    [TestCase("OptionArgumentOtherFieldRequestPageNamedVariableInReportExtension")]
    [TestCase("OptionArgumentOtherFieldDataItemNamed")]
    [TestCase("OptionArgumentOtherFieldDataItemBare")]
    [TestCase("OptionArgumentOtherFieldDataItemNestedBare")]
    [TestCase("OptionArgumentOtherFieldDataItemInReportExtension")]
    [TestCase("OptionArgumentOtherFieldXmlPortElementNamed")]
    [TestCase("OptionArgumentOtherFieldNamespacedNamedVariable")]
    [TestCase("OptionArgumentOtherFieldSelfForNamedVariable")]
    [TestCase("OptionArgumentOtherFieldSelfForNamedVariableInTableExtension")]
    [TestCase("OptionArgumentOtherFieldParenthesized")]
    [TestCase("OptionArgumentOtherFieldParenthesizedInstance")]
    [TestCase("OptionArgumentOtherFieldRecSelf")]
    [TestCase("OptionArgumentOtherFieldRecSelfInTableExtension")]
    [TestCase("OptionArgumentOtherFieldBareSelf")]
    [TestCase("OptionArgumentOtherFieldBareSelfInTableExtension")]
    [TestCase("OptionArgumentOtherFieldThisSelf")]
    [TestCase("OptionArgumentOtherFieldThisSelfInTableExtension")]
    [TestCase("OptionArgumentExtensionFieldRecSelf")]
    [TestCase("OptionArgumentExtensionFieldBareSelf")]
    [TestCase("GetImplicitPrimaryKey")]
    public async Task HasDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["OptionArgumentOtherFieldParenthesizedInstance"],
            testCase,
            "14.0",
            "A parenthesized field before '::' is a syntax error (AL0104) on compilers older than runtime 14.0.");

        SkipTestIfVersionIsTooLow(
            [
                "GetThisSelf",
                "GetThisSelfInTableExtension",
                "GetPageThisRec",
                "GetRequestPageThisRec",
                "GetXmlPortRequestPageThisRec",
                "OptionArgumentOtherFieldThisSelf",
                "OptionArgumentOtherFieldThisSelfInTableExtension",
                "OptionArgumentOtherFieldPageThisRec",
                "OptionArgumentOtherFieldRequestPageThisRec",
                "OptionArgumentOtherFieldXmlPortRequestPageThisRec",
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "GetRecSelfInTableExtension",
                "GetBareSelfInTableExtension",
                "GetPageExtensionRec",
                "GetPageExtensionBare",
                "GetRequestPageNamedVariableInReportExtension",
                "GetDataItemInReportExtension",
                "OptionArgumentOtherFieldRecSelfInTableExtension",
                "OptionArgumentOtherFieldBareSelfInTableExtension",
                "OptionArgumentExtensionFieldRecSelf",
                "OptionArgumentExtensionFieldBareSelf",
                "OptionArgumentOtherFieldSelfForNamedVariableInTableExtension",
                "OptionArgumentOtherFieldPageExtensionRec",
                "OptionArgumentOtherFieldPageExtensionBare",
                "OptionArgumentOtherFieldRequestPageNamedVariableInReportExtension",
                "OptionArgumentOtherFieldDataItemInReportExtension",
            ],
            testCase,
            "13.0",
            "AL 12 rejects an extension whose target is in the same module (AL0334).");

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
    [TestCase("OptionArgumentRecSelf")]
    [TestCase("OptionArgumentBareSelf")]
    [TestCase("OptionArgumentThisSelf")]
    [TestCase("OptionArgumentRecSelfInTableExtension")]
    [TestCase("OptionArgumentBareSelfInTableExtension")]
    [TestCase("OptionArgumentThisSelfInTableExtension")]
    [TestCase("OptionArgumentTableNoOnRunRec")]
    [TestCase("OptionArgumentTableNoOnRunBare")]
    [TestCase("OptionArgumentPageRec")]
    [TestCase("OptionArgumentPageBare")]
    [TestCase("OptionArgumentPageThisRec")]
    [TestCase("OptionArgumentPageExtensionRec")]
    [TestCase("OptionArgumentPageExtensionBare")]
    [TestCase("OptionArgumentRequestPageRec")]
    [TestCase("OptionArgumentRequestPageBare")]
    [TestCase("OptionArgumentRequestPageThisRec")]
    [TestCase("OptionArgumentXmlPortRequestPageRec")]
    [TestCase("OptionArgumentXmlPortRequestPageBareSelf")]
    [TestCase("OptionArgumentXmlPortRequestPageThisRec")]
    [TestCase("OptionArgumentRequestPageNamedVariableInReportExtension")]
    [TestCase("OptionArgumentDataItemNamed")]
    [TestCase("OptionArgumentDataItemBare")]
    [TestCase("OptionArgumentDataItemNestedBare")]
    [TestCase("OptionArgumentDataItemInReportExtension")]
    [TestCase("OptionArgumentXmlPortElementNamed")]
    [TestCase("OptionArgumentNamespacedNamedVariable")]
    [TestCase("RecordGetRecordIdSelf")]
    [TestCase("OtherBuiltInGetInTable")]
    [TestCase("UserProcedureNamedGet")]
    [TestCase("OptionArgumentOtherVariable")]
    [TestCase("OptionArgumentParenthesized")]
    [TestCase("OptionArgumentParenthesizedInstance")]
    [TestCase("OptionArgumentSelfForNamedVariable")]
    [TestCase("OptionArgumentSelfForNamedVariableInTableExtension")]
    [TestCase("GetImplicitPrimaryKey")]
    public async Task NoDiagnostic(string testCase)
    {
        SkipTestIfVersionIsTooLow(
            ["OptionArgumentParenthesizedInstance"],
            testCase,
            "14.0",
            "A parenthesized field before '::' is a syntax error (AL0104) on compilers older than runtime 14.0.");

        SkipTestIfVersionIsTooLow(
            [
                "OptionArgumentThisSelf",
                "OptionArgumentThisSelfInTableExtension",
                "OptionArgumentPageThisRec",
                "OptionArgumentRequestPageThisRec",
                "OptionArgumentXmlPortRequestPageThisRec",
            ],
            testCase,
            "14.0",
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

        SkipTestIfVersionIsTooLow(
            [
                "IsolatedStorageGetInTableExtension",
                "OptionArgumentRecSelfInTableExtension",
                "OptionArgumentBareSelfInTableExtension",
                "OptionArgumentPageExtensionRec",
                "OptionArgumentPageExtensionBare",
                "OptionArgumentRequestPageNamedVariableInReportExtension",
                "OptionArgumentDataItemInReportExtension",
                "OptionArgumentSelfForNamedVariableInTableExtension",
            ],
            testCase,
            "13.0",
            "AL 12 rejects an extension whose target is in the same module (AL0334).");

        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.RecordGetProcedureArguments);
    }

    [Test]
    [TestCase("GetTableWithoutPrimaryKey")]
    public async Task NoDiagnosticInDocumentWithErrors(string testCase)
    {
        var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
            .ConfigureAwait(false);

        // An analyzer that throws reports nothing under its own ID, so the marker assertion alone would pass.
        _errorTolerantFixture.NoException(code.Replace("[|", "").Replace("|]", ""));
        _errorTolerantFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.RecordGetProcedureArguments);
    }
}
