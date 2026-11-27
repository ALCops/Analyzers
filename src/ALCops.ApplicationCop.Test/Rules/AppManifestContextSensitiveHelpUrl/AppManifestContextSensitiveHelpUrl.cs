namespace ALCops.ApplicationCop.Test;

public class AppManifestContextSensitiveHelpUrl
{
    [Test]
    public async Task MissingUrlIsReportedWhenRuleIsEnabled()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest());

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("is missing"));
    }

    [Test]
    public async Task AllowedUrlDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(contextSensitiveHelpUrl: "https://help.contoso.example/my-app"),
            """{"Manifest":{"ContextSensitiveHelpUrl":{"AllowPattern":"^https://help\\.contoso\\.example/.+$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task DisallowedUrlIsReported()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(contextSensitiveHelpUrl: "https://other.example/help"),
            """{"Manifest":{"ContextSensitiveHelpUrl":{"AllowPattern":"^https://help\\.contoso\\.example/.+$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(diagnostics.Single().GetMessage(), Does.Contain("does not match AllowPattern"));
    }
}
