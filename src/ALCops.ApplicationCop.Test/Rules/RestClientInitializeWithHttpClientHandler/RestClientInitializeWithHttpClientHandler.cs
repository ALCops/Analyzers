using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class RestClientInitializeWithHttpClientHandler : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.RestClientInitializeWithHttpClientHandler>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(RestClientInitializeWithHttpClientHandler));
        }

        [Test]
        [TestCase("LocalNoInitialization")]
        [TestCase("LocalBareInitialize")]
        [TestCase("LocalInitializeWithAuthenticationOnly")]
        [TestCase("LocalInitializeWithDefaultHandler")]
        [TestCase("LocalInitializeWithDefaultHandlerAndAuthentication")]
        [TestCase("LocalCreateWithoutHandlerAssigned")]
        [TestCase("LocalCreateWithAuthenticationAssigned")]
        [TestCase("LocalGoodThenBareInitialize")]
        [TestCase("LocalInitializeWithoutParentheses")]
        [TestCase("GlobalUsedWithoutInitialization")]
        [TestCase("GlobalBareInitializeInOneProcedureUsedInAnother")]
        [TestCase("LocalPassedToSameObjectProcedureNeverInitialized")]
        [TestCase("LocalPassedToSameObjectProcedureBareInitialize")]
        [TestCase("DiamondCallGraphNeverInitialized")]
        [TestCase("ThisReceiverProcedureCall")]
        [TestCase("PageActionTriggerLocal")]
        [TestCase("TableTriggerLocal")]
        [TestCase("NamespacedFullyQualifiedType")]
        [TestCase("TwoLocalsTwoDiagnostics")]
        [TestCase("PassedNeverInitializedRecSelf")]
        [TestCase("PassedNeverInitializedBareSelf")]
        [TestCase("PassedNeverInitializedThisSelf")]
        [TestCase("PassedNeverInitializedRecSelfInTableExtension")]
        [TestCase("PassedNeverInitializedBareSelfInTableExtension")]
        [TestCase("PassedNeverInitializedThisSelfInTableExtension")]
        [TestCase("PassedNeverInitializedPageBareSelf")]
        [TestCase("PassedNeverInitializedPageThisSelf")]
        [TestCase("PassedNeverInitializedPageExtensionBareSelf")]
        [TestCase("PassedNeverInitializedPageExtensionThisSelf")]
        [TestCase("PassedNeverInitializedRequestPageBareSelf")]
        [TestCase("PassedNeverInitializedRequestPageThisSelf")]
        [TestCase("PassedNeverInitializedReportBareSelf")]
        [TestCase("PassedNeverInitializedReportThisSelf")]
        [TestCase("PassedNeverInitializedPropertySyntaxBareSelf")]
        [TestCase("PassedNeverInitializedPropertySyntaxThisSelf")]
        [TestCase("PassedNeverInitializedPropertySyntaxRecSelf")]
        [TestCase("PassedNeverInitializedReportDataItemBareSelf")]
        [TestCase("PassedNeverInitializedNamespacedNamedVariable")]
        [TestCase("PassedNeverInitializedNamedVariable")]
        [TestCase("PassedNeverInitializedNamedVariableInCodeunit")]
        [TestCase("PassedNeverInitializedNamespacedRecSelf")]
        [TestCase("GlobalThisBareInitialize")]
        [TestCase("GlobalThisUsedWithoutInitialization")]
        [TestCase("GlobalThisPassedNeverInitialized")]
        [TestCase("GlobalThisCreateWithoutHandlerAssigned")]
        [TestCase("PassedNeverInitializedXmlPortBareSelf")]
        [TestCase("PassedNeverInitializedXmlPortRequestPageBareSelf")]
        [TestCase("PassedNeverInitializedReportExtensionBareSelf")]
        [TestCase("PassedNeverInitializedReportExtensionRequestPageBareSelf")]
        [TestCase("PassedNeverInitializedRequestPageToReportProcedure")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ThisReceiverProcedureCall",
                    "PassedNeverInitializedThisSelf",
                    "PassedNeverInitializedThisSelfInTableExtension",
                    "PassedNeverInitializedPageThisSelf",
                    "PassedNeverInitializedPageExtensionThisSelf",
                    "PassedNeverInitializedRequestPageThisSelf",
                    "PassedNeverInitializedReportThisSelf",
                    "PassedNeverInitializedPropertySyntaxThisSelf",
                    "GlobalThisBareInitialize",
                    "GlobalThisUsedWithoutInitialization",
                    "GlobalThisPassedNeverInitialized",
                    "GlobalThisCreateWithoutHandlerAssigned",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "PassedNeverInitializedRecSelfInTableExtension",
                    "PassedNeverInitializedBareSelfInTableExtension",
                    "PassedNeverInitializedThisSelfInTableExtension",
                    "PassedNeverInitializedPageExtensionBareSelf",
                    "PassedNeverInitializedPageExtensionThisSelf",
                    "PassedNeverInitializedReportExtensionBareSelf",
                    "PassedNeverInitializedReportExtensionRequestPageBareSelf",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.RestClientInitializeWithHttpClientHandler);
        }

        [Test]
        [TestCase("OwnHandlerCodeunit")]
        [TestCase("OwnHandlerAndAuthentication")]
        [TestCase("InterfaceTypedHandlerLocal")]
        [TestCase("FactoryReturnedHandler")]
        [TestCase("HandlerReceivedAsParameter")]
        [TestCase("CreateWithHandlerAssigned")]
        [TestCase("CreateResultPassedAsArgument")]
        [TestCase("OwnCodeunitNamedHttpClientHandler")]
        [TestCase("PassedToOtherObjectProcedure")]
        [TestCase("PassedToInterfaceMethod")]
        [TestCase("PassedToEventPublisher")]
        [TestCase("TwoLevelFollowingEndsInExternalCall")]
        [TestCase("GlobalPassedToOtherCodeunit")]
        [TestCase("AssignedFromProcedureReturn")]
        [TestCase("AssignedToGlobal")]
        [TestCase("ExitWithRestClient")]
        [TestCase("ClearThenGet")]
        [TestCase("PassedToSameObjectProcedureInitializedWithHandler")]
        [TestCase("GlobalInitializedInSetupProcedure")]
        [TestCase("RecursiveSameObjectProcedures")]
        [TestCase("VarParameterOnly")]
        [TestCase("DeclaredButUnused")]
        [TestCase("TestCodeunit")]
        [TestCase("TestRunnerCodeunit")]
        [TestCase("ObsoletePendingObject")]
        [TestCase("RestClientIdMatchNameMismatch")]
        [TestCase("RestClientNameMatchIdMismatch")]
        [TestCase("PassedToSetupRecSelf")]
        [TestCase("PassedToSetupBareSelf")]
        [TestCase("PassedToSetupThisSelf")]
        [TestCase("PassedToSetupRecSelfInTableExtension")]
        [TestCase("PassedToSetupBareSelfInTableExtension")]
        [TestCase("PassedToSetupThisSelfInTableExtension")]
        [TestCase("PassedToSetupPageBareSelf")]
        [TestCase("PassedToSetupPageThisSelf")]
        [TestCase("PassedToSetupPageExtensionBareSelf")]
        [TestCase("PassedToSetupPageExtensionThisSelf")]
        [TestCase("PassedToSetupRequestPageBareSelf")]
        [TestCase("PassedToSetupRequestPageThisSelf")]
        [TestCase("PassedToSetupReportBareSelf")]
        [TestCase("PassedToSetupReportThisSelf")]
        [TestCase("PassedToSetupPropertySyntaxBareSelf")]
        [TestCase("PassedToSetupPropertySyntaxThisSelf")]
        [TestCase("PassedToSetupPropertySyntaxRecSelf")]
        [TestCase("PassedToSetupReportDataItemBareSelf")]
        [TestCase("PassedToSetupNamespacedNamedVariable")]
        [TestCase("PassedToSetupNamedVariable")]
        [TestCase("PassedToSetupNamedVariableInCodeunit")]
        [TestCase("PassedToSetupNamespacedRecSelf")]
        [TestCase("GlobalThisInitializedWithHandler")]
        [TestCase("GlobalThisAssignedFromFactory")]
        [TestCase("PassedToPageRec")]
        [TestCase("PassedToPageThisRec")]
        [TestCase("PassedToRequestPageRec")]
        [TestCase("PassedToOnRunRec")]
        [TestCase("PassedToTargetTableBareSelfInTableExtension")]
        [TestCase("PassedToTargetTableRecSelfInTableExtension")]
        [TestCase("PassedToTargetTableThisSelfInTableExtension")]
        [TestCase("PassedToTargetPageBareSelfInPageExtension")]
        [TestCase("PassedToTargetReportBareSelfInReportExtension")]
        [TestCase("PassedToOtherObjectPropertySyntax")]
        [TestCase("PassedToPageRecBareSelf")]
        [TestCase("RequestPageGlobalNotCollected")]
        [TestCase("ReportExtensionRequestPageGlobalNotCollected")]
        [TestCase("XmlPortRequestPageGlobalNotCollected")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "PassedToSetupThisSelf",
                    "PassedToSetupThisSelfInTableExtension",
                    "PassedToSetupPageThisSelf",
                    "PassedToSetupPageExtensionThisSelf",
                    "PassedToSetupRequestPageThisSelf",
                    "PassedToSetupReportThisSelf",
                    "PassedToSetupPropertySyntaxThisSelf",
                    "GlobalThisInitializedWithHandler",
                    "GlobalThisAssignedFromFactory",
                    "PassedToPageThisRec",
                    "PassedToTargetTableThisSelfInTableExtension",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "PassedToSetupRecSelfInTableExtension",
                    "PassedToSetupBareSelfInTableExtension",
                    "PassedToSetupThisSelfInTableExtension",
                    "PassedToSetupPageExtensionBareSelf",
                    "PassedToSetupPageExtensionThisSelf",
                    "PassedToTargetTableBareSelfInTableExtension",
                    "PassedToTargetTableRecSelfInTableExtension",
                    "PassedToTargetTableThisSelfInTableExtension",
                    "PassedToTargetPageBareSelfInPageExtension",
                    "PassedToTargetReportBareSelfInReportExtension",
                    "ReportExtensionRequestPageGlobalNotCollected",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.RestClientInitializeWithHttpClientHandler);
        }
    }
}
