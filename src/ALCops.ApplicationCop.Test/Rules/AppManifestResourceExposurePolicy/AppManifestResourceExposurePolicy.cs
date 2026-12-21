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
        Assert.That(diagnostics.Single().GetMessage(), Is.EqualTo("app.json resourceExposurePolicy is missing."));
    }

    [Test]
    public async Task DifferingFlagsAreNamedInTheDiagnostic()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(resourceExposurePolicy: new Dictionary<string, bool>
        {
            ["allowDebugging"] = false,
            ["allowDownloadingSource"] = false,
            ["includeSourceInSymbolFile"] = false,
            ["applyToDevExtension"] = false
        });
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestResourceExposurePolicy>(
            DiagnosticIds.AppManifestResourceExposurePolicy,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestResourceExposurePolicy), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"ResourceExposurePolicy":{"AllowDebugging":true,"AllowDownloadingSource":false}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestResourceExposurePolicy }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json resourceExposurePolicy has values that differ for: allowDebugging."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "resourceExposurePolicy");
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
