using System.Collections.Immutable;
using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class PartialRecordsOnSetupTables : NavCodeAnalysisBase
    {
        private const string MessageTail =
            " The server data cache serves the record to every caller after one full read; a partial read saves nothing and adds a SQL read per distinct field list, or on every repetition when the read is not a primary key lookup.";

        private AnalyzerTestFixture _fixture;
        private AnalyzerTestFixture _errorTolerantFixture;
        private static readonly Analyzers.PartialRecordsOnSetupTables _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.PartialRecordsOnSetupTables>();
            _errorTolerantFixture = RoslynFixtureFactory.Create<Analyzers.PartialRecordsOnSetupTables>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(PartialRecordsOnSetupTables));
        }

        [Test]
        [TestCase("ReferenceBesideBareCallInReportExtensionModify")]
        [TestCase("ReferenceBesideBareDataItemCall")]
        [TestCase("ReferenceCodeGet")]
        [TestCase("ReferenceFindFirstWithoutFilter")]
        [TestCase("ReferenceNameGet")]
        [TestCase("ReferenceOtherVariableLoopedAndPassed")]
        [TestCase("ReferenceSetupNamespaceFindSet")]
        [TestCase("ReferenceThisGlobalLoopedBesideLocal")]
        [TestCase("SingletonAddLoadFields")]
        [TestCase("BareSelfInFieldTrigger")]
        [TestCase("SingletonBareSelf")]
        [TestCase("SingletonBareSelfInTableExtension")]
        [TestCase("SingletonCallInBranchReadAfterwards")]
        [TestCase("SingletonCallInCaseLine")]
        [TestCase("SingletonErrorInOtherBranch")]
        [TestCase("SingletonFind")]
        [TestCase("SingletonFindFirst")]
        [TestCase("SingletonFindLast")]
        [TestCase("SingletonFindSet")]
        [TestCase("SingletonGet")]
        [TestCase("SingletonGetBySystemId")]
        [TestCase("SingletonGetRecordOnceMethod")]
        [TestCase("SingletonGlobalVariable")]
        [TestCase("SingletonImplicitPrimaryKey")]
        [TestCase("SingletonMixedSelfForms")]
        [TestCase("SingletonNextLoop")]
        [TestCase("SingletonOnRunRec")]
        [TestCase("SingletonPageRec")]
        [TestCase("SingletonPassedAsArgument")]
        [TestCase("SingletonRecSelf")]
        [TestCase("SingletonRecSelfInTableExtension")]
        [TestCase("SingletonSetBaseLoadFields")]
        [TestCase("SingletonSeveralReadsAfterOneCall")]
        [TestCase("SingletonThisQualifiedGlobal")]
        [TestCase("SingletonThisSelf")]
        [TestCase("SingletonThisSelfInTableExtension")]
        [TestCase("SingletonTwoCallsBeforeOneRead")]
        [TestCase("SingletonWithoutParentheses")]
        [TestCase("SingletonBareSelfWithoutParentheses")]
        [TestCase("SingletonNamedVariableInDataItem")]
        [TestCase("SingletonOnRunBareSelf")]
        [TestCase("SingletonPageBareSelf")]
        [TestCase("SingletonPageExtensionBareSelf")]
        [TestCase("SingletonPageExtensionRec")]
        [TestCase("SingletonPageThisRec")]
        [TestCase("SingletonReportBodyRec")]
        [TestCase("SingletonRequestPageBareSelf")]
        [TestCase("SingletonRequestPageRec")]
        [TestCase("SingletonRequestPageThisRec")]
        [TestCase("SingletonWithBlockBare")]
        [TestCase("SingletonXmlPortElementNamed")]
        [TestCase("ReferenceBesideEnumOfSameName")]
        [TestCase("ReferenceBesidePagePartOfSameName")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["SingletonThisSelf", "SingletonThisSelfInTableExtension", "SingletonThisQualifiedGlobal", "ReferenceThisGlobalLoopedBesideLocal",
                    "SingletonPageThisRec", "SingletonRequestPageThisRec"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["SingletonBareSelfInTableExtension", "SingletonRecSelfInTableExtension", "SingletonPageExtensionRec", "SingletonPageExtensionBareSelf",
                    "ReferenceBesideBareCallInReportExtensionModify"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsOnSetupTables);
        }

        [Test]
        [TestCase("AutoIncrementInSetupNamespace")]
        [TestCase("CallAndReadInExclusiveBranches")]
        [TestCase("CallAndReadInExclusiveCaseLines")]
        [TestCase("ClearAllBeforeRead")]
        [TestCase("ClearBeforeRead")]
        [TestCase("ClearRecSelfBeforeRead")]
        [TestCase("CountAndIsEmptyAfterCall")]
        [TestCase("ExitBetweenCallAndRead")]
        [TestCase("LoadFieldsThenErrorInBranch")]
        [TestCase("MasterDataTable")]
        [TestCase("NoReadAfterCall")]
        [TestCase("ObsoleteProcedure")]
        [TestCase("ParameterVariable")]
        [TestCase("ParameterlessSetLoadFields")]
        [TestCase("ParameterlessSetLoadFieldsBeforeRead")]
        [TestCase("ReadBeforeCall")]
        [TestCase("ReadInOtherProcedure")]
        [TestCase("ReadOnOtherVariable")]
        [TestCase("RecordRef")]
        [TestCase("ReferenceBareSelf")]
        [TestCase("ReferenceGlobalVariable")]
        [TestCase("ReferenceNextLoop")]
        [TestCase("ReferenceNextLoopBeforeCall")]
        [TestCase("ReferenceOnRunRec")]
        [TestCase("ReferencePassedByValue")]
        [TestCase("ReferencePassedByVar")]
        [TestCase("ReferencePassedInConditionalExpression")]
        [TestCase("ReferencePassedToCopy")]
        [TestCase("ReferencePassedToEvent")]
        [TestCase("ReferencePassedToPageRun")]
        [TestCase("ReferenceRecSelf")]
        [TestCase("ReferenceSetupNamespaceNextLoop")]
        [TestCase("ReferenceThisQualifiedGlobal")]
        [TestCase("ResetBeforeRead")]
        [TestCase("TemporaryRecord")]
        [TestCase("TemporaryTableType")]
        [TestCase("XRecReadAfterRecCall")]
        [TestCase("ArrayElement")]
        [TestCase("ClearXmlPortElementBeforeRead")]
        [TestCase("DataItemBareSelf")]
        [TestCase("DataItemNamed")]
        [TestCase("DataItemReadByPlatform")]
        [TestCase("DataItemThis")]
        [TestCase("ReferenceXmlPortElement")]
        [TestCase("ReportExtensionDataItemNamed")]
        [TestCase("TemporaryXmlPortElement")]
        [TestCase("XmlPortElementReadByPlatform")]
        [TestCase("ReferencePassedInAsExpression")]
        [TestCase("ReferencePassedInIsExpression")]
        [TestCase("ReportExtensionModifiedDataItemBareSelf")]
        [TestCase("ReportExtensionModifiedDataItemNamed")]
        [TestCase("ReferencePassedInQueryColumnReceiver")]
        [TestCase("ReferencePassedInTestPartReceiver")]
        [TestCase("ReferencePassedInTestFilterFieldReceiver")]
        [TestCase("ReferencePassedInTestFilterReceiver")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ReferenceThisQualifiedGlobal", "ReferencePassedInConditionalExpression", "DataItemThis",
                    "ReferencePassedInIsExpression", "ReferencePassedInAsExpression"],
                testCase,
                "14.0",
                "The 'this' keyword and conditional, is and as expressions require runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["ReportExtensionDataItemNamed", "ReportExtensionModifiedDataItemNamed", "ReportExtensionModifiedDataItemBareSelf"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsOnSetupTables);
        }

        [Test]
        [TestCase("ReferencePassedInInvalidExpression")]
        [TestCase("ReferencePassedInInvalidStatement")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _errorTolerantFixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsOnSetupTables);
        }

        [Test]
        [TestCase("Singleton", "Remove 'SetLoadFields' on 'MySetup': the table has a single record.")]
        [TestCase("Reference", "Remove 'AddLoadFields' on 'MyReference': the table is a reference table read one record at a time.")]
        public async Task Message(string testCase, string expectedStart)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(Message), $"{testCase}.al"))
                .ConfigureAwait(false);

            // Also proves that several reads after one call give a single diagnostic.
            Assert.That(
                new MessageFixture().GetMessages(code),
                Is.EqualTo(new[] { expectedStart + MessageTail }));
        }

        [Test]
        [TestCase("AddLoadFields", "AddLoadFields")]
        [TestCase("SetBaseLoadFields", "SetBaseLoadFields")]
        [TestCase("CallBetweenStatements", "SetLoadFields")]
        [TestCase("CallInBlockOfIfStatement", "SetLoadFields")]
        [TestCase("CallInRepeatBody", "SetLoadFields")]
        [TestCase("DirectivesOnNextStatement", "SetLoadFields")]
        [TestCase("ReferenceGet", "SetLoadFields")]
        [TestCase("SingletonGet", "SetLoadFields")]
        [TestCase("BareSelf", "SetLoadFields")]
        [TestCase("OnRunBareSelf", "SetLoadFields")]
        [TestCase("PageBareSelf", "SetLoadFields")]
        [TestCase("RecSelf", "SetLoadFields")]
        [TestCase("ThisSelf", "SetLoadFields")]
        [TestCase("XmlPortElementNamed", "SetLoadFields")]
        [TestCase("BareSelfWithoutParentheses", "SetBaseLoadFields")]
        [TestCase("CommentAbove", "SetLoadFields")]
        [TestCase("BlankLineAndCommentAbove", "SetLoadFields")]
        [TestCase("TrailingComment", "SetLoadFields")]
        [TestCase("CommentAndPragmaAround", "SetLoadFields")]
        [TestCase("AfterStatementOnSameLine", "SetLoadFields")]
        [TestCase("BeforeStatementOnSameLine", "SetLoadFields")]
        [TestCase("BlockCommentBeforeStatement", "SetLoadFields")]
        [TestCase("BlockCommentEndingOnStatementLine", "SetLoadFields")]
        [TestCase("BlockCommentBelowStatement", "SetLoadFields")]
        [TestCase("CommentBeforeNextStatementOnSameLine", "SetLoadFields")]
        [TestCase("TrailingDocumentationComment", "SetLoadFields")]
        [TestCase("TrailingDelimitedDocumentationComment", "SetLoadFields")]
        [TestCase("InConditionalDirective", "SetLoadFields")]
        [TestCase("AfterInactiveConditionalDirective", "SetLoadFields")]
        [TestCase("InPragma", "SetLoadFields")]
        [TestCase("InRegion", "SetLoadFields")]
        public async Task HasFix(string testCase, string removedMethod)
        {
            SkipTestIfVersionIsTooLow(
                ["ThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsOnSetupTablesCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            // TestCodeFix creates the diagnostic itself when the analyzer reports none.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.PartialRecordsOnSetupTables);

            // The id string overload is used only to select the action by title; no descriptor overload does that.
            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticIds.PartialRecordsOnSetupTables, $"ALCops: Remove {removedMethod}");
        }

        [Test]
        [TestCase("ThreeCallsInOneDocument")]
        [TestCase("CommentsAroundTwoCalls")]
        [TestCase("TwoCallsOnSameLine")]
        [TestCase("OnlyRemovableCallsOnLine")]
        public Task HasFixAll(string testCase) => TestFixAllAsync(testCase, FixAllScope.Document);

        [Test]
        [TestCase("TwoDocuments")]
        public Task HasFixAllInProject(string testCase) => TestFixAllAsync(testCase, FixAllScope.Project);

        [Test]
        [TestCase("CallUsedAsCondition")]
        [TestCase("DirectiveInsideStatement")]
        [TestCase("EmbeddedInCaseLine")]
        [TestCase("EmbeddedInElse")]
        [TestCase("EmbeddedInIf")]
        [TestCase("EmbeddedInWhile")]
        public async Task NoFix(string testCase)
        {
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsOnSetupTablesCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsOnSetupTables);
            fixture.NoCodeFix(code, DiagnosticDescriptors.PartialRecordsOnSetupTables);
        }

        private async Task TestFixAllAsync(string testCase, FixAllScope scope)
        {
            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<PartialRecordsOnSetupTablesCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.PartialRecordsOnSetupTables,
                equivalenceKey: nameof(PartialRecordsOnSetupTablesCodeFixProvider),
                scope: scope);
        }

        private sealed class MessageFixture : AnalyzerTestFixture
        {
            protected override string LanguageName => LanguageNames.AL;

            protected override DiagnosticAnalyzer CreateAnalyzer() =>
                new Analyzers.PartialRecordsOnSetupTables();

            public string[] GetMessages(string code) =>
                CreateDocumentFromCode(code).Project
                    .GetCompilationAsync(CancellationToken.None).AsTask().GetAwaiter().GetResult()!
                    .WithAnalyzers(ImmutableArray.Create(CreateAnalyzer()), cancellationToken: CancellationToken.None)
                    .GetAnalyzerDiagnosticsAsync().GetAwaiter().GetResult()
                    .Select(diagnostic => diagnostic.GetMessage())
                    .ToArray();
        }
    }
}
