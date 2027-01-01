using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class OptionTypeShouldBeEnum : NavCodeAnalysisBase
    {
        private const string ThisKeywordReason =
            "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).";

        private const string SameModuleExtensionReason =
            "No support for extensions when the target itself is declared in the same module";

        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.OptionTypeShouldBeEnum>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(OptionTypeShouldBeEnum));
        }

        [Test]
        [TestCase("BuiltInSetterQuery")]
        [TestCase("BuiltInSetterReport")]
        [TestCase("ParenthesizedArgument")]
        [TestCase("NamespacedRecordArgumentNamedVariable")]
        [TestCase("OptionField")]
        [TestCase("OptionParameterGlobalVar")]
        [TestCase("OptionParameterLocalVar")]
        [TestCase("OptionReturnValue")]
        [TestCase("OptionVariable")]
        [TestCase("PlatformTypeDialog")]
        [TestCase("PlatformTypeFieldRefArgument")]
        [TestCase("PlatformTypeFieldRefSetter")]
        [TestCase("PlatformTypeJsonObject")]
        [TestCase("PropertySyntax")]
        [TestCase("PropertySyntaxThisSelf")]
        [TestCase("RecordArgumentBareSelf")]
        [TestCase("RecordArgumentBareSelfInTableExtension")]
        [TestCase("RecordArgumentGlobalReceiver")]
        [TestCase("RecordArgumentNamedVariable")]
        [TestCase("RecordArgumentOnRunBareSelf")]
        [TestCase("RecordArgumentOnRunRec")]
        [TestCase("RecordArgumentPageBareSelf")]
        [TestCase("RecordArgumentPageExtensionBareSelf")]
        [TestCase("RecordArgumentPageExtensionRec")]
        [TestCase("RecordArgumentPageRec")]
        [TestCase("RecordArgumentPageThisRec")]
        [TestCase("RecordArgumentParameter")]
        [TestCase("RecordArgumentRecSelf")]
        [TestCase("RecordArgumentRecSelfInTableExtension")]
        [TestCase("RecordArgumentReportDataItem")]
        [TestCase("RecordArgumentReportExtension")]
        [TestCase("RecordArgumentRequestPageBareSelf")]
        [TestCase("RecordArgumentRequestPageRec")]
        [TestCase("RecordArgumentRequestPageThisRec")]
        [TestCase("RecordArgumentThisSelf")]
        [TestCase("RecordArgumentThisSelfInTableExtension")]
        [TestCase("RecordArgumentXmlportElement")]
        [TestCase("RecordArgumentXmlportRequestPageRec")]
        [TestCase("StaticBuiltInArgument")]
        [TestCase("TestPageFieldOnOwnPage")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RecordArgumentBareSelfInTableExtension",
                    "RecordArgumentPageExtensionBareSelf",
                    "RecordArgumentPageExtensionRec",
                    "RecordArgumentRecSelfInTableExtension",
                    "RecordArgumentReportExtension",
                    "RecordArgumentThisSelfInTableExtension",
                ],
                testCase,
                "13.0",
                SameModuleExtensionReason);

            SkipTestIfVersionIsTooLow(
                [
                    "PropertySyntaxThisSelf",
                    "RecordArgumentPageThisRec",
                    "RecordArgumentRequestPageThisRec",
                    "RecordArgumentThisSelf",
                    "RecordArgumentThisSelfInTableExtension",
                ],
                testCase,
                "14.0",
                ThisKeywordReason);

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.OptionTypeShouldBeEnum);
        }

        [Test]
        [TestCase("ArgumentOfNestedOwnCall")]
        [TestCase("GlobalOptionShadowedByLocal")]
        [TestCase("GlobalReceiverShadowedByLocal")]
        [TestCase("OwnProcedureBareSelfInDependencyTableExtension")]
        [TestCase("OwnProcedureNamedVariableInDependencyTableExtension")]
        [TestCase("OwnProcedureRecSelfInDependencyTableExtension")]
        [TestCase("OwnProcedureThisSelfInDependencyTableExtension")]
        public async Task HasDiagnosticWithDependencyProject(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "OwnProcedureThisSelfInDependencyTableExtension",
                ],
                testCase,
                "14.0",
                ThisKeywordReason);

            var fixture = await CreateFixtureWithDependencyProject("DependencyApp").ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.OptionTypeShouldBeEnum);
        }

        [Test]
        [TestCase("CDSDocument")]
        [TestCase("EventSubscriberOption")]
        [TestCase("FlowField")]
        [TestCase("ObsoleteFieldOption")]
        public async Task NoDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.OptionTypeShouldBeEnum);
        }

        // The objects that receive the option live in a second workspace project, so their API, and with it the
        // option type, is not the developer's to change.
        [Test]
        [TestCase("BuiltInSetterRecord")]
        [TestCase("ParenthesizedArgument")]
        [TestCase("ArgumentCallPosition")]
        [TestCase("ArgumentGlobalOptionThisSelf")]
        [TestCase("GlobalReceiverShadowedInOtherProcedure")]
        [TestCase("OptionParameter")]
        [TestCase("PropertySyntaxBareSelfInTableExtension")]
        [TestCase("PropertySyntaxNamedVariable")]
        [TestCase("PropertySyntaxRecSelfInTableExtension")]
        [TestCase("PropertySyntaxThisSelfInTableExtension")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("RecordArgumentBareSelfInTableExtension")]
        [TestCase("RecordArgumentGlobalReceiver")]
        [TestCase("RecordArgumentNamedVariable")]
        [TestCase("RecordArgumentOnRunBareSelf")]
        [TestCase("RecordArgumentOnRunRec")]
        [TestCase("RecordArgumentPageBareSelf")]
        [TestCase("RecordArgumentPageExtensionBareSelf")]
        [TestCase("RecordArgumentPageExtensionRec")]
        [TestCase("RecordArgumentPageRec")]
        [TestCase("RecordArgumentPageThisRec")]
        [TestCase("RecordArgumentParameter")]
        [TestCase("RecordArgumentRecSelfInTableExtension")]
        [TestCase("RecordArgumentReportDataItem")]
        [TestCase("RecordArgumentReportExtension")]
        [TestCase("RecordArgumentRequestPageBareSelf")]
        [TestCase("RecordArgumentRequestPageRec")]
        [TestCase("RecordArgumentRequestPageThisRec")]
        [TestCase("RecordArgumentThisSelfInTableExtension")]
        [TestCase("RecordArgumentXmlportElement")]
        [TestCase("RecordArgumentXmlportRequestPageRec")]
        [TestCase("LocalOptionShadowingGlobal")]
        [TestCase("TestPageFieldOnDependencyPage")]
        public async Task NoDiagnosticWithDependencyProject(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ArgumentGlobalOptionThisSelf",
                    "PropertySyntaxThisSelfInTableExtension",
                    "RecordArgumentPageThisRec",
                    "RecordArgumentRequestPageThisRec",
                    "RecordArgumentThisSelfInTableExtension",
                ],
                testCase,
                "14.0",
                ThisKeywordReason);

            await AssertNoDiagnosticWithDependencyProject(testCase, "DependencyApp").ConfigureAwait(false);
        }

        [Test]
        [TestCase("NamespacedRecordArgumentNamedVariable")]
        public async Task NoDiagnosticWithNamespacedDependencyProject(string testCase)
        {
            await AssertNoDiagnosticWithDependencyProject(testCase, "NamespacedDependencyApp").ConfigureAwait(false);
        }

        private async Task AssertNoDiagnosticWithDependencyProject(string testCase, string dependency)
        {
            var fixture = await CreateFixtureWithDependencyProject(dependency).ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.OptionTypeShouldBeEnum);
        }

        private async Task<AnalyzerTestFixture> CreateFixtureWithDependencyProject(string dependency)
        {
            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{dependency}.al"))
                .ConfigureAwait(false);

            return RoslynFixtureFactory.Create<Analyzers.OptionTypeShouldBeEnum>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });
        }
    }
}
