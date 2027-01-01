using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class DuplicateODataEntityName : NavCodeAnalysisBase
    {
        private const string SameModuleTargetReason = "No support for pageextensions when target itself is already declared in the same module";
        private const string ThisKeywordReason = "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).";

        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.DuplicateODataEntityName>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(DuplicateODataEntityName));
        }

        [Test]
        [TestCase("DotRemoval")]
        [TestCase("PercentSign")]
        [TestCase("ParenthesisRemoval")]
        [TestCase("SlashToUnderscore")]
        [TestCase("PageExtensionCollision")]
        [TestCase("PrimaryKeyCollision")]
        [TestCase("ThreeWayCollision")]
        [TestCase("MultiplePageExtensionCollision")]
        [TestCase("PrimaryKeyCollisionBareSelf")]
        [TestCase("PrimaryKeyCollisionThisRecSelf")]
        [TestCase("PrimaryKeyCollisionImplicitPrimaryKey")]
        [TestCase("PrimaryKeyCollisionNamedVariable")]
        [TestCase("PrimaryKeyCollisionThisNamedVariable")]
        [TestCase("PrimaryKeyCollisionXRec")]
        [TestCase("PrimaryKeyCollisionNamedVariableOfOtherTable")]
        [TestCase("PrimaryKeyCollisionGlobalVariableNamedLikeField")]
        [TestCase("PrimaryKeyCollisionNamespacedRecSelf")]
        [TestCase("PrimaryKeyCollisionNamespacedBareSelf")]
        [TestCase("PrimaryKeyCollisionNamespacedNamedVariable")]
        [TestCase("PageExtensionPrimaryKeyCollisionRecSelf")]
        [TestCase("PageExtensionPrimaryKeyCollisionBareSelf")]
        [TestCase("PageExtensionPrimaryKeyCollisionNamedVariable")]
        [TestCase("PageExtensionPrimaryKeyOnBasePageNamedVariable")]
        [TestCase("PageExtensionPrimaryKeyOnSiblingNamedVariable")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "PageExtensionCollision",
                    "MultiplePageExtensionCollision",
                    "PageExtensionPrimaryKeyCollisionRecSelf",
                    "PageExtensionPrimaryKeyCollisionBareSelf",
                    "PageExtensionPrimaryKeyCollisionNamedVariable",
                    "PageExtensionPrimaryKeyOnBasePageNamedVariable",
                    "PageExtensionPrimaryKeyOnSiblingNamedVariable"
                ],
                testCase,
                "13.0",
                SameModuleTargetReason);

            SkipTestIfVersionIsTooLow(
                ["PrimaryKeyCollisionThisRecSelf", "PrimaryKeyCollisionThisNamedVariable"],
                testCase,
                "14.0",
                ThisKeywordReason);

            var code = await ReadFixtureAsync(nameof(HasDiagnostic), testCase).ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateODataEntityName);
        }

        [Test]
        [TestCase("UniqueNames")]
        [TestCase("ApiPage")]
        [TestCase("RoleCenterPage")]
        [TestCase("ObsoletePage")]
        [TestCase("PageExtensionUniqueNames")]
        [TestCase("PrimaryKeyFieldOnPage")]
        [TestCase("PrimaryKeyFieldOnPageBareSelf")]
        [TestCase("PrimaryKeyFieldOnPageThisRecSelf")]
        [TestCase("PrimaryKeyFieldOnPageNextToNamedVariable")]
        [TestCase("PrimaryKeyFieldOnPageImplicitPrimaryKey")]
        [TestCase("PrimaryKeyFieldOnPageNamespacedRecSelf")]
        [TestCase("PrimaryKeyFieldOnPageNamespacedBareSelf")]
        [TestCase("PageExtensionPrimaryKeyFieldRecSelf")]
        [TestCase("PageExtensionPrimaryKeyFieldBareSelf")]
        [TestCase("PageExtensionPrimaryKeyOnBasePageRecSelf")]
        [TestCase("PageExtensionPrimaryKeyOnBasePageBareSelf")]
        [TestCase("PageExtensionPrimaryKeyOnBasePageThisRecSelf")]
        [TestCase("PageExtensionPrimaryKeyOnBasePageNamespaced")]
        [TestCase("PageExtensionPrimaryKeyOnSiblingRecSelf")]
        [TestCase("PageExtensionPrimaryKeyOnSiblingBareSelf")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "PageExtensionUniqueNames",
                    "PageExtensionPrimaryKeyFieldRecSelf",
                    "PageExtensionPrimaryKeyFieldBareSelf",
                    "PageExtensionPrimaryKeyOnBasePageRecSelf",
                    "PageExtensionPrimaryKeyOnBasePageBareSelf",
                    "PageExtensionPrimaryKeyOnBasePageNamespaced",
                    "PageExtensionPrimaryKeyOnSiblingRecSelf",
                    "PageExtensionPrimaryKeyOnSiblingBareSelf"
                ],
                testCase,
                "13.0",
                SameModuleTargetReason);

            SkipTestIfVersionIsTooLow(
                ["PrimaryKeyFieldOnPageThisRecSelf", "PageExtensionPrimaryKeyOnBasePageThisRecSelf"],
                testCase,
                "14.0",
                ThisKeywordReason);

            var code = await ReadFixtureAsync(nameof(NoDiagnostic), testCase).ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateODataEntityName);
        }

        // The base page lives in another app: once as a project in the same workspace (source symbols)
        // and once as an .app package (symbols read back from the serialized symbol reference).
        [Test]
        public async Task HasDiagnosticOnReferencedPage(
            [Values(
                "ReferencedPageWithoutPrimaryKeyField",
                "ReferencedPagePrimaryKeyNamedVariable",
                "ReferencedPagePrimaryKeySpacedNamedVariable",
                "ReferencedPagePrimaryKeyCommentNamedVariable",
                "ReferencedPagePrimaryKeyXRec",
                "ReferencedPagePrimaryKeyOnSiblingNamedVariable")] string testCase,
            [Values] bool packaged)
        {
            await AssertOnReferencedPage(nameof(HasDiagnostic), testCase, packaged, expected: true).ConfigureAwait(false);
        }

        [Test]
        public async Task NoDiagnosticOnReferencedPage(
            [Values(
                "ReferencedPagePrimaryKeyRecSelf",
                "ReferencedPagePrimaryKeyBareSelf",
                "ReferencedPagePrimaryKeyThisRecSelf",
                "ReferencedPagePrimaryKeyUnquotedRecSelf",
                "ReferencedPagePrimaryKeyUnquotedBareSelf",
                "ReferencedPagePrimaryKeyQuotedRecSelf",
                "ReferencedPagePrimaryKeySpacedRecSelf",
                "ReferencedPagePrimaryKeyLineBreakRecSelf",
                "ReferencedPagePrimaryKeySpacedThisRecSelf",
                "ReferencedPagePrimaryKeyLeadingCommentRecSelf",
                "ReferencedPagePrimaryKeyTrailingCommentRecSelf",
                "ReferencedPagePrimaryKeyLeadingDirectiveRecSelf",
                "ReferencedPagePrimaryKeyOnSiblingRecSelf")] string testCase,
            [Values] bool packaged)
        {
            await AssertOnReferencedPage(nameof(NoDiagnostic), testCase, packaged, expected: false).ConfigureAwait(false);
        }

        // A bare name that is a global variable is only told from a field where the expression is bound.
        [Test]
        [TestCase("ReferencedPagePrimaryKeyNamedLikeGlobalVariable")]
        public async Task HasDiagnosticOnProjectReferencedPage(string testCase)
        {
            await AssertOnReferencedPage(nameof(HasDiagnostic), testCase, packaged: false, expected: true).ConfigureAwait(false);
        }

        [Test]
        [TestCase("ReferencedPagePrimaryKeyNamedLikeGlobalVariable")]
        public async Task NoDiagnosticOnPackagedPage(string testCase)
        {
            await AssertOnReferencedPage(nameof(NoDiagnostic), testCase, packaged: true, expected: false).ConfigureAwait(false);
        }

        private async Task AssertOnReferencedPage(string folder, string testCase, bool packaged, bool expected)
        {
            SkipTestIfVersionIsTooLow(
                ["ReferencedPagePrimaryKeyOnSiblingNamedVariable", "ReferencedPagePrimaryKeyOnSiblingRecSelf"],
                testCase,
                "13.0",
                SameModuleTargetReason);

            SkipTestIfVersionIsTooLow(
                ["ReferencedPagePrimaryKeyThisRecSelf", "ReferencedPagePrimaryKeySpacedThisRecSelf"],
                testCase,
                "14.0",
                ThisKeywordReason);

            var dependencyCode = await ReadFixtureAsync("DependencyProject", testCase).ConfigureAwait(false);
            var code = await ReadFixtureAsync(folder, testCase).ConfigureAwait(false);

            if (packaged)
            {
                var markup = new CodeMarkup(code);
                var diagnostics = await PackagedDependency.AnalyzeAsync(new Analyzers.DuplicateODataEntityName(), dependencyCode, markup.Code).ConfigureAwait(false);

                Assert.That(
                    diagnostics.Select(d => (d.Id, d.Location.SourceSpan)),
                    Is.EqualTo(expected
                        ? markup.AllLocators.Select(l => (DiagnosticIds.DuplicateODataEntityName, l.GetSpan()))
                        : []));
                return;
            }

            var fixture = RoslynFixtureFactory.Create<Analyzers.DuplicateODataEntityName>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoException(new CodeMarkup(code).Code);
            if (expected)
                fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateODataEntityName);
            else
                fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.DuplicateODataEntityName);
        }

        private Task<string> ReadFixtureAsync(string folder, string testCase) =>
            File.ReadAllTextAsync(Path.Combine(_testCasePath, folder, $"{testCase}.al"));
    }
}
