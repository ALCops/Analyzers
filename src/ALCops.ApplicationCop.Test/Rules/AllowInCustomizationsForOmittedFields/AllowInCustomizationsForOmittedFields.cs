using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class AllowInCustomizationsForOmittedFields : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.AllowInCustomizationsForOmittedFields>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(AllowInCustomizationsForOmittedFields));
        }

        [Test]
        [TestCase("FieldOmittedPage")]
        [TestCase("FieldOmittedPageNamespaced")]
        [TestCase("FieldOnOtherTablePageNamedVariable")]
        [TestCase("FieldOnRequestPageNamedVariableInReportExtension")]
        [TestCase("FieldOnRequestPageRecSelf")]
        [TestCase("ObsoleteStateNo")]
        [TestCase("OtherTableFieldOnPageNamedVariable")]
        [TestCase("TableExtension")]
        [TestCase("TableExtensionBaseDrillDownPageId")]
        [TestCase("TableExtensionBaseLookupPageId")]
        [TestCase("TableExtensionBaseTableHasAllowInCustomizations")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["TableExtension", "TableExtensionBaseDrillDownPageId", "TableExtensionBaseLookupPageId", "TableExtensionBaseTableHasAllowInCustomizations"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["FieldOnRequestPageNamedVariableInReportExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["TableExtensionBaseTableHasAllowInCustomizations"],
                testCase,
                "16.0",
                "AllowInCustomizations on table/tableextension level is not supported before AL 16.0");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.AllowInCustomizationsForOmittedFields);
        }

        [Test]
        [TestCase("AllowInCustomizationsIsSet")]
        [TestCase("AllowInCustomizationsOnField")]
        [TestCase("AllowInCustomizationsOnTable")]
        [TestCase("AllowInCustomizationsOnTableExtension")]
        [TestCase("DisabledField")]
        [TestCase("FieldOnOtherTablePageWithoutOwnPageNamedVariable")]
        [TestCase("FieldOnPage")]
        [TestCase("FieldOnPageBareSelf")]
        [TestCase("FieldOnPageBareSelfInPageExtension")]
        [TestCase("FieldOnPageNamedVariable")]
        [TestCase("FieldOnPageNamedVariableInPageExtension")]
        [TestCase("FieldOnPageNamespacedNamedVariable")]
        [TestCase("FieldOnPageNamespacedRecSelf")]
        [TestCase("FieldOnPageThisRecSelf")]
        [TestCase("FieldTypeNotSupported")]
        [TestCase("FlowFilterField")]
        [TestCase("ObsoleteStatePending")]
        [TestCase("ObsoleteStateRemoved")]
        [TestCase("TableExtension")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["TableExtension", "AllowInCustomizationsOnTableExtension", "FieldOnPageBareSelfInPageExtension", "FieldOnPageNamedVariableInPageExtension"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["AllowInCustomizationsOnTable", "AllowInCustomizationsOnTableExtension"],
                testCase,
                "16.0",
                "AllowInCustomizations on table/tableextension level is not supported before AL 16.0");

            SkipTestIfVersionIsTooLow(
                ["FieldOnPageThisRecSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.AllowInCustomizationsForOmittedFields);
        }
    }
}