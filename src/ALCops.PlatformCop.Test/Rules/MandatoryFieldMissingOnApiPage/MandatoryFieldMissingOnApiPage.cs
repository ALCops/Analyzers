using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class MandatoryFieldMissingOnApiPage : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.MandatoryFieldMissingOnApiPage _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.MandatoryFieldMissingOnApiPage>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(MandatoryFieldMissingOnApiPage));
        }

        [Test]
        [TestCase("ExposedIdNamedVariable")]
        [TestCase("ExposedIdNamedVariableOfSourceTable")]
        [TestCase("ExposedIdNamespacedNamedVariable")]
        [TestCase("ExposedIdThisNamedVariable")]
        [TestCase("ExposedIdXRec")]
        [TestCase("ExposedLastModifiedDateTimeNamedVariable")]
        [TestCase("MissingExposedAsId")]
        [TestCase("MissingExposedAsIdBareSelf")]
        [TestCase("MissingExposedAsIdNamespacedBareSelf")]
        [TestCase("MissingExposedAsIdNamespacedRecSelf")]
        [TestCase("MissingExposedAsIdThisRecSelf")]
        [TestCase("MissingExposedAsLastModifiedDateTime")]
        [TestCase("MissingFields")]
        [TestCase("MissingFieldsNamedVariable")]
        [TestCase("MissingSystemId")]
        [TestCase("MissingSystemModifiedAt")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ExposedIdThisNamedVariable", "MissingExposedAsIdThisRecSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.MandatoryFieldMissingOnApiPage);
        }

        [Test]
        [TestCase("ExposedFieldsBareSelf")]
        [TestCase("ExposedFieldsNamedVariableWithoutSourceTable")]
        [TestCase("ExposedFieldsNamespacedBareSelf")]
        [TestCase("ExposedFieldsNamespacedRecSelf")]
        [TestCase("ExposedFieldsNextToNamedVariable")]
        [TestCase("ExposedFieldsThisRecSelf")]
        [TestCase("FieldsIdAndLastModifiedDateTimeDeclared")]
        [TestCase("MissingFieldsNamedVariableWithoutSourceTable")]
        [TestCase("NoFieldsExposed")]
        [TestCase("NoSourceTable")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ExposedFieldsThisRecSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.MandatoryFieldMissingOnApiPage);
        }

        [Test]
        [TestCase("ActiveIfAroundLastField")]
        [TestCase("ActiveIfBeforeFirstField")]
        [TestCase("CommentBeforeFirstField")]
        [TestCase("CommentOnLineOfFirstField")]
        [TestCase("ControlNameInInactiveBranch")]
        [TestCase("ControlNameUsedByNamedVariable")]
        [TestCase("EmptyRepeater")]
        [TestCase("EmptyRepeaterInAreaOnLineOfLayout")]
        [TestCase("EmptyRepeaterIndentedWithTabs")]
        [TestCase("EmptyRepeaterIndentedWithTwoSpaces")]
        [TestCase("EmptyRepeaterOnLineOfArea")]
        [TestCase("EmptyRepeaterOnLineOfAreaIndentedWithTabs")]
        [TestCase("EmptyRepeaterOnOneLine")]
        [TestCase("EmptyRepeaterOnOneLineIndentedWithTabs")]
        [TestCase("EmptyRepeaterWithProperty")]
        [TestCase("ExistingIdImplicitRec")]
        [TestCase("ExistingIdNamespacedBareSelf")]
        [TestCase("ExistingIdNamespacedRecSelf")]
        [TestCase("ExistingIdQuotedField")]
        [TestCase("ExistingIdThisQualified")]
        [TestCase("InactiveIfAroundLastField")]
        [TestCase("InactiveIfBeforeFirstField")]
        [TestCase("IndentedWithTabs")]
        [TestCase("MissingFields")]
        [TestCase("MissingSystemId")]
        [TestCase("MissingSystemModifiedAt")]
        [TestCase("PragmaAroundLastField")]
        [TestCase("PragmaBeforeFirstField")]
        [TestCase("RegionAroundLastField")]
        [TestCase("RegionBeforeFirstField")]
        [TestCase("RepeaterOnOneLine")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ExistingIdThisQualified"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            // TestCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the page.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.MandatoryFieldMissingOnApiPage);

            var fixture = RoslynFixtureFactory.Create<MandatoryFieldMissingOnApiPageCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.MandatoryFieldMissingOnApiPage);
        }

        [Test]
        [TestCase("ControlNameInInactiveBranch")]
        [TestCase("ControlNameInInactiveBranchQuoted")]
        [TestCase("ControlNameInOtherCasing")]
        [TestCase("ControlNameUsedByAction")]
        [TestCase("ControlNameUsedByGroupInInactiveBranch")]
        [TestCase("ControlNameUsedByNamedVariable")]
        [TestCase("ControlNameUsedByProcedure")]
        [TestCase("ControlNameUsedByProcedureInInactiveBranch")]
        [TestCase("TwoRepeaters")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            // NoCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the page.
            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.MandatoryFieldMissingOnApiPage);

            var fixture = RoslynFixtureFactory.Create<MandatoryFieldMissingOnApiPageCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.MandatoryFieldMissingOnApiPage);
        }

        // The page misses both fields, but the name 'id' is taken: the fix may only be attached to the other diagnostic.
        [TestCase("ControlNameUsedByNamedVariable", "SystemId", false)]
        [TestCase("ControlNameUsedByNamedVariable", "SystemModifiedAt", true)]
        [TestCase("ControlNameInInactiveBranch", "SystemId", false)]
        [TestCase("ControlNameInInactiveBranch", "SystemModifiedAt", true)]
        public async Task FixIsOfferedPerDiagnostic(string testCase, string fieldName, bool offered)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var recorder = new OfferRecorder();
            await recorder.RecordAsync(currentCode).ConfigureAwait(false);

            Assert.That(recorder.Offers, Has.Count.EqualTo(2));
            Assert.That(recorder.Offers.Single(o => o.Message.Contains($"'Rec.{fieldName}'", StringComparison.Ordinal)).Offered,
                Is.EqualTo(offered));
        }

        [Test]
        [TestCase("TwoPages")]
        public async Task HasFixAll(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<MandatoryFieldMissingOnApiPageCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.MandatoryFieldMissingOnApiPage,
                equivalenceKey: nameof(MandatoryFieldMissingOnApiPageCodeFix),
                scope: FixAllScope.Document);
        }

        [Test]
        [TestCase("TwoDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<MandatoryFieldMissingOnApiPageCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.MandatoryFieldMissingOnApiPage,
                equivalenceKey: nameof(MandatoryFieldMissingOnApiPageCodeFix),
                scope: FixAllScope.Project);
        }

        /// <summary>
        /// The code fix fixtures hand all diagnostics of the page to the provider at once and do not show which one a fix
        /// was registered for. This fixture hands them over one by one.
        /// </summary>
        private sealed class OfferRecorder : CodeFixTestFixture
        {
            public List<(string Message, bool Offered)> Offers { get; } = [];

            protected override string LanguageName => LanguageNames.AL;

            protected override CodeFixProvider CreateProvider() => new MandatoryFieldMissingOnApiPageCodeFix();

            public async Task RecordAsync(string markupCode)
            {
                var document = CreateDocumentFromCode(new CodeMarkup(markupCode).Code);
                var compilation = await document.Project.GetCompilationAsync().ConfigureAwait(false);
                var diagnostics = await compilation!
                    .WithAnalyzers([_analyzer], new AnalyzerOptions([]))
                    .GetAnalyzerDiagnosticsAsync().ConfigureAwait(false);

                foreach (var diagnostic in diagnostics)
                {
                    bool offered = false;
                    var context = new CodeFixContext(document, diagnostic, (_, _) => offered = true, CancellationToken.None);
                    await CreateProvider().RegisterCodeFixesAsync(context).ConfigureAwait(false);
                    Offers.Add((diagnostic.GetMessage(), offered));
                }
            }
        }
    }
}
