using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class UnnecessaryRecordParameterInMethodCall : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UnnecessaryRecordParameterInMethodCall>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UnnecessaryRecordParameterInMethodCall));
        }

        [Test]
        [TestCase("ExternalRecordMethodCall")]
        [TestCase("InternalTableMethodCall")]
        [TestCase("InternalPageMethodCall")]
        [TestCase("InternalTableExtensionMethodCall")]
        [TestCase("InternalPageExtensionMethodCall")]
        [TestCase("MultipleArguments")]
        [TestCase("XRecSelfArgument")]
        [TestCase("BareSelfWithThisArgument")]
        [TestCase("BareSelfWithThisArgumentInTableExtension")]
        [TestCase("DataItemBare")]
        [TestCase("DataItemInReportExtension")]
        [TestCase("DataItemNamed")]
        [TestCase("DataItemNestedBare")]
        [TestCase("ExternalThisSelfMethodCall")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("PageBare")]
        [TestCase("PageExtensionBare")]
        [TestCase("PageExtensionRec")]
        [TestCase("PageExtensionThisSelf")]
        [TestCase("PageRec")]
        [TestCase("PageThisRec")]
        [TestCase("PageThisSelf")]
        [TestCase("PageThisSelfWithThisRecArgument")]
        [TestCase("RecSelf")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("RecSelfPropertySyntax")]
        [TestCase("RecSelfWithThisArgument")]
        [TestCase("RecSelfWithThisArgumentInTableExtension")]
        [TestCase("RequestPageBare")]
        [TestCase("RequestPageRec")]
        [TestCase("RequestPageThisRec")]
        [TestCase("TableNoOnRunBare")]
        [TestCase("TableNoOnRunRec")]
        [TestCase("ThisGlobalVariable")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("ThisSelfWithRecArgument")]
        [TestCase("ThisSelfWithRecArgumentInTableExtension")]
        [TestCase("XmlPortElementNamed")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "DataItemInReportExtension",
                    "InternalPageExtensionMethodCall",
                    "InternalTableExtensionMethodCall",
                    "PageExtensionBare",
                    "PageExtensionRec",
                    "RecSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "BareSelfWithThisArgument",
                    "BareSelfWithThisArgumentInTableExtension",
                    "ExternalThisSelfMethodCall",
                    "PageExtensionThisSelf",
                    "PageThisRec",
                    "PageThisSelf",
                    "PageThisSelfWithThisRecArgument",
                    "RecSelfWithThisArgument",
                    "RecSelfWithThisArgumentInTableExtension",
                    "RequestPageThisRec",
                    "ThisGlobalVariable",
                    "ThisSelfInTableExtension",
                    "ThisSelfWithRecArgument",
                    "ThisSelfWithRecArgumentInTableExtension",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UnnecessaryRecordParameterInMethodCall);
        }

        [Test]
        [TestCase("DifferentParameter")]
        [TestCase("EventPublisher")]
        [TestCase("BuiltInMethods")]
        [TestCase("PageRunModal")]
        [TestCase("FieldAccessExpression")]
        [TestCase("PublicPageMethodWithRec")]
        [TestCase("DatabaseObjectReference")]
        [TestCase("XRecArgumentInTable")]
        [TestCase("XRecArgumentOnPage")]
        [TestCase("RecordArrayElement")]
        [TestCase("RecordRefArgument")]
        [TestCase("DataItemNestedBareWithOuterArgument")]
        [TestCase("CodeunitThisArgument")]
        [TestCase("PageThisArgument")]
        [TestCase("PublicPageMethodThisSelf")]
        [TestCase("RequestPageLocalMethodWithRec")]
        [TestCase("RequestPageThisSelfLocalMethodWithRec")]
        [TestCase("TableNoOnRunCodeunitMethodThisSelfWithRec")]
        [TestCase("TableNoOnRunCodeunitMethodWithRec")]
        [TestCase("ThisSelfWithShadowedRecArgument")]
        [TestCase("ThisSelfWithXRecArgument")]
        [TestCase("XRecWithRecArgument")]
        [TestCase("XRecWithThisArgument")]
        [TestCase("XmlPortElementWithOtherElementArgument")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "CodeunitThisArgument",
                    "PageThisArgument",
                    "PublicPageMethodThisSelf",
                    "RequestPageThisSelfLocalMethodWithRec",
                    "TableNoOnRunCodeunitMethodThisSelfWithRec",
                    "ThisSelfWithShadowedRecArgument",
                    "ThisSelfWithXRecArgument",
                    "XRecWithThisArgument",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UnnecessaryRecordParameterInMethodCall);
        }

        // The callee lives in a second workspace project that the test project references, so the
        // target method belongs to another module even though the call shape is MyTable.Proc(MyTable).
        // NoException catches the analyzer crashing on the foreign module, which
        // NoDiagnosticAtAllMarkers would hide behind the filtered AD0001.
        [Test]
        [TestCase("CrossModuleCall")]
        public async Task NoDiagnosticWithDependencyProject(string testCase)
        {
            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.UnnecessaryRecordParameterInMethodCall>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UnnecessaryRecordParameterInMethodCall);
        }

        [Test]
        [TestCase("BareSelfWithThisArgument", "this")]
        [TestCase("ExternalThisSelfMethodCall", "this")]
        [TestCase("RecSelfWithThisArgument", "this")]
        [TestCase("ThisSelfWithRecArgument", "Rec")]
        [TestCase("RecSelf", "Rec")]
        [TestCase("InternalTableMethodCall", "Rec")]
        [TestCase("ExternalRecordMethodCall", "MyTable")]
        [TestCase("XmlPortElementNamed", "MyElement")]
        public async Task MessageNamesArgumentAsWritten(string testCase, string argumentName)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "BareSelfWithThisArgument",
                    "ExternalThisSelfMethodCall",
                    "RecSelfWithThisArgument",
                    "ThisSelfWithRecArgument",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var markup = new CodeMarkup(await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false));

            var diagnostics = new DiagnosticFixture().GetDiagnostics(markup.Code);

            Assert.That(diagnostics, Has.Length.EqualTo(1));
            Assert.That(diagnostics[0].GetMessage(), Does.StartWith($"The record variable '{argumentName}' "));
        }

        private sealed class DiagnosticFixture : AnalyzerTestFixture
        {
            protected override string LanguageName => LanguageNames.AL;

            protected override DiagnosticAnalyzer CreateAnalyzer() => new Analyzers.UnnecessaryRecordParameterInMethodCall();

            public ImmutableArray<Diagnostic> GetDiagnostics(string code) =>
                CreateDocumentFromCode(code).Project
                    .GetCompilationAsync(CancellationToken.None).AsTask().GetAwaiter().GetResult()!
                    .WithAnalyzers(ImmutableArray.Create(CreateAnalyzer()), cancellationToken: CancellationToken.None)
                    .GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        }
    }
}