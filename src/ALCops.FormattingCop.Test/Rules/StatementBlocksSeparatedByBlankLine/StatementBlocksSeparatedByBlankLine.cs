using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.FormattingCop.Test
{
    public class StatementBlocksSeparatedByBlankLine : NavCodeAnalysisBase
    {
        // Named alcops.json snippets injected via MemoryFileSystem. Keys are the settingsKey
        // TestCase parameter below; null means "no alcops.json — use defaults".
        private static readonly Dictionary<string, byte[]> Settings = new()
        {
#pragma warning disable IDE0055 // Aligned lookup table; the formatter has no aligned-assignment option
            ["OneLinerAll"]           = Utf8("""{"StatementBlockSpacing":{"OneLinerMode":"All"}}"""),
            ["ControlFlowOff"]        = Utf8("""{"StatementBlockSpacing":{"ControlFlowBefore":false,"ControlFlowAfter":false}}"""),
            ["ScopeLeavingOff"]       = Utf8("""{"StatementBlockSpacing":{"ScopeLeavingMode":"Off"}}"""),
            ["ExitOnly"]              = Utf8("""{"StatementBlockSpacing":{"ScopeLeavingMode":"ExitOnly"}}"""),
            ["ErrorOnly"]             = Utf8("""{"StatementBlockSpacing":{"ScopeLeavingMode":"ErrorOnly"}}"""),
            ["ElseChainRequireBlank"] = Utf8("""{"StatementBlockSpacing":{"ElseChainBeforeMode":"RequireBlank"}}"""),
            ["ControlFlowBeforeOnly"] = Utf8("""{"StatementBlockSpacing":{"ControlFlowBefore":true,"ControlFlowAfter":false}}"""),
            ["ControlFlowAfterOnly"]  = Utf8("""{"StatementBlockSpacing":{"ControlFlowBefore":false,"ControlFlowAfter":true}}"""),
            // Malformed enum value must be tolerated by ALCopsSettingsProvider: settings fall back
            // to defaults silently (JsonException catch in DeserializeSettings). Under defaults
            // ScopeLeavingMode=ExitAndError, so ExitOnly-fixture markers must still fire — proving
            // defaults kicked in.
            ["Malformed"]             = Utf8("""{"StatementBlockSpacing":{"ScopeLeavingMode":"NotAnEnumValue"}}"""),
            // Regression guard for issue #328: explicit `null` on the nested settings object
            // deserializes without JsonException (deserializers ignore NRT). Provider must
            // normalize null back to defaults so the analyzer does not NRE on property access.
            ["StatementBlockSpacingNull"] = Utf8("""{"StatementBlockSpacing":null}"""),
#pragma warning restore IDE0055
        };

        private string _testCasePath;
        private string _ruleSetPath;

        [SetUp]
        public void Setup()
        {
            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(StatementBlocksSeparatedByBlankLine));

            _ruleSetPath = Path.Combine(_testCasePath, $"{nameof(StatementBlocksSeparatedByBlankLine)}.ruleset.json");
        }

        [Test]
        // Default settings (no alcops.json injected).
        [TestCase(null, "ControlFlowSpacingMissing")]
        [TestCase(null, "ControlFlowInteractionSpacing")]
        [TestCase(null, "ScopeLeavingSpacingMissing")]
        [TestCase(null, "FieldErrorSpacingMissing")]
        // Comment-only lines between statements must not satisfy the blank-line requirement.
        [TestCase(null, "CommentBetweenStatements")]
        // Config-driven positive cases.
        [TestCase("OneLinerAll", "OneLinerAll")]
        [TestCase("ScopeLeavingOff", "ControlFlowInteractionSpacing")]
        [TestCase("ExitOnly", "ExitOnly")]
        [TestCase("ErrorOnly", "ErrorOnly")]
        [TestCase("ElseChainRequireBlank", "ElseChainBlank")]
        // ControlFlowBeforeOnly fixture marks only the 'if' keyword; the trailing Message() call
        // (missing blank line after 'end;') is intentionally unmarked because "after" is off.
        [TestCase("ControlFlowBeforeOnly", "ControlFlowBeforeOnly")]
        // ControlFlowAfterOnly fixture marks only the trailing Message() call; the 'if' keyword
        // is intentionally unmarked because "before" is off.
        [TestCase("ControlFlowAfterOnly", "ControlFlowAfterOnly")]
        [TestCase("ControlFlowAfterOnly", "ControlFlowAfterAdjacentControlFlow")]
        // Regression guard for malformed alcops.json → provider must fall back to defaults; the
        // ExitOnly fixture's exit markers require the default ScopeLeavingMode=ExitAndError.
        [TestCase("Malformed", "ExitOnly")]
        // Regression guard for issue #328: explicit null on the nested settings object must not
        // NRE and must fall back to defaults; ExitOnly markers fire under the default mode.
        [TestCase("StatementBlockSpacingNull", "ExitOnly")]
        public async Task HasDiagnostic(string? settingsKey, string fixtureName)
        {
            var code = await LoadFixtureAsync(fixtureName);

            CreateFixture(settingsKey)
                .HasDiagnosticAtAllMarkers(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine);
        }

        [Test]
        // Default settings.
        [TestCase(null, "ControlFlowSpacingValid")]
        [TestCase(null, "ScopeLeavingSpacingValid")]
        [TestCase(null, "FieldErrorSpacingValid")]
        [TestCase(null, "DisabledByDefault")]
        // Disabling ControlFlowBefore/After entirely must silence the ControlFlowSpacingMissing fixture.
        [TestCase("ControlFlowOff", "ControlFlowSpacingMissing")]
        // ScopeLeavingMode=Off must silence both scope-leaving fixtures.
        [TestCase("ScopeLeavingOff", "ExitOnly")]
        [TestCase("ScopeLeavingOff", "ErrorOnly")]
        // ExitOnly config must suppress Error() markers in the ErrorOnly fixture.
        [TestCase("ExitOnly", "ErrorOnly")]
        // ErrorOnly config must suppress exit markers in the ExitOnly fixture.
        [TestCase("ErrorOnly", "ExitOnly")]
        // ElseChainBeforeMode=RequireBlank must accept the well-spaced else-chain fixture.
        [TestCase("ElseChainRequireBlank", "ElseChainBlankValid")]
        public async Task NoDiagnostic(string? settingsKey, string fixtureName)
        {
            var code = await LoadFixtureAsync(fixtureName);

            CreateFixture(settingsKey)
                .NoDiagnosticAtAllMarkers(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine);
        }

        // Receiver forms of the record method FieldError; every form is the same terminator.
        [Test]
        [TestCase("FieldErrorNamedVariable")]
        [TestCase("FieldErrorRecSelf")]
        [TestCase("FieldErrorBareSelf")]
        [TestCase("FieldErrorThisSelf")]
        [TestCase("FieldErrorRecSelfInTableExtension")]
        [TestCase("FieldErrorBareSelfInTableExtension")]
        [TestCase("FieldErrorThisSelfInTableExtension")]
        [TestCase("FieldErrorOnRunRec")]
        [TestCase("FieldErrorOnRunBareSelf")]
        [TestCase("FieldErrorPageRec")]
        [TestCase("FieldErrorPageBareSelf")]
        [TestCase("FieldErrorPageThisRec")]
        [TestCase("FieldErrorPageRecInPageExtension")]
        [TestCase("FieldErrorPageBareSelfInPageExtension")]
        [TestCase("FieldErrorRequestPageRec")]
        [TestCase("FieldErrorRequestPageBareSelf")]
        [TestCase("FieldErrorRequestPageThisRec")]
        [TestCase("FieldErrorDataItemNamed")]
        [TestCase("FieldErrorDataItemBareSelf")]
        [TestCase("FieldErrorDataItemNamedInReportExtension")]
        [TestCase("FieldErrorDataItemBareSelfInReportExtension")]
        [TestCase("FieldErrorXmlPortElement")]
        [TestCase("FieldErrorNamespaced")]
        public async Task HasDiagnosticForReceiverForm(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "FieldErrorRecSelfInTableExtension",
                    "FieldErrorBareSelfInTableExtension",
                    "FieldErrorPageRecInPageExtension",
                    "FieldErrorPageBareSelfInPageExtension",
                    "FieldErrorDataItemNamedInReportExtension",
                    "FieldErrorDataItemBareSelfInReportExtension"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");
            SkipTestIfVersionIsTooLow(
                [
                    "FieldErrorThisSelf",
                    "FieldErrorThisSelfInTableExtension",
                    "FieldErrorPageThisRec",
                    "FieldErrorRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await LoadFixtureAsync(testCase);

            CreateFixture(null)
                .HasDiagnosticAtAllMarkers(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine);
        }

        [Test]
        [TestCase("UserDefinedFieldErrorBareSelf")]
        [TestCase("UserDefinedFieldErrorThisSelf")]
        // Known limitation: a call without parentheses is not an InvocationExpression node.
        [TestCase("FieldRefFieldErrorWithoutParentheses")]
        public async Task NoDiagnosticForReceiverForm(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["UserDefinedFieldErrorThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await LoadFixtureAsync(testCase);

            CreateFixture(null)
                .NoDiagnosticAtAllMarkers(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine);
        }

        [Test]
        [TestCase("FieldErrorSpacingMissingInvalid")]
        [TestCase("FieldErrorBareSelfInvalid")]
        public async Task HasDiagnosticInDocumentWithErrors(string fixtureName)
        {
            var code = await LoadFixtureAsync(fixtureName);

            CreateFixture(null, throwsWhenInputDocumentContainsError: false)
                .HasDiagnosticAtAllMarkers(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine);
        }

        [Test]
        [TestCase("ControlFlowInteractionSpacing", 4)]
        public async Task ReportsExpectedDiagnosticCount(string fixtureName, int expectedCount)
        {
            var code = await LoadFixtureAsync(fixtureName);
            var fixture = new DiagnosticCountingFixture(_ruleSetPath);

            Assert.That(
                fixture.CountDiagnostics(code, DiagnosticIds.StatementBlocksSeparatedByBlankLine),
                Is.EqualTo(expectedCount));
        }

        [TestCase("FieldErrorSpacingMissing", 2)]
        [TestCase("FieldErrorSpacingMissingInvalid", 1)]
        public async Task ReportsCanonicalScopeLeavingMethodName(string fixtureName, int expectedCount)
        {
            var code = await LoadFixtureAsync(fixtureName);
            var fixture = new DiagnosticCountingFixture(_ruleSetPath);
            var messages = fixture.GetDiagnosticMessages(
                code,
                DiagnosticIds.StatementBlocksSeparatedByBlankLine);

            Assert.That(messages, Has.Length.EqualTo(expectedCount));
            Assert.That(messages, Is.All.Contains("FieldError()"));
        }

        // Fixtures live in either HasDiagnostic/ or NoDiagnostic/ subfolders (repo convention).
        // Since names are unique across both, callers only supply the fixture name and this helper
        // resolves the folder — keeping test signatures free of layout details.
        private async Task<string> LoadFixtureAsync(string fixtureName)
        {
            foreach (var folder in new[] { nameof(HasDiagnostic), nameof(NoDiagnostic) })
            {
                var path = Path.Combine(_testCasePath, folder, $"{fixtureName}.al");

                if (File.Exists(path))
                {
                    return await File.ReadAllTextAsync(path).ConfigureAwait(false);
                }
            }

            throw new FileNotFoundException(
                $"Fixture '{fixtureName}.al' not found in {nameof(HasDiagnostic)}/ or {nameof(NoDiagnostic)}/ under '{_testCasePath}'.");
        }

        private AnalyzerTestFixture CreateFixture(
            string? settingsKey,
            bool throwsWhenInputDocumentContainsError = true) =>
            RoslynFixtureFactory.Create<Analyzers.StatementBlocksSeparatedByBlankLine>(
                new AnalyzerTestFixtureConfig
                {
                    // Physical ruleset enables the disabled-by-default FC0007 rule.
                    RuleSetPath = _ruleSetPath,
                    // Optional alcops.json injected via in-memory file system for config-driven cases.
                    FileSystem = settingsKey is null
                        ? null
                        : new MemoryFileSystem(new Dictionary<string, byte[]>
                        {
                            { "alcops.json", Settings[settingsKey] }
                        }),
                    ThrowsWhenInputDocumentContainsError = throwsWhenInputDocumentContainsError
                });

        private static byte[] Utf8(string s) => System.Text.Encoding.UTF8.GetBytes(s);

        private sealed class DiagnosticCountingFixture(string ruleSetPath) : AnalyzerTestFixture
        {
            protected override string LanguageName => LanguageNames.AL;
            protected override string? RuleSetPath => ruleSetPath;

            protected override DiagnosticAnalyzer CreateAnalyzer() =>
                new Analyzers.StatementBlocksSeparatedByBlankLine();

            public int CountDiagnostics(string markupCode, string diagnosticId)
            {
                return GetDiagnostics(markupCode)
                    .Count(diagnostic => diagnostic.Id == diagnosticId);
            }

            public string[] GetDiagnosticMessages(string markupCode, string diagnosticId)
            {
                return GetDiagnostics(markupCode)
                    .Where(diagnostic => diagnostic.Id == diagnosticId)
                    .Select(diagnostic => diagnostic.GetMessage())
                    .ToArray();
            }

            private ImmutableArray<Diagnostic> GetDiagnostics(string markupCode)
            {
                var markup = new CodeMarkup(markupCode);
                var document = CreateDocumentFromCode(markup.Code);
                var compilation = document.Project
                    .GetCompilationAsync(CancellationToken.None)
                    .AsTask()
                    .GetAwaiter()
                    .GetResult();

                if (compilation is null)
                {
                    return ImmutableArray<Diagnostic>.Empty;
                }

                return compilation
                    .WithAnalyzers(
                        ImmutableArray.Create(CreateAnalyzer()),
                        cancellationToken: CancellationToken.None)
                    .GetAnalyzerDiagnosticsAsync()
                    .GetAwaiter()
                    .GetResult();
            }
        }
    }
}
