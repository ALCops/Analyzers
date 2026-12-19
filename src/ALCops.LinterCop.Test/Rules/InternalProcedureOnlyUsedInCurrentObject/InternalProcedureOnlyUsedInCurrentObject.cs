using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class InternalProcedureOnlyUsedInCurrentObject : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.InternalProcedureNotReferenced>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(InternalProcedureOnlyUsedInCurrentObject));
        }

        [Test]
        [TestCase("OnlyUsedInCurrentObject")]
        [TestCase("OnlyUsedInCurrentObjectInternalToInternal")]
        [TestCase("OnlyUsedInCurrentObjectMultipleCalls")]
        [TestCase("OnlyUsedInCurrentObjectPropertySyntax")]
        [TestCase("OnlyUsedInCurrentObjectSelfVariable")]
        [TestCase("OnlyUsedInCurrentObjectTrigger")]
        [TestCase("QuotedObjectName")]
        public async Task HasDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject);
        }

        [Test]
        [TestCase("PublicInInternalObject")]
        [TestCase("TestAttribute")]
        [TestCase("UsedInBoth")]
        [TestCase("UsedInOtherObjectOnly")]
        [TestCase("UsedInOtherObjectOnlyPropertySyntax")]
        [TestCase("UsedInOtherObjectOnlyQuotedObjectName")]
        public async Task NoDiagnostic(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.InternalProcedureOnlyUsedInCurrentObject);
        }
    }
}