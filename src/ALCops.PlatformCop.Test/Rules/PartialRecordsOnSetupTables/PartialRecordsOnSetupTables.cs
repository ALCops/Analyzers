using System.Collections.Immutable;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class PartialRecordsOnSetupTables : NavCodeAnalysisBase
    {
        private const string MessageTail =
            " The server data cache serves the record to every caller after one full read; partial records only add a SQL read per distinct field list.";

        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.PartialRecordsOnSetupTables>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(PartialRecordsOnSetupTables));
        }

        [Test]
        [TestCase("ReferenceCodeGet")]
        [TestCase("ReferenceFindFirstWithoutFilter")]
        [TestCase("ReferenceNameGet")]
        [TestCase("ReferenceOnRunRec")]
        [TestCase("ReferenceOtherVariableLoopedAndPassed")]
        [TestCase("ReferenceSetupNamespaceFindSet")]
        [TestCase("ReferenceThisGlobalLoopedBesideLocal")]
        [TestCase("SingletonAddLoadFields")]
        [TestCase("SingletonBareSelf")]
        [TestCase("SingletonBareSelfInTableExtension")]
        [TestCase("SingletonCallInBranchReadAfterwards")]
        [TestCase("SingletonCallInCaseLine")]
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
        [TestCase("SingletonTwoCallsBeforeOneRead")]
        [TestCase("SingletonWithoutParentheses")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["SingletonThisSelf", "SingletonThisQualifiedGlobal", "ReferenceThisGlobalLoopedBesideLocal"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["SingletonBareSelfInTableExtension", "SingletonRecSelfInTableExtension"],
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
        [TestCase("ClearBeforeRead")]
        [TestCase("CountAndIsEmptyAfterCall")]
        [TestCase("ExitBetweenCallAndRead")]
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
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ReferenceThisQualifiedGlobal", "ReferencePassedInConditionalExpression"],
                testCase,
                "14.0",
                "The 'this' keyword and conditional expressions require runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PartialRecordsOnSetupTables);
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
