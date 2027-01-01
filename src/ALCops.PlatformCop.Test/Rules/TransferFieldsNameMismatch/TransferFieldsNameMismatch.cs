using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Workspaces;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class TransferFieldsNameMismatch : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        private static readonly byte[] AppSourceCopWithAffixes = System.Text.Encoding.UTF8.GetBytes(
            """
            {
                "mandatoryPrefix": "ABC ",
                "mandatorySuffix": " XYZ",
                "mandatoryAffixes": ["FOO"]
            }
            """);

        private static AnalyzerTestFixture CreateFixtureWithAffixes()
        {
            var files = new Dictionary<string, byte[]>
            {
                { "AppSourceCop.json", AppSourceCopWithAffixes }
            };

            return RoslynFixtureFactory.Create<Analyzers.TransferFieldsSchemaCompatibility>(
                new AnalyzerTestFixtureConfig
                {
                    FileSystem = new MemoryFileSystem(files)
                });
        }

        private static readonly byte[] AppSourceCopWithCoincidentalAffix = System.Text.Encoding.UTF8.GetBytes(
            """
            {
                "mandatoryAffixes": ["MER"]
            }
            """);

        private static AnalyzerTestFixture CreateFixtureWithCoincidentalAffix()
        {
            var files = new Dictionary<string, byte[]>
            {
                { "AppSourceCop.json", AppSourceCopWithCoincidentalAffix }
            };

            return RoslynFixtureFactory.Create<Analyzers.TransferFieldsSchemaCompatibility>(
                new AnalyzerTestFixtureConfig
                {
                    FileSystem = new MemoryFileSystem(files)
                });
        }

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
                    "Rules", nameof(TransferFieldsNameMismatch));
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
        [TestCase("TableExt_NamespaceCasingMismatch")]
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
                ["CuratedPair_OwnExtensionField", "InvocationWithTableExtension", "InvocationBareSelfInTableExtension", "InvocationRecSelfInTableExtension", "InvocationPageExtensionRec", "InvocationPageExtensionBareSelf", "InvocationReportExtensionRequestPageNamedVariable", "InvocationReportExtensionDataItemNamed", "InvocationReportExtensionDataItemBareSelf", "InvocationSourceRecInTableExtension", "InvocationSourcePageExtensionRec", "TableExt_Multiple_SameBase", "TableExtension", "TableExt_NamespaceCasingMismatch"],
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

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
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
        [TestCase("InvocationSkipFieldsNotMatchingType")]
        [TestCase("InvocationWithInitPrimaryKeyFieldsIsFalse")]
        [TestCase("InvocationWithInitPrimaryKeyFieldsNonConstant")]
        [TestCase("InvocationWithTableExtension")]
        [TestCase("TableExt_ObsoleteStateRemoved")]
        [TestCase("TableExt_Paired_Extension_Pragma")]
        [TestCase("TableExt_Paired_SingleTableExt")]
        [TestCase("TableExt_SourceBaseTableObsoleteStateRemoved")]
        [TestCase("TableExt_TargetBaseTableObsoleteStateRemoved")]
        [TestCase("TableExt_Unpaired")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["InvocationWithTableExtension", "TableExt_ObsoleteStateRemoved", "TableExt_Paired_Extension_Pragma", "TableExt_Paired_SingleTableExt", "TableExt_SourceBaseTableObsoleteStateRemoved", "TableExt_TargetBaseTableObsoleteStateRemoved", "TableExt_Unpaired"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("NonCuratedPair_MicrosoftTables")]
        public async Task HasDiagnosticWithMicrosoftPublisher(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithMicrosoftPublisher().HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("CuratedPair_MicrosoftPublisher")]
        public async Task NoDiagnosticWithMicrosoftPublisher(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithMicrosoftPublisher().NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("Affix_Invocation_CoreNameDiffers")]
        [TestCase("Affix_Invocation_OwnTableFieldsNotStripped")]
        public async Task HasDiagnosticWithAffixes(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["Affix_Invocation_CoreNameDiffers"],
                testCase,
                "13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithAffixes().HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("Affix_Invocation_PrefixStripped")]
        [TestCase("Affix_Invocation_SuffixStripped")]
        [TestCase("Affix_Invocation_AffixTrimmed")]
        [TestCase("Affix_TableExt_BothSidesStripped")]
        public async Task NoDiagnosticWithAffixes(string testCase)
        {
            RequireMinimumVersion("13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithAffixes().NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("Affix_GluedCoincidence_StillFires")]
        public async Task HasDiagnosticWithCoincidentalAffix(string testCase)
        {
            RequireMinimumVersion("13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithCoincidentalAffix().HasDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }

        [Test]
        [TestCase("Affix_GluedCoreCollision_DocumentedLimitation")]
        public async Task NoDiagnosticWithCoincidentalAffix(string testCase)
        {
            RequireMinimumVersion("13.0",
                "No support for tableextensions when target itself is already declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            CreateFixtureWithCoincidentalAffix().NoDiagnosticAtAllMarkers(code, DiagnosticIds.TransferFieldsNameMismatch);
        }
    }
}