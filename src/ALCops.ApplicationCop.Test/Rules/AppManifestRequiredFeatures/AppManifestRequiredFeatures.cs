namespace ALCops.ApplicationCop.Test;

public class AppManifestRequiredFeatures
{
    [Test]
    public async Task MissingRequiredFeatureIsReported()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"RequiredFeatures":["NoImplicitWith"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestRequiredFeatures }));
        Assert.That(diagnostics.Single().GetMessage(), Is.EqualTo("Required compiler feature 'NoImplicitWith' is not enabled in app.json."));
    }

    [Test]
    public async Task RequiredFeaturePresentInManifestDoesNotReport()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(features: ["NoImplicitWith"]),
            """{"Manifest":{"RequiredFeatures":["NoImplicitWith"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task AppJsonFeatureAliasesMapToCompilerFlags()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(features: ["TranslationFile", "GenerateCaptions"]),
            """{"Manifest":{"RequiredFeatures":["TranslationFile","GenerateCaptions"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task FeatureUnknownToLoadedCompilerIsIgnored()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"RequiredFeatures":["FutureCompilerFeature"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
