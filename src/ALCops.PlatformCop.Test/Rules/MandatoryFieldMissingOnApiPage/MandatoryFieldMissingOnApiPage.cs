using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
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
        [TestCase("ControlNameUsedByNamedVariable")]
        [TestCase("ExistingIdImplicitRec")]
        [TestCase("ExistingIdNamespacedBareSelf")]
        [TestCase("ExistingIdNamespacedRecSelf")]
        [TestCase("ExistingIdQuotedField")]
        [TestCase("ExistingIdThisQualified")]
        [TestCase("InactiveIfAroundLastField")]
        [TestCase("InactiveIfBeforeFirstField")]
        [TestCase("MissingFields")]
        [TestCase("MissingSystemId")]
        [TestCase("MissingSystemModifiedAt")]
        [TestCase("PragmaAroundLastField")]
        [TestCase("PragmaBeforeFirstField")]
        [TestCase("RegionAroundLastField")]
        [TestCase("RegionBeforeFirstField")]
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
        [TestCase("ControlNameInOtherCasing")]
        [TestCase("ControlNameUsedByNamedVariable")]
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
    }
}
