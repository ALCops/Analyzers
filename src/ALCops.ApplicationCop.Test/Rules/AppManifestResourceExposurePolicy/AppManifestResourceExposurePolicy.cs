namespace ALCops.ApplicationCop.Test;

public class AppManifestResourceExposurePolicy
{
    [Test]
    public async Task MissingPolicyIsReportedEvenThoughDefaultsAreRestrictive()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestResourceExposurePolicy>(
            DiagnosticIds.AppManifestResourceExposurePolicy,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestResourceExposurePolicy), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest());

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestResourceExposurePolicy }));
    }

    [Test]
    public async Task DifferingFlagsAreNamedInTheDiagnostic()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestResourceExposurePolicy>(
            DiagnosticIds.AppManifestResourceExposurePolicy,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestResourceExposurePolicy), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(resourceExposurePolicy: new Dictionary<string, bool>
            {
                ["allowDebugging"] = false,
                ["allowDownloadingSource"] = false,
                ["includeSourceInSymbolFile"] = false,
                ["applyToDevExtension"] = false
            }),
            """{"Manifest":{"ResourceExposurePolicy":{"AllowDebugging":true,"AllowDownloadingSource":false}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestResourceExposurePolicy }));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("allowDebugging"));
        Assert.That(diagnostics.Single().GetMessage(), Does.Not.Contain("allowDownloadingSource"));
    }

    [Test]
    public async Task MatchingConfiguredFlagsDoNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestResourceExposurePolicy>(
            DiagnosticIds.AppManifestResourceExposurePolicy,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestResourceExposurePolicy), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(resourceExposurePolicy: new Dictionary<string, bool>
            {
                ["allowDebugging"] = true,
                ["allowDownloadingSource"] = false
            }),
            """{"Manifest":{"ResourceExposurePolicy":{"AllowDebugging":true,"AllowDownloadingSource":false}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task PresentPolicyNeedsNoExpectedValues()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestResourceExposurePolicy>(
            DiagnosticIds.AppManifestResourceExposurePolicy,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestResourceExposurePolicy), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(resourceExposurePolicy: new Dictionary<string, bool>
            {
                ["allowDebugging"] = false
            }));

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
