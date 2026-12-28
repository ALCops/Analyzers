namespace ALCops.ApplicationCop.Test;

public class AppManifestRequiredFeatures
{
    [Test]
    public async Task MissingRequiredFeatureIsReported()
    {
        string appJson = AppManifestRuleTestHelper.CreateManifest(features: []);
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "HasDiagnostic"),
            appJson,
            """{"Manifest":{"RequiredFeatures":["NoImplicitWith"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[] { DiagnosticIds.AppManifestRequiredFeatures }));
        Assert.That(diagnostics.Single().GetMessage(), Is.EqualTo("app.json features does not enable the required compiler feature 'NoImplicitWith'."));
        AppManifestRuleTestHelper.AssertReportedOnProperty(diagnostics.Single(), appJson, "features");
    }

    [Test]
    public async Task TwoMissingRequiredFeaturesAreReported()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "HasDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"RequiredFeatures":["NoImplicitWith","TranslationFile"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics.Select(diagnostic => diagnostic.Id), Is.EqualTo(new[]
        {
            DiagnosticIds.AppManifestRequiredFeatures,
            DiagnosticIds.AppManifestRequiredFeatures
        }));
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
    public async Task AppJsonFeatureNamesAreCaseInsensitive()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(features: ["NoImplicitWith"]),
            """{"Manifest":{"RequiredFeatures":["noimplicitwith"]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }

    [Test]
    public async Task LcgTranslationFileAliasMapsToCompilerFlag()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(features: ["LcgTranslationFile"]),
            """{"Manifest":{"RequiredFeatures":["LcgTranslationFile"]}}""");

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

    [Test]
    public async Task NullRequiredFeatureIsIgnored()
    {
        var diagnostics = await AppManifestRuleTestHelper.AnalyzeAsync<Analyzers.AppManifestRequiredFeatures>(
            DiagnosticIds.AppManifestRequiredFeatures,
            AppManifestRuleTestHelper.ReadFixture(nameof(AppManifestRequiredFeatures), "NoDiagnostic"),
            AppManifestRuleTestHelper.CreateManifest(),
            """{"Manifest":{"RequiredFeatures":[null]}}""");

        AppManifestRuleTestHelper.AssertNoAnalyzerException(diagnostics);
        Assert.That(diagnostics, Is.Empty);
    }
}
