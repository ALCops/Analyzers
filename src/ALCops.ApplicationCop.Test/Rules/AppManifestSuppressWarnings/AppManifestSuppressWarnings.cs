namespace ALCops.ApplicationCop.Test;

public class AppManifestSuppressWarnings
{
    [Test]
    public async Task ConfiguredWarningSuppressionsAreReportedByPolicy()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(suppressWarnings: ["AL0001", "AL0002"]),
            """{"Manifest":{"DisallowSuppressWarnings":true}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestSuppressWarnings }));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("AL0001, AL0002"));
        Assert.That(diagnostics.Single().GetMessage(), Does.Not.Contain("deprecated"));
    }

    [Test]
    public async Task RuleDoesNotReportWhenPolicyIsNotEnabled()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(suppressWarnings: ["AL0001"]),
            """{"Manifest":{"DisallowSuppressWarnings":false}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task NoSuppressionsDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestSuppressWarnings>(
            DiagnosticIds.AppManifestSuppressWarnings,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestSuppressWarnings), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"DisallowSuppressWarnings":true}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
