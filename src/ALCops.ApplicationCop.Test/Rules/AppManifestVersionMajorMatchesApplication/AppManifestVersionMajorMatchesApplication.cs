namespace ALCops.ApplicationCop.Test;

public class AppManifestVersionMajorMatchesApplication
{
    [Test]
    public async Task DifferentMajorVersionsAreReported()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(version: "26.1.0.0", application: "27.0.0.0");
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "HasDiagnostic"),
            appJson);

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestVersionMajorMatchesApplication }));
        Assert.That(diagnostics.Single().GetMessage(), Is.EqualTo("app.json version major '26' does not match application major '27'."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "version");
    }

    [Test]
    public async Task MatchingMajorVersionsDoNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(version: "27.5.0.0", application: "27.0.0.0"));

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task MissingApplicationDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(version: "26.1.0.0", application: null));

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
