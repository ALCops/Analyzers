using Microsoft.Dynamics.Nav.CodeAnalysis;
using RoslynTestKit;

namespace ALCops.ApplicationCop.Test
{
    public class CaptionRequired : NavCodeAnalysisBase
    {
        private const string RunObjectRuntimeGateReason =
            "A caption inherited through RunObject is accepted from runtime 15.0; the test harness compiles at the SDK's current release.";

        private AnalyzerTestFixture _fixture;
        private AnalyzerTestFixture _analysisViewFixture;
        private string _testCasePath;

        private static readonly string[] AnalysisViewTestCases = ["PageAnalysisView"];
        private static readonly string[] SameModuleExtensionTestCases =
        [
            "FieldCaptionAddedDataItemInReportExtension",
            "FieldCaptionBareSelfInPageExtension",
            "FieldCaptionDataItemInReportExtension",
            "FieldCaptionNamedVariableInPageExtension",
            "FieldCaptionNamedVariableInReportExtension",
            "FieldCaptionRecSelfInPageExtension",
            "HeadlinePartPageExtension",
            "RunObjectPageCaptionInPageExtension"
        ];
        private static readonly string[] ThisSelfReferenceTestCases = ["FieldCaptionThisRecSelf", "FieldCaptionThisRecSelfInRequestPage"];
        private static readonly string[] RunObjectCaptionTestCases =
        [
            "RunObjectPageCaption",
            "RunObjectPageCaptionInPageExtension",
            "RunObjectPageCaptionML",
            "RunObjectReportCaption",
            "RunObjectNamespacedPageCaption",
            "RunObjectObsoletePageCaption"
        ];

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>();
            _analysisViewFixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>(
                TestHelper.CreateAnalysisViewConfig());

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(CaptionRequired));
        }

        [Test]
        [TestCase("ActionWithoutRunObject")]
        [TestCase("EnumObject")]
        [TestCase("FieldCaptionAddedDataItemInReportExtension")]
        [TestCase("FieldCaptionBareSelf")]
        [TestCase("FieldCaptionBareSelfInPageExtension")]
        [TestCase("FieldCaptionBareSelfInRequestPage")]
        [TestCase("FieldCaptionDataItemInReportExtension")]
        [TestCase("FieldCaptionDataItemInRequestPage")]
        [TestCase("FieldCaptionNamedVariable")]
        [TestCase("FieldCaptionNamedVariableInPageExtension")]
        [TestCase("FieldCaptionNamedVariableInReportExtension")]
        [TestCase("FieldCaptionNamedVariableInRequestPage")]
        [TestCase("FieldCaptionNamedVariableWithoutSourceTable")]
        [TestCase("FieldCaptionNamespacedNamedVariable")]
        [TestCase("FieldCaptionNamespacedRecSelf")]
        [TestCase("FieldCaptionRecSelf")]
        [TestCase("FieldCaptionRecSelfInPageExtension")]
        [TestCase("FieldCaptionRecSelfInRequestPage")]
        [TestCase("FieldCaptionThisRecSelf")]
        [TestCase("FieldCaptionThisRecSelfInRequestPage")]
        [TestCase("HeadlinePartPage")]
        [TestCase("PageObject")]
        [TestCase("PageAnalysisView")]
        [TestCase("RunObjectCodeunit")]
        [TestCase("RunObjectPageWithoutCaption")]
        [TestCase("RunObjectQuery")]
        [TestCase("RunObjectXmlPort")]
        [TestCase("TableObject")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                AnalysisViewTestCases,
                testCase,
                "18.0.36",
                "PageAnalysisView requires net10.0 SDK."
            );

            SkipTestIfVersionIsTooLow(
                SameModuleExtensionTestCases,
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module."
            );

            SkipTestIfVersionIsTooLow(
                ThisSelfReferenceTestCases,
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2)."
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = AnalysisViewTestCases.Contains(testCase) ? _analysisViewFixture : _fixture;
            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }

        [Test]
        [TestCase("ApiPage")]
        [TestCase("EnumObject")]
        [TestCase("FieldCaptionAddedDataItemInReportExtension")]
        [TestCase("FieldCaptionBareSelf")]
        [TestCase("FieldCaptionBareSelfInPageExtension")]
        [TestCase("FieldCaptionBareSelfInRequestPage")]
        [TestCase("FieldCaptionDataItemInReportExtension")]
        [TestCase("FieldCaptionDataItemInRequestPage")]
        [TestCase("FieldCaptionNamedVariable")]
        [TestCase("FieldCaptionNamedVariableInPageExtension")]
        [TestCase("FieldCaptionNamedVariableInReportExtension")]
        [TestCase("FieldCaptionNamedVariableInRequestPage")]
        [TestCase("FieldCaptionNamedVariableWithoutSourceTable")]
        [TestCase("FieldCaptionNamespacedNamedVariable")]
        [TestCase("FieldCaptionNamespacedRecSelf")]
        [TestCase("FieldCaptionRecSelf")]
        [TestCase("FieldCaptionRecSelfInPageExtension")]
        [TestCase("FieldCaptionRecSelfInRequestPage")]
        [TestCase("FieldCaptionThisRecSelf")]
        [TestCase("FieldCaptionThisRecSelfInRequestPage")]
        [TestCase("HeadlinePartPage")]
        [TestCase("HeadlinePartPageExtension")]
        [TestCase("PageObject")]
        [TestCase("PageAnalysisView")]
        [TestCase("RunObjectPageCaption")]
        [TestCase("RunObjectPageCaptionInPageExtension")]
        [TestCase("RunObjectPageCaptionML")]
        [TestCase("RunObjectReportCaption")]
        [TestCase("RunObjectNamespacedPageCaption")]
        [TestCase("RunObjectObsoletePageCaption")]
        [TestCase("TableObject")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                AnalysisViewTestCases,
                testCase,
                "18.0.36",
                "PageAnalysisView requires net10.0 SDK."
            );

            SkipTestIfVersionIsTooLow(
                SameModuleExtensionTestCases,
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module."
            );

            SkipTestIfVersionIsTooLow(
                ThisSelfReferenceTestCases,
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2)."
            );

            SkipTestIfVersionIsTooLow(
                RunObjectCaptionTestCases,
                testCase,
                "15.0",
                RunObjectRuntimeGateReason
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = AnalysisViewTestCases.Contains(testCase) ? _analysisViewFixture : _fixture;
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }

        // NoException catches a crash on the foreign symbol, which the marker assertion would hide
        // behind the filtered AD0001.
        [Test]
        [TestCase("RunObjectDependencyPageCaption")]
        public async Task NoDiagnosticWithDependencyProject(string testCase)
        {
            RequireMinimumVersion("15.0", RunObjectRuntimeGateReason);

            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }

        // The GenerateCaptions and AllTranslationItems features: the compiler then also generates a Caption
        // from the action's name, so the action does not simply show the caption of its RunObject target.
        // AllTranslationItems only takes effect together with a translation file feature.
        [Test]
        [TestCase("GenerateCaptions", CompilerFeatures.GenerateTranslationCaptionRelated)]
        [TestCase("GenerateCaptions", CompilerFeatures.GenerateXliffTranslationFile | CompilerFeatures.GenerateTranslationForEverything)]
        public async Task HasDiagnosticWithGeneratedCaptions(string testCase, CompilerFeatures compilerFeatures)
        {
            RequireMinimumVersion("15.0", RunObjectRuntimeGateReason);

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>(
                new AnalyzerTestFixtureConfig
                {
                    CompilationOptions = new CompilationOptions().WithCompilerFeatures(compilerFeatures)
                });

            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }

        // Neither feature makes the compiler generate a Caption for the action on its own.
        [Test]
        [TestCase("RunObjectPageCaption", CompilerFeatures.GenerateXliffTranslationFile)]
        [TestCase("RunObjectPageCaption", CompilerFeatures.GenerateTranslationForEverything)]
        public async Task NoDiagnosticWithoutGeneratedCaptions(string testCase, CompilerFeatures compilerFeatures)
        {
            RequireMinimumVersion("15.0", RunObjectRuntimeGateReason);

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>(
                new AnalyzerTestFixtureConfig
                {
                    CompilationOptions = new CompilationOptions().WithCompilerFeatures(compilerFeatures)
                });

            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }

        // An explicit runtime below the gate: the SDK's VersionChecker then reads the runtime from the
        // parse options instead of falling back to its current release.
        [Test]
        [TestCase("RunObjectPageCaptionBelowRuntimeGate")]
        public async Task HasDiagnosticBelowRuntimeGate(string testCase)
        {
            RequireMinimumVersion("14.0", "The fixture is parsed at runtime 14.0, which older SDKs do not support.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CaptionRequired>(
                new AnalyzerTestFixtureConfig
                {
                    ParseOptions = new ParseOptions(new Version(14, 0))
                });

            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CaptionRequired);
        }
    }
}