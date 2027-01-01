using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class UseReturnValueForDatabaseReadMethods : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UseReturnValueForDatabaseReadMethods>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseReturnValueForDatabaseReadMethods));
        }

        [Test]
        [TestCase("GetMethod")]
        [TestCase("GetBySystemIdMethod")]
        [TestCase("GetMethodWithoutParentheses")]
        [TestCase("FindFirstMethodWithoutParentheses")]
        [TestCase("GetRecSelf")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("GetBareSelf")]
        [TestCase("GetThisSelf")]
        [TestCase("GetRecSelfInTableExtension")]
        [TestCase("GetBareSelfInTableExtension")]
        [TestCase("GetThisSelfInTableExtension")]
        [TestCase("FindFirstBareSelfWithoutParentheses")]
        [TestCase("GetOnRunRec")]
        [TestCase("GetOnRunBareSelf")]
        [TestCase("GetPageRec")]
        [TestCase("GetPageBareSelf")]
        [TestCase("GetPageThisRec")]
        [TestCase("GetPageExtensionRec")]
        [TestCase("GetPageExtensionBareSelf")]
        [TestCase("GetRequestPageRec")]
        [TestCase("GetRequestPageBareSelf")]
        [TestCase("GetRequestPageThisRec")]
        [TestCase("GetReportDataItemNamed")]
        [TestCase("GetReportDataItemBareSelf")]
        [TestCase("GetReportNestedDataItemBareSelf")]
        [TestCase("GetReportExtensionDataItemNamed")]
        [TestCase("GetReportExtensionDataItemBareSelf")]
        [TestCase("GetXmlPortTableElementNamed")]
        [TestCase("GetNamespacedQualifiedRecordVariable")]
        [TestCase("GetReportRec")]
        [TestCase("GetReportBareSelf")]
        [TestCase("GetXmlPortRec")]
        [TestCase("GetXmlPortBareSelf")]
        [TestCase("GetReportExtensionAddedDataItemNamed")]
        [TestCase("GetReportExtensionAddedDataItemBareSelf")]
        [TestCase("GetInAssertError")]
        [TestCase("FindMethod")]
        [TestCase("FindLastMethod")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["GetThisSelf", "GetThisSelfInTableExtension", "GetPageThisRec", "GetRequestPageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["GetRecSelfInTableExtension", "GetBareSelfInTableExtension", "GetPageExtensionRec", "GetPageExtensionBareSelf", "GetReportExtensionDataItemNamed", "GetReportExtensionDataItemBareSelf", "GetReportExtensionAddedDataItemNamed", "GetReportExtensionAddedDataItemBareSelf"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseReturnValueForDatabaseReadMethods);
        }

        [Test]
        [TestCase("GetMethod")]
        [TestCase("GetBySystemIdMethod")]
        [TestCase("GetMethodWithoutParentheses")]
        [TestCase("FindFirstMethodWithoutParentheses")]
        [TestCase("GetBareSelf")]
        [TestCase("GetBareSelfInTableExtension")]
        [TestCase("GetThisSelf")]
        [TestCase("GetOnRunBareSelf")]
        [TestCase("GetPageBareSelf")]
        [TestCase("GetReportDataItemBareSelf")]
        [TestCase("GetRecSelfConsumed")]
        [TestCase("GetReportDataItemNamedConsumed")]
        [TestCase("FindSetStatement")]
        [TestCase("IsolatedStorageGetInTable")]
        [TestCase("UserProcedureNamedLikeReadMethod")]
        [TestCase("RecordRefVariable")]
        [TestCase("FindAssignmentSyntaxNotReported")]
        [TestCase("FindAssignmentSyntaxThisSelfNotReported")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["GetThisSelf", "FindAssignmentSyntaxThisSelfNotReported"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["GetBareSelfInTableExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseReturnValueForDatabaseReadMethods);
        }
    }
}