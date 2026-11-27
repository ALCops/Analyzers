namespace ALCops.ApplicationCop.Test;

public class AppManifestVersionMajorMatchesApplication
{
    [Test]
    public async Task DifferentMajorVersionsAreReportedWhenConfigured()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(version: "26.1.0.0", application: "27.0.0.0"),
            """{"Manifest":{"VersionMajorMatchesApplication":true}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestVersionMajorMatchesApplication }));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("'26'"));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("'27'"));
    }

    [Test]
    public async Task MatchingMajorVersionsDoNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(version: "27.5.0.0", application: "27.0.0.0"),
            """{"Manifest":{"VersionMajorMatchesApplication":true}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task RuleDoesNotReportWhenNotConfigured()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestVersionMajorMatchesApplication>(
            DiagnosticIds.AppManifestVersionMajorMatchesApplication,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestVersionMajorMatchesApplication), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(version: "26.1.0.0", application: "27.0.0.0"),
            """{"Manifest":{"VersionMajorMatchesApplication":false}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
