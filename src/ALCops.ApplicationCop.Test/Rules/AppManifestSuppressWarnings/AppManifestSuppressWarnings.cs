namespace ALCops.ApplicationCop.Test;

public class AppManifestSuppressWarnings
{
    [Test]
    public async Task WarningSuppressionsAreReportedByPolicy()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(suppressWarnings: ["AL0001", "AL0002"]);
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "HasDiagnostic"),
            appJson);

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestSuppressWarnings }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json suppressWarnings contains AL0001, AL0002, contrary to the configured team policy."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "suppressWarnings");
    }

    [Test]
    public async Task DuplicateWarningSuppressionsAreDeDuplicated()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(suppressWarnings: ["AL0001", "AL0001"]);
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "HasDiagnostic"),
            appJson);

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestSuppressWarnings }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json suppressWarnings contains AL0001, contrary to the configured team policy."));
    }

    [Test]
    public async Task NoSuppressionsDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest());

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
