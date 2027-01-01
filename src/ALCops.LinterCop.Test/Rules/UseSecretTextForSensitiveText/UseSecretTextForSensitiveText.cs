using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class UseSecretTextForSensitiveText : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private AnalyzerTestFixture _errorTolerantFixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UseSecretTextForSensitiveText>();
            _errorTolerantFixture = RoslynFixtureFactory.Create<Analyzers.UseSecretTextForSensitiveText>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseSecretTextForSensitiveText));
        }

        [Test]
        [TestCase("IsolatedStorage")]
        [TestCase("HttpHeaders")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["IsolatedStorage"],
                testCase,
                "13.0",
                "No support for SecretText in IsolatedStorage in versions prior to 13.0."
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseSecretTextForSensitiveText);
        }

        [Test]
        [TestCase("IsolatedStorage")]
        [TestCase("HttpHeaders")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["IsolatedStorage"],
                testCase,
                "13.0",
                "No support for SecretText in IsolatedStorage in versions prior to 13.0."
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseSecretTextForSensitiveText);
        }

        [Test]
        [TestCase("ValidCallBesideMistypedArgument")]
        public async Task HasDiagnosticInDocumentWithErrors(string testCase)
        {
            RequireMinimumVersion(
                "13.0",
                "No support for SecretText in IsolatedStorage in versions prior to 13.0."
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _errorTolerantFixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            _errorTolerantFixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseSecretTextForSensitiveText);
        }

        [Test]
        [TestCase("MistypedArgument")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            RequireMinimumVersion(
                "13.0",
                "No support for SecretText in IsolatedStorage in versions prior to 13.0."
            );

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _errorTolerantFixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            _errorTolerantFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseSecretTextForSensitiveText);
        }
    }
}