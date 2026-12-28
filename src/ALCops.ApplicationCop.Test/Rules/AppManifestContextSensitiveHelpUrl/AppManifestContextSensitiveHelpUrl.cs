namespace ALCops.ApplicationCop.Test;

public class AppManifestContextSensitiveHelpUrl
{
    [Test]
    public async Task MissingUrlIsReportedWhenRuleIsEnabled()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest();
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            appJson);

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(diagnostics.Single().GetMessage(), Is.EqualTo("app.json contextSensitiveHelpUrl is missing."));
        var lineSpan = diagnostics.Single().Location.GetLineSpan();
        Assert.That(Path.GetFileName(lineSpan.Path), Is.EqualTo("app.json"));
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
        string appJson = AppManifestRuleTestHelper.CreateManifest(contextSensitiveHelpUrl: "https://other.example/help");
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"ContextSensitiveHelpUrl":{"AllowPattern":"^https://help\\.contoso\\.example/.+$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json contextSensitiveHelpUrl 'https://other.example/help' does not match the configured AllowPattern."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "contextSensitiveHelpUrl");
    }

    [Test]
    public async Task DisallowPatternMatchIsReported()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(
            contextSensitiveHelpUrl: "http://help.contoso.example/app");
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"ContextSensitiveHelpUrl":{"DisallowPattern":"^http://"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json contextSensitiveHelpUrl 'http://help.contoso.example/app' matches the configured DisallowPattern."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "contextSensitiveHelpUrl");
    }

    [Test]
    public async Task InvalidAllowPatternIsReported()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(
            contextSensitiveHelpUrl: "https://help.contoso.example/app");
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestContextSensitiveHelpUrl>(
            DiagnosticIds.AppManifestContextSensitiveHelpUrl,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestContextSensitiveHelpUrl), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"ContextSensitiveHelpUrl":{"AllowPattern":"("}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestContextSensitiveHelpUrl }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json contextSensitiveHelpUrl 'https://help.contoso.example/app' cannot be checked because the configured AllowPattern is not a valid regular expression."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "contextSensitiveHelpUrl");
    }
}
