using ALCops.ApplicationCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class TableDataAccessRequiresPermissions : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.TableDataAccessRequiresPermissions _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.TableDataAccessRequiresPermissions>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(TableDataAccessRequiresPermissions));
        }

        [Test]
        [TestCase("ProcedureCalls")]
        [TestCase("ProcedureCallsExtended")]
        [TestCase("GetBySystemId")]
        [TestCase("Count")]
        [TestCase("RecSelfCallInTable")]
        [TestCase("ThisKeywordSelfCallInTable")]
        [TestCase("XmlPorts")]
        [TestCase("Queries")]
        [TestCase("Reports")]
        [TestCase("DottedTableName")]
        [TestCase("NextWithoutPermissions")]
        [TestCase("DeleteAllWithoutRead")]
        [TestCase("ModifyAllWithoutRead")]
        [TestCase("DataTransferCopyFieldsMissingModify")]
        [TestCase("DataTransferCopyRowsMissingInsert")]
        [TestCase("DataTransferMissingReadOnSource")]
        [TestCase("DataTransferMultipleSetTablesMissing")]
        [TestCase("DataTransferThisKeywordMissingModify")]
        [TestCase("DataTransferSequentialSetTablesMissing")]
        [TestCase("DataTransferLoopCarriedSetTablesMissing")]
        [TestCase("BareCallInTableExtension")]
        [TestCase("ReportAccessByPermissionMissingChar")]
        [TestCase("ReportAccessByPermissionOtherTable")]
        [TestCase("ReportAccessByPermissionExecute")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("BareSelfCallInTable")]
        [TestCase("BareSelfCallInTableWithoutParentheses")]
        [TestCase("RecSelfCallInTableExtension")]
        [TestCase("ThisSelfCallInTableExtension")]
        [TestCase("NamedVariableNamespaced")]
        [TestCase("OnRunRec")]
        [TestCase("OnRunBareSelf")]
        [TestCase("OnRunBareSelfWithoutParentheses")]
        [TestCase("RequestPageNamedVariable")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageThisRec")]
        [TestCase("RequestPageSourceTableTemporary")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("RequestPageBareSelfWithoutParentheses")]
        [TestCase("XmlPortRequestPageRec")]
        [TestCase("XmlPortRequestPageBareSelf")]
        [TestCase("ReportExtensionRequestPageNamedVariable")]
        [TestCase("ReportDataItemNamed")]
        [TestCase("ReportDataItemBareSelf")]
        [TestCase("ReportDataItemBareSelfWithoutParentheses")]
        [TestCase("XmlPortTableElementNamed")]
        [TestCase("ReportRec")]
        [TestCase("ReportBareSelf")]
        [TestCase("XmlPortRec")]
        [TestCase("XmlPortBareSelf")]
        [TestCase("ReportExtensionDataItemNamed")]
        [TestCase("ReportExtensionDataItemBareSelf")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ThisKeywordSelfCallInTable", "DataTransferThisKeywordMissingModify", "ThisSelfCallInTableExtension", "RequestPageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["BareCallInTableExtension", "RecSelfCallInTableExtension", "ReportExtensionRequestPageNamedVariable", "ReportExtensionDataItemNamed", "ReportExtensionDataItemBareSelf"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TableDataAccessRequiresPermissions);
        }

        [Test]
        [TestCase("ProcedureCallsPermissionsProperty")]
        [TestCase("XmlPortPermissionsProperty")]
        [TestCase("QueryPermissionsProperty")]
        [TestCase("XmlPortInherentPermissions")]
        [TestCase("QueryInherentPermissions")]
        [TestCase("ReportPermissionsProperty")]
        [TestCase("ReportInherentPermissions")]
        [TestCase("ProcedureCallsInherentPermissionsProperty")]
        [TestCase("ProcedureCallsInherentPermissionsAttribute")]
        [TestCase("PageSourceTable")]
        [TestCase("PageExtensionSourceTable")]
        [TestCase("ProcedureCallsPermissionsPropertyFullyQualified")]
        // [TestCase("IntegerTable")]
        [TestCase("XMLPortWithTableElementProps")]
        [TestCase("PermissionsAsObjectId")]
        [TestCase("PermissionPropertyWithPragma")]
        [TestCase("PermissionPropertyWithComment")]
        [TestCase("MultiplePermissionsDifferentType")]
        [TestCase("TestPermissionsDisabled")]
        [TestCase("GetBySystemIdWithPermissions")]
        [TestCase("CountWithPermissions")]
        [TestCase("RecSelfCallWithInherentPermissions")]
        [TestCase("DottedTableNameWithPermissions")]
        [TestCase("TableTypeTemporaryVariable")]
        [TestCase("TableTypeTemporaryRecSelf")]
        [TestCase("XmlPortUseTemporary")]
        [TestCase("NextWithPermissions")]
        [TestCase("PageSourceTableNext")]
        [TestCase("TemporaryRecordNext")]
        [TestCase("DeleteAllAndModifyAllWithRead")]
        [TestCase("SingleRecordMethodsWithoutRead")]
        [TestCase("DataTransferCopyFieldsWithPermissions")]
        [TestCase("DataTransferCopyRowsWithPermissions")]
        [TestCase("DataTransferUnresolvable")]
        [TestCase("DataTransferInherentPermissions")]
        [TestCase("DataTransferSequentialSetTablesFirstCovered")]
        [TestCase("ReportAccessByPermission")]
        [TestCase("ReportAccessByPermissionDelete")]
        [TestCase("PageAccessByPermissionOtherTable")]
        [TestCase("ReportAccessByPermissionLowercase")]
        [TestCase("BareSelfCallWithInherentPermissions")]
        [TestCase("TableTypeTemporaryBareSelf")]
        [TestCase("PageBareSelf")]
        [TestCase("PageThisRec")]
        [TestCase("PageExtensionRec")]
        [TestCase("PageExtensionBareSelf")]
        [TestCase("RequestPageWithPermissions")]
        [TestCase("ReportDataItemUseTemporary")]
        [TestCase("XmlPortUseTemporaryTableElementNamed")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["PageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["PageExtensionSourceTable", "PageExtensionRec", "PageExtensionBareSelf"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TableDataAccessRequiresPermissions);
        }

        [Test]
        [TestCase("AddNewPermissionsProperty")]
        [TestCase("AddNewTableEntry")]
        [TestCase("MergePermissionChar")]
        [TestCase("MergeCanonicalOrder")]
        [TestCase("AddEntryMultiLine")]
        [TestCase("AddEntrySingleLine")]
        [TestCase("AddEntryAlphabetical")]
        [TestCase("AddEntryAlphabeticalFirst")]
        [TestCase("AddEntryOtherTypesFirst")]
        [TestCase("AddEntryAppend")]
        [TestCase("AddNewPermissionsPropertyDottedName")]
        [TestCase("MergePermissionCharDottedName")]
        [TestCase("DeleteAllAddsRead")]
        [TestCase("ModifyAllAddsRead")]
        [TestCase("DataTransferTwoTables")]
        [TestCase("DataTransferSameTable")]
        [TestCase("DeleteAllAddsReadAndDelete")]
        [TestCase("ModifyAllAddsReadAndModify")]
        [TestCase("DataTransferExistingPermissions")]
        [TestCase("BareSelfCallInTable")]
        [TestCase("ThisSelfCallInTable")]
        [TestCase("OnRunBareSelf")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("RequestPageExistingPermissions")]
        [TestCase("XmlPortRequestPageRec")]
        [TestCase("ReportRec")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ThisSelfCallInTable"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessRequiresPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.TableDataAccessRequiresPermissions);
        }

        [Test]
        [TestCase("ObjectWideAddsAllTables", "MyCodeunit")]
        [TestCase("ObjectWidePragmaSuppressed", "MyCodeunit")]
        [TestCase("ObjectWideRequestPage", "MyReport")]
        public async Task HasFixObjectWide(string testCase, string objectName)
        {
            var currentCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessRequiresPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticIds.TableDataAccessRequiresPermissions,
                $"ALCops: Add all missing permissions to '{objectName}'");
        }

        [Test]
        [TestCase("RequestPageAndTable")]
        [TestCase("TableReadsTwoTablesExistingPermissions")]
        [TestCase("PragmaSuppressed")]
        [TestCase("RequestPageReadAndModify")]
        [TestCase("RequestPageReadAndModifyExistingPermissions")]
        [TestCase("TableReadsTwoTables")]
        [TestCase("TwoEntriesAfterExisting")]
        [TestCase("TwoEntriesBeforeExisting")]
        public async Task HasFixAll(string testCase) =>
            await TestFixAll(testCase, FixAllScope.Document).ConfigureAwait(false);

        [Test]
        [TestCase("AcrossDocuments")]
        [TestCase("SeveralEntriesAcrossDocuments")]
        [TestCase("PragmaSuppressed")]
        [TestCase("RequestPageReadAndModify")]
        [TestCase("RequestPageReadAndModifyExistingPermissions")]
        [TestCase("TableReadsTwoTables")]
        [TestCase("TwoEntriesAfterExisting")]
        [TestCase("TwoEntriesBeforeExisting")]
        public async Task HasFixAllInProject(string testCase) =>
            await TestFixAll(testCase, FixAllScope.Project).ConfigureAwait(false);

        private async Task TestFixAll(string testCase, FixAllScope scope)
        {
            var currentCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(
                Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessRequiresPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.TableDataAccessRequiresPermissions,
                equivalenceKey: nameof(TableDataAccessRequiresPermissionsCodeFixProvider),
                scope: scope);
        }

        [Test]
        [TestCase("BareSelfCallInTableExtension")]
        [TestCase("RequestPageInReportExtension")]
        public async Task NoFix(string testCase)
        {
            RequireMinimumVersion("13.0", "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<TableDataAccessRequiresPermissionsCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.TableDataAccessRequiresPermissions);
        }

        // NoCodeFix synthesises a diagnostic at the marker when the analyzer reports none, so a NoFix
        // fixture would also pass when AC0031 never fires. This proves the bail-out is what is tested.
        [Test]
        [TestCase("BareSelfCallInTableExtension")]
        [TestCase("RequestPageInReportExtension")]
        public async Task NoFixStillReported(string testCase)
        {
            RequireMinimumVersion("13.0", "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TableDataAccessRequiresPermissions);
        }
    }
}