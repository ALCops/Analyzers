using ALCops.ApplicationCop.CodeFixes;
using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class TableDataAccessUnusedPermissions : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.TableDataAccessUnusedPermissions _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.TableDataAccessUnusedPermissions>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(TableDataAccessUnusedPermissions));
        }

        [Test]
        [TestCase("EntireEntryUnused")]
        [TestCase("PartialCharsUnused")]
        [TestCase("MultipleUnusedEntries")]
        [TestCase("NoCodeInCodeunit")]
        [TestCase("UnusedOnReport")]
        [TestCase("UnusedOnQuery")]
        [TestCase("UnusedOnXmlPort")]
        [TestCase("TemporaryRecord")]
        [TestCase("ParameterPartialUnused")]
        [TestCase("ReportDataItemPartialUnused")]
        [TestCase("ThisKeywordPartialUnused")]
        [TestCase("TableTypeTemporaryUnused")]
        [TestCase("XmlPortUseTemporaryUnused")]
        [TestCase("RecordRefNoDbOperation")]
        [TestCase("RecordRefFieldRefValueOnly")]
        [TestCase("RecordRefNameShadowedByLocalRecord")]
        [TestCase("TemporaryLocalShadowsGlobalRecord")]
        [TestCase("TemporaryLocalShadowsGlobalRecordRef")]
        [TestCase("TemporaryNamedReturnShadowsGlobalRecord")]
        [TestCase("LocalCodeunitShadowsGlobalRecord")]
        [TestCase("NextPartialUnused")]
        [TestCase("DeleteAllReadStillImplied")]
        [TestCase("ModifyAllReadStillImplied")]
        [TestCase("DataTransferPartialUnused")]
        [TestCase("DataTransferCopyRowsDestinationPartialUnused")]
        [TestCase("DataTransferOnlyBuilderCalls")]
        [TestCase("DataTransferUnrelatedRecordMethodNamedCopyRows")]
        [TestCase("DataTransferGlobalVariableUnrelatedUnused")]
        [TestCase("DataTransferParameterUnrelatedUnused")]
        [TestCase("DataTransferWithoutParenthesesUnrelatedUnused")]
        [TestCase("DataTransferMultipleSetTablesUnrelatedUnused")]
        [TestCase("DataTransferThisKeywordPartialUnused")]
        [TestCase("DataTransferSequentialSetTablesPartialUnused")]
        [TestCase("DataTransferSequentialSetTablesFirstGroupPartialUnused")]
        [TestCase("DataTransferLoopCarriedSetTablesUnrelatedUnused")]
        [TestCase("ReportAccessByPermissionNotAUse")]
        [TestCase("ReportAccessByPermissionDuplicateUnused")]
        [TestCase("ReportDataItemBarePartialUnused")]
        [TestCase("ReportDataItemUseTemporaryBareModify")]
        [TestCase("ReportDataItemTableTypeTemporaryBareModify")]
        [TestCase("TableTypeTemporaryBareSelf")]
        [TestCase("TableTypeTemporaryBareSelfWithoutParentheses")]
        [TestCase("ReportDataItemBarePartialUnusedWithoutParentheses")]
        [TestCase("UserProcedureNamedLikeDbMethodBareCall")]
        [TestCase("VariableNamedLikeDbMethodWithoutParentheses")]
        [TestCase("ModifyReportNestedDataItemBareSelfOuterUnused")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ThisKeywordPartialUnused", "DataTransferThisKeywordPartialUnused"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TableDataAccessUnusedPermissions);
        }

        [Test]
        [TestCase("AllPermissionsUsed")]
        [TestCase("PageSourceTable")]
        [TestCase("TestCodeunitDisabled")]
        [TestCase("ReadUsed")]
        [TestCase("ReportDataItemRead")]
        [TestCase("QueryDataItemRead")]
        [TestCase("PermissionSet")]
        [TestCase("PermissionSetExtension")]
        [TestCase("SystemTable")]
        [TestCase("ParameterOperations")]
        [TestCase("UppercasePermissions")]
        [TestCase("ParameterAllOperations")]
        [TestCase("LocalVarSpacedTable")]
        [TestCase("GlobalVarSpacedTable")]
        [TestCase("ReportDataItemModify")]
        [TestCase("ReportDataItemAliasModify")]
        [TestCase("XmlPortTableElementModify")]
        [TestCase("XmlPortNestedTableElementModify")]
        [TestCase("ReturnParameterRead")]
        [TestCase("ReportNestedDataItemRead")]
        [TestCase("QueryNestedDataItemRead")]
        [TestCase("MethodWithoutParenthesesCount")]
        [TestCase("MethodWithoutParenthesesFindFirst")]
        [TestCase("MethodWithoutParenthesesIsEmpty")]
        [TestCase("MethodWithoutParenthesesChained")]
        [TestCase("ThisKeywordSelfAccess")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("ImplicitSelfBareCall")]
        [TestCase("RecordRefParameterModify")]
        [TestCase("RecordRefLocalVarFind")]
        [TestCase("RecordRefGlobalVarDelete")]
        [TestCase("RecordRefWithoutParensCount")]
        [TestCase("RecordRefFindWithArgument")]
        [TestCase("RecordRefNamedRecordVariable")]
        [TestCase("NextOnVarParameterFilledElsewhere")]
        [TestCase("NextWithoutParentheses")]
        [TestCase("NextStandAlone")]
        [TestCase("RecordRefNext")]
        [TestCase("DeleteAllImpliesRead")]
        [TestCase("ModifyAllImpliesRead")]
        [TestCase("DeleteAllImpliesReadBareSelf")]
        [TestCase("DeleteAllImpliesReadBareSelfWithoutParentheses")]
        [TestCase("DataTransferCopyFieldsSameTable")]
        [TestCase("DataTransferCopyFieldsTwoTables")]
        [TestCase("DataTransferCopyRowsTwoTables")]
        [TestCase("DataTransferGlobalVariable")]
        [TestCase("DataTransferParameter")]
        [TestCase("DataTransferMultipleSetTables")]
        [TestCase("DataTransferWithoutParentheses")]
        [TestCase("DataTransferUnresolvableSetTables")]
        [TestCase("DataTransferSetTablesInOtherProcedure")]
        [TestCase("DataTransferSequentialSetTables")]
        [TestCase("DataTransferCopyRowsAndCopyFieldsAfterOneSetTables")]
        [TestCase("DataTransferLoopCarriedSetTables")]
        [TestCase("DataTransferBreakBeforeSetTables")]
        [TestCase("DataTransferLoopCarriedUnresolvableSetTables")]
        [TestCase("RecSelfAccess")]
        [TestCase("ReportAccessByPermissionAndPermissions")]
        [TestCase("ModifyReportDataItemBareSelf")]
        [TestCase("ModifyReportDataItemBareSelfWithoutParentheses")]
        [TestCase("ModifyBareSelfWithoutParenthesesInTable")]
        [TestCase("ModifyReportNestedDataItemBareSelf")]
        [TestCase("ModifyOnRunRec")]
        [TestCase("ModifyOnRunBareSelf")]
        [TestCase("ModifyPageRec")]
        [TestCase("ModifyPageBareSelf")]
        [TestCase("ModifyNamespaced")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["PermissionSetExtension"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["ThisKeywordSelfAccess"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");


            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TableDataAccessUnusedPermissions);
        }

        [Test]
        [TestCase("RemoveEntireEntry")]
        [TestCase("RemoveEntireProperty")]
        public async Task HasFix(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessUnusedPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.TableDataAccessUnusedPermissionsEntireEntry);
        }

        [Test]
        [TestCase("ReduceChars")]
        [TestCase("ReplaceChars")]
        [TestCase("DeleteAllKeepsRead")]
        [TestCase("ModifyAllKeepsRead")]
        public async Task HasFixPartialChars(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessUnusedPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.TableDataAccessUnusedPermissionsPartialChars);
        }
    }
}
