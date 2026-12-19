using ALCops.ApplicationCop.Analyzers;

namespace ALCops.ApplicationCop.Test;

public class AppManifestPublisher
{
    [Test]
    public async Task ConfiguredPatternReportsDifferentPublisher()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(publisher: "Other");
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"Publisher":{"AllowPattern":"^Contoso Ltd\\.$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestPublisher }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json publisher 'Other' does not match the configured AllowPattern."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "publisher");
    }

    [Test]
    public async Task MatchingPatternDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"Publisher":{"AllowPattern":"^Contoso Ltd\\.$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task DisallowedPatternReportsMatchingPublisher()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Contoso"),
            """{"Manifest":{"Publisher":{"DisallowPattern":"^Contoso$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestPublisher }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json publisher 'Contoso' matches the configured DisallowPattern."));
    }

    [Test]
    public async Task BothPatternsReportPublisherThatMatchesAllowButAlsoDisallow()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Contoso Test"),
            """{"Manifest":{"Publisher":{"AllowPattern":"^Contoso","DisallowPattern":"Test$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(
            diagnostics.Select(diagnostic => diagnostic.GetMessage()),
            Is.EqualTo(new[] { "app.json publisher 'Contoso Test' matches the configured DisallowPattern." }));
    }

    [Test]
    public async Task BothPatternsDoNotReportPublisherThatSatisfiesBoth()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Contoso Ltd."),
            """{"Manifest":{"Publisher":{"AllowPattern":"^Contoso","DisallowPattern":"Test$"}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task NoPatternDoesNotImposeAnExpectedPublisher()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Any publisher"));

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task InvalidPatternIsReported()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Contoso"),
            """{"Manifest":{"Publisher":{"AllowPattern":"["}}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestPublisher }));
        Assert.That(
            diagnostics.Single().GetMessage(),
            Is.EqualTo("app.json publisher 'Contoso' cannot be checked because the configured AllowPattern is not a valid regular expression."));
    }

    [Test]
    public async Task RuleIsDisabledUnlessEnabledByRuleset()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestPublisher>(
            DiagnosticIds.AppManifestPublisher,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestPublisher), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(publisher: "Other"),
            """{"Manifest":{"Publisher":{"AllowPattern":"^Contoso"}}}""",
            enableRule: false);

        Assert.That(diagnostics, Is.Empty);
    }
}