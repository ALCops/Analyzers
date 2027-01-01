using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class TransferFieldsTypeMismatch : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        private static AnalyzerTestFixture CreateFixtureWithMicrosoftPublisher()
        {
            return RoslynFixtureFactory.Create<Analyzers.TransferFieldsSchemaCompatibility>(
                new AnalyzerTestFixtureConfig
                {
                    ProjectInfoCustomizer = info => info.WithProjectDefinition(new ProjectDefinition
                    {
                        Publisher = "Microsoft",
                        Name = "TestApp",
                        Version = new Version(1, 0, 0, 0),
                        AppId = Guid.NewGuid()
                    })
                });
        }

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.TransferFieldsSchemaCompatibility>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(TransferFieldsTypeMismatch));
        }

        [Test]
        [TestCase("CuratedPair_DefaultPublisher")]
        [TestCase("CuratedPair_OwnExtensionField")]
        [TestCase("InvocationRecWithCodeunit")]
        [TestCase("InvocationRecWithPage")]
        [TestCase("InvocationRecWithTable")]
        [TestCase("InvocationRecWithTablexRec")]
        [TestCase("InvocationSkipFieldsNotMatchingType")]
        [TestCase("InvocationWithInitPrimaryKeyFieldsIsTrue")]
        [TestCase("InvocationWithReturnValue")]
        [TestCase("InvocationWithVarGlobals")]
        [TestCase("InvocationWithVarLocalAndGlobal")]
        [TestCase("InvocationWithVarLocals")]
        [TestCase("InvocationWithVarParam")]
        [TestCase("InvocationWithTableExtension")]
        [TestCase("Invocation_SourceTableObsoleteStatePending")]
        [TestCase("Invocation_PragmaRestoredBeforeField")]
        [TestCase("Invocation_PragmaDisableInInactiveBranch")]
        [TestCase("Invocation_PragmaMalformed")]
        [TestCase("Invocation_PragmaRestoreWithoutId")]
        [TestCase("InvocationInObsoleteProcedure")]
        [TestCase("TableExt_Multiple_SameBase")]
        [TestCase("TableExtension")]
        [TestCase("TableExtensionTypeWithType")]
        [TestCase("TableExtensionTypeWithTypeLength")]
        [TestCase("InvocationBareSelfInTableExtension")]
        [TestCase("InvocationThisSelfInTable")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("InvocationBareSelfInTable")]
        [TestCase("InvocationRecSelfInTableExtension")]
        [TestCase("InvocationThisSelfInTableExtension")]
        [TestCase("InvocationOnRunBareSelf")]
        [TestCase("InvocationPageBareSelf")]
        [TestCase("InvocationPageThisRec")]
        [TestCase("InvocationPageExtensionRec")]
        [TestCase("InvocationPageExtensionBareSelf")]
        [TestCase("InvocationRequestPageRec")]
        [TestCase("InvocationRequestPageBareSelf")]
        [TestCase("InvocationRequestPageThisRec")]
        [TestCase("InvocationXmlPortRequestPageRec")]
        [TestCase("InvocationReportBodyRequestPageRec")]
        [TestCase("InvocationReportExtensionRequestPageNamedVariable")]
        [TestCase("InvocationReportDataItemNamed")]
        [TestCase("InvocationReportDataItemBareSelf")]
        [TestCase("InvocationReportDataItemNestedBareSelf")]
        [TestCase("InvocationReportExtensionDataItemNamed")]
        [TestCase("InvocationReportExtensionDataItemBareSelf")]
        [TestCase("InvocationXmlPortElementNamed")]
        [TestCase("InvocationArrayElement")]
        [TestCase("InvocationNamespaced")]
        [TestCase("InvocationSourceRecInTable")]
        [TestCase("InvocationSourceXRecInTable")]
        [TestCase("InvocationSourceRecInTableExtension")]
        [TestCase("InvocationSourceOnRunRec")]
        [TestCase("InvocationSourcePageRec")]
        [TestCase("InvocationSourcePageThisRec")]
        [TestCase("InvocationSourcePageExtensionRec")]
        [TestCase("InvocationSourceRequestPageRec")]
        [TestCase("InvocationSourceReportDataItem")]
        [TestCase("InvocationSourceXmlPortElement")]
        [TestCase("ReverseOnlyPair_MicrosoftNamespace")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["CuratedPair_OwnExtensionField", "InvocationWithTableExtension", "InvocationBareSelfInTableExtension", "InvocationRecSelfInTableExtension", "InvocationPageExtensionRec", "InvocationPageExtensionBareSelf", "InvocationReportExtensionRequestPageNamedVariable", "InvocationReportExtensionDataItemNamed", "InvocationReportExtensionDataItemBareSelf", "InvocationSourceRecInTableExtension", "InvocationSourcePageExtensionRec", "TableExt_Multiple_SameBase", "TableExtension", "TableExtensionTypeWithType", "TableExtensionTypeWithTypeLength"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["InvocationThisSelfInTable", "InvocationThisSelfInTableExtension", "InvocationPageThisRec", "InvocationRequestPageThisRec", "InvocationSourcePageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsTypeMismatch);
        }

        [Test]
        [TestCase("InvocationNamedVariableInMismatchingTable")]
        [TestCase("InvocationReportDataItemNestedBareSelf")]
        [TestCase("BuiltInInvocation")]
        [TestCase("CuratedPair_MicrosoftNamespace")]
        [TestCase("Invocation_ObsoleteStateRemoved")]
        [TestCase("Invocation_Pragma")]
        [TestCase("Invocation_PragmaRestoredBeforeField")]
        [TestCase("Invocation_PragmaDisableWithoutId")]
        [TestCase("Invocation_PragmaRestoreInInactiveBranch")]
        [TestCase("Invocation_SourceTableObsoleteStateRemoved")]
        [TestCase("Invocation_TargetTableObsoleteStateRemoved")]
        [TestCase("InvocationCodeToText")]
        [TestCase("InvocationSkipFieldsNotMatchingType")]
        [TestCase("InvocationWithInitPrimaryKeyFieldsIsFalse")]
        [TestCase("InvocationWithInitPrimaryKeyFieldsNonConstant")]
        [TestCase("InvocationWithTableExtension")]
        [TestCase("InvocationWithType")]
        [TestCase("InvocationWithTypeLength")]
        [TestCase("TableExt_BothObsoleteStateRemoved")]
        [TestCase("TableExt_ObsoleteStateRemoved")]
        [TestCase("TableExt_Paired_Extension_Pragma")]
        [TestCase("TableExt_Paired_SingleTableExt")]
        [TestCase("TableExt_SourceBaseTableObsoleteStateRemoved")]
        [TestCase("TableExt_TargetBaseTableObsoleteStateRemoved")]
        [TestCase("TableExt_Unpaired")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["InvocationWithTableExtension", "TableExt_BothObsoleteStateRemoved", "TableExt_ObsoleteStateRemoved", "TableExt_Paired_Extension_Pragma", "TableExt_Paired_SingleTableExt", "TableExt_SourceBaseTableObsoleteStateRemoved", "TableExt_TargetBaseTableObsoleteStateRemoved", "TableExt_Unpaired"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsTypeMismatch);
        }

        [Test]
        [TestCase("NonCuratedPair_MicrosoftTables")]
        public async Task HasDiagnosticWithMicrosoftPublisher(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithMicrosoftPublisher().HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsTypeMismatch);
        }

        // The source table lives in a project-referenced app: its field is a source symbol whose syntax
        // tree belongs to the dependency's compilation, so only the own field and the call are reported.
        // The kit names documents "{project}Document{i}" and test documents "TestDocument{i}", so the
        // dependency "Test" gets the same document name as the test document; a name-based membership
        // check would admit the foreign tree and reporting on it throws (AD0001), which NoException catches.
        [Test]
        [TestCase("CrossProjectTableExtension")]
        public async Task HasDiagnosticWithDependencyProject(string testCase)
        {
            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.TransferFieldsSchemaCompatibility>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("Test", dependencyCode)]
                });

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsTypeMismatch);
        }

        [Test]
        [TestCase("CuratedPair_MicrosoftPublisher")]
        public async Task NoDiagnosticWithMicrosoftPublisher(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithMicrosoftPublisher().NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsTypeMismatch);
        }
    }
}