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
    }
}