using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class ApiPageCanonicalFieldNameGuide : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.ApiPageCanonicalFieldNameGuide _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.ApiPageCanonicalFieldNameGuide>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(ApiPageCanonicalFieldNameGuide));
        }

        [Test]
        [TestCase("FieldWithNo")]
        [TestCase("FieldWithNoBareSelf")]
        [TestCase("FieldWithNoThisRecSelf")]
        [TestCase("FieldWithNoNamespacedRecSelf")]
        [TestCase("FieldWithNoNamespacedBareSelf")]
        [TestCase("MappedFieldsRecSelf")]
        [TestCase("NoSegment")]
        [TestCase("TableFieldNamesInLowercase")]
        [TestCase("MappedFieldsBareSelf")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["FieldWithNoThisRecSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.ApiPageCanonicalFieldNameGuide);
        }

        [Test]
        [TestCase("FieldWithNo")]
        [TestCase("FieldWithNoBareSelf")]
        [TestCase("FieldWithNoThisRecSelf")]
        [TestCase("FieldWithNoNamespacedRecSelf")]
        [TestCase("FieldWithNoNamespacedBareSelf")]
        [TestCase("MappedFieldsBareSelf")]
        [TestCase("FieldWithNoNamedVariable")]
        [TestCase("FieldWithNoNamedVariableOfSourceTable")]
        [TestCase("FieldWithNoNamespacedNamedVariable")]
        [TestCase("FieldWithNoThisNamedVariable")]
        [TestCase("FieldWithNoXRec")]
        [TestCase("NoSegmentMissing")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["FieldWithNoThisRecSelf", "FieldWithNoThisNamedVariable"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.ApiPageCanonicalFieldNameGuide);
        }

        [Test]
        [TestCase("NoSegment", "itemNumber", "customerNumber", "noteNumber", "documentnumber", "customerVATNumber", "vendorItemNumber2", "numberOfNotes")]
        [TestCase("TableFieldNamesInLowercase", "displayName", "number")]
        public async Task SuggestsCanonicalName(string testCase, params string[] expectedNames)
        {
            var markup = new CodeMarkup(await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false));

            var messages = new DiagnosticFixture().GetDiagnostics(markup.Code)
                .OrderBy(diagnostic => diagnostic.Location.SourceSpan.Start)
                .Select(diagnostic => diagnostic.GetMessage());

            Assert.That(messages, Is.EqualTo(expectedNames.Select(name =>
                string.Format(
                    System.Globalization.CultureInfo.InvariantCulture,
                    DiagnosticDescriptors.ApiPageCanonicalFieldNameGuide.MessageFormat.ToString(),
                    name))));
        }

        private sealed class DiagnosticFixture : AnalyzerTestFixture
        {
            protected override string LanguageName => LanguageNames.AL;

            protected override DiagnosticAnalyzer CreateAnalyzer() => new Analyzers.ApiPageCanonicalFieldNameGuide();

            public ImmutableArray<Diagnostic> GetDiagnostics(string code) =>
                CreateDocumentFromCode(code).Project
                    .GetCompilationAsync(CancellationToken.None).AsTask().GetAwaiter().GetResult()!
                    .WithAnalyzers(ImmutableArray.Create(CreateAnalyzer()), cancellationToken: CancellationToken.None)
                    .GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        }
    }
}