using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class ExplicitlySetRunTrigger : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private AnalyzerTestFixture _errorTolerantFixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.ExplicitlySetRunTrigger>();
            _errorTolerantFixture = RoslynFixtureFactory.Create<Analyzers.ExplicitlySetRunTrigger>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(ExplicitlySetRunTrigger));
        }

        [Test]
        [TestCase("Delete")]
        [TestCase("DeleteAll")]
        [TestCase("Insert")]
        [TestCase("Modify")]
        [TestCase("ModifyAll")]
        [TestCase("DeleteWithoutParentheses")]
        [TestCase("DeleteAllWithoutParentheses")]
        [TestCase("InsertWithoutParentheses")]
        [TestCase("ModifyWithoutParentheses")]
        [TestCase("InsertRecSelf")]
        [TestCase("InsertBareSelf")]
        [TestCase("InsertThisSelf")]
        [TestCase("InsertBareSelfWithoutParentheses")]
        [TestCase("ModifyAllBareSelf")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("ModifyBareSelf")]
        [TestCase("ModifyBareSelfInTableExtension")]
        [TestCase("ModifyBareSelfWithoutParentheses")]
        [TestCase("ModifyDataItemBare")]
        [TestCase("ModifyDataItemInReportExtension")]
        [TestCase("ModifyDataItemNamed")]
        [TestCase("ModifyDataItemNestedBare")]
        [TestCase("ModifyNamespacedNamedVariable")]
        [TestCase("ModifyPageBare")]
        [TestCase("ModifyPageBareWithoutParentheses")]
        [TestCase("ModifyPageExtensionBare")]
        [TestCase("ModifyPageExtensionRec")]
        [TestCase("ModifyPageRec")]
        [TestCase("ModifyPageThisRec")]
        [TestCase("ModifyRecSelfInTableExtension")]
        [TestCase("ModifyRequestPageBare")]
        [TestCase("ModifyRequestPageNamedVariableInReportExtension")]
        [TestCase("ModifyRequestPageRec")]
        [TestCase("ModifyRequestPageThisRec")]
        [TestCase("ModifyTableNoOnRunBare")]
        [TestCase("ModifyTableNoOnRunBareWithoutParentheses")]
        [TestCase("ModifyTableNoOnRunRec")]
        [TestCase("ModifyThisSelfInTableExtension")]
        [TestCase("ModifyXmlPortElementNamed")]
        [TestCase("ModifyXmlPortRequestPageRec")]
        [TestCase("ModifyAllTwoPairs")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ModifyAllTwoPairs"],
                testCase,
                "30.0.43",
                "ModifyAll with several field/value pairs requires runtime version 30.0.");

            SkipTestIfVersionIsTooLow(
                ["InsertThisSelf", "ModifyThisSelfInTableExtension", "ModifyPageThisRec", "ModifyRequestPageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "ModifyBareSelfInTableExtension",
                    "ModifyDataItemInReportExtension",
                    "ModifyPageExtensionBare",
                    "ModifyPageExtensionRec",
                    "ModifyRecSelfInTableExtension",
                    "ModifyRequestPageNamedVariableInReportExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.ExplicitlySetRunTrigger);
        }

        [Test]
        [TestCase("DeleteAllRunTriggerFalse")]
        [TestCase("DeleteAllRunTriggerTrue")]
        [TestCase("DeleteRunTriggerFalse")]
        [TestCase("DeleteRunTriggerTrue")]
        [TestCase("InsertRunTriggerFalse")]
        [TestCase("InsertRunTriggerTrue")]
        [TestCase("ModifyAllRunTriggerFalse")]
        [TestCase("ModifyAllRunTriggerTrue")]
        [TestCase("ModifyRunTriggerFalse")]
        [TestCase("ModifyRunTriggerTrue")]
        [TestCase("BareSelfRunTriggerTrue")]
        [TestCase("ListInsertInTable")]
        [TestCase("ObsoleteProcedure")]
        [TestCase("RecSelfRunTriggerTrue")]
        [TestCase("RecordRefVariable")]
        [TestCase("StaticBuiltInInTable")]
        [TestCase("ThisSelfRunTriggerTrue")]
        [TestCase("UserProcedureNamedInsert")]
        [TestCase("ModifyAllTwoPairsRunTriggerTrue")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ModifyAllTwoPairsRunTriggerTrue"],
                testCase,
                "30.0.43",
                "ModifyAll with several field/value pairs requires runtime version 30.0.");

            SkipTestIfVersionIsTooLow(
                ["ThisSelfRunTriggerTrue"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.ExplicitlySetRunTrigger);
        }

        [Test]
        [TestCase("ValidCallBesideMistypedArgument")]
        public async Task HasDiagnosticInDocumentWithErrors(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _errorTolerantFixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            _errorTolerantFixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.ExplicitlySetRunTrigger);
        }

        [Test]
        [TestCase("MistypedArgument")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _errorTolerantFixture.NoException(code.Replace("[|", "").Replace("|]", ""));
            _errorTolerantFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.ExplicitlySetRunTrigger);
        }

        // Markers match on intersection, so only the location text proves that the name alone is reported.
        [Test]
        [TestCase("ModifyWithoutParentheses", "Modify")]
        [TestCase("ModifyBareSelf", "Modify")]
        [TestCase("ModifyBareSelfWithoutParentheses", "Modify")]
        [TestCase("ModifyAllBareSelf", "ModifyAll")]
        [TestCase("ModifyPageBare", "Modify")]
        [TestCase("ModifyTableNoOnRunBare", "Modify")]
        [TestCase("ModifyDataItemBare", "Modify")]
        [TestCase("InsertBareSelf", "Insert")]
        [TestCase("ModifyBareSelfInTableExtension", "Modify")]
        [TestCase("ModifyPageExtensionBare", "Modify")]
        [TestCase("ModifyRequestPageBare", "Modify")]
        [TestCase("ModifyDataItemNestedBare", "Modify")]
        [TestCase("ModifyDataItemInReportExtension", "Modify")]
        public async Task ReportsMethodNameOnly(string testCase, string methodName)
        {
            SkipTestIfVersionIsTooLow(
                ["ModifyBareSelfInTableExtension", "ModifyPageExtensionBare", "ModifyDataItemInReportExtension"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var markup = new CodeMarkup(await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false));

            var diagnostics = new DiagnosticFixture().GetDiagnostics(markup.Code);

            Assert.That(diagnostics, Has.Length.EqualTo(markup.AllLocators.Count));
            using (Assert.EnterMultipleScope())
            {
                foreach (var diagnostic in diagnostics)
                {
                    Assert.That(diagnostic.GetMessage(), Does.StartWith($"The method call '{methodName}' "));
                    Assert.That(
                        diagnostic.Location.SourceTree!.GetText().ToString(diagnostic.Location.SourceSpan),
                        Is.EqualTo(methodName));
                }
            }
        }

        private sealed class DiagnosticFixture : AnalyzerTestFixture
        {
            protected override string LanguageName => LanguageNames.AL;

            protected override DiagnosticAnalyzer CreateAnalyzer() => new Analyzers.ExplicitlySetRunTrigger();

            public ImmutableArray<Diagnostic> GetDiagnostics(string code) =>
                CreateDocumentFromCode(code).Project
                    .GetCompilationAsync(CancellationToken.None).AsTask().GetAwaiter().GetResult()!
                    .WithAnalyzers(ImmutableArray.Create(CreateAnalyzer()), cancellationToken: CancellationToken.None)
                    .GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult();
        }
    }
}