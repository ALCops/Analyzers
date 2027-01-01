using ALCops.PlatformCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis.CodeFixes;
using RoslynTestKit;

namespace ALCops.PlatformCop.Test
{
    public class UseValidateForFieldAssignment : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.UseValidateForFieldAssignment _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.UseValidateForFieldAssignment>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(UseValidateForFieldAssignment));
        }

        [Test]
        [TestCase("SimpleAssignment")]
        [TestCase("CompoundAssignment")]
        [TestCase("AfterInit")]
        [TestCase("PrimaryKeyField")]
        [TestCase("OnValidateDifferentFieldOnRec")]
        [TestCase("OnValidateXRecSameField")]
        [TestCase("OnValidateOtherRecordSameField")]
        [TestCase("InherentlyTemporaryTable")]
        [TestCase("InherentlyTemporaryTableTemporaryVariable")]
        [TestCase("ThisFieldAssignment")]
        [TestCase("FieldAssignmentRecSelf")]
        [TestCase("FieldAssignmentRecSelfInTableExtension")]
        [TestCase("FieldAssignmentThisSelfInTableExtension")]
        [TestCase("FieldAssignmentOnRunRec")]
        [TestCase("FieldAssignmentOnRunBareSelf")]
        [TestCase("FieldAssignmentPageRec")]
        [TestCase("FieldAssignmentPageBareSelf")]
        [TestCase("FieldAssignmentPageThisRec")]
        [TestCase("FieldAssignmentPageExtensionRec")]
        [TestCase("FieldAssignmentPageExtensionBareSelf")]
        [TestCase("FieldAssignmentRequestPageRec")]
        [TestCase("FieldAssignmentRequestPageBareSelf")]
        [TestCase("FieldAssignmentRequestPageThisRec")]
        [TestCase("FieldAssignmentXmlPortRequestPageRec")]
        [TestCase("FieldAssignmentReportDataItemNamed")]
        [TestCase("FieldAssignmentReportDataItemBareSelf")]
        [TestCase("FieldAssignmentReportExtensionDataItemNamed")]
        [TestCase("FieldAssignmentReportExtensionDataItemBareSelf")]
        [TestCase("FieldAssignmentXmlPortElementNamed")]
        [TestCase("FieldAssignmentNamespacedNamedVariable")]
        [TestCase("FieldAssignmentArrayElement")]
        [TestCase("FieldAssignmentWithStatement")]
        [TestCase("CompoundAssignmentRecSelf")]
        [TestCase("CompoundAssignmentThisSelf")]
        [TestCase("CompoundAssignmentOnRunRec")]
        [TestCase("CompoundAssignmentPageRec")]
        [TestCase("CompoundAssignmentPageBareSelf")]
        [TestCase("TextIndexAssignmentNamedVariable")]
        [TestCase("TextIndexAssignmentRecSelf")]
        [TestCase("TextIndexAssignmentThisSelf")]
        [TestCase("OnValidateDifferentFieldThisSelf")]
        [TestCase("OnValidateWithStatementSameField")]
        [TestCase("OnValidateLocalVariableNamedRec")]
        [TestCase("PageNamedVariableControlOnValidateRecSameField")]
        [TestCase("PageExtensionSourceTableTemporaryRec")]
        [TestCase("RequestPageSourceTableTemporaryRec")]
        [TestCase("PageExtensionControlAddedAfterObsoleteControl")]
        [TestCase("TextIndexAssignmentPageRec")]
        [TestCase("TextIndexAssignmentPageBareSelf")]
        [TestCase("TextIndexAssignmentOnRunRec")]
        [TestCase("TextIndexAssignmentOnRunBareSelf")]
        [TestCase("TextIndexAssignmentReportDataItemNamed")]
        [TestCase("TextIndexAssignmentReportDataItemBareSelf")]
        [TestCase("TextIndexAssignmentXmlPortElementNamed")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "FieldAssignmentRecSelfInTableExtension",
                    "FieldAssignmentThisSelfInTableExtension",
                    "FieldAssignmentPageExtensionRec",
                    "FieldAssignmentPageExtensionBareSelf",
                    "FieldAssignmentReportExtensionDataItemNamed",
                    "FieldAssignmentReportExtensionDataItemBareSelf",
                    "PageExtensionSourceTableTemporaryRec",
                    "PageExtensionControlAddedAfterObsoleteControl",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "ThisFieldAssignment",
                    "FieldAssignmentThisSelfInTableExtension",
                    "FieldAssignmentPageThisRec",
                    "FieldAssignmentRequestPageThisRec",
                    "CompoundAssignmentThisSelf",
                    "TextIndexAssignmentThisSelf",
                    "OnValidateDifferentFieldThisSelf",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseValidateForFieldAssignment);
        }

        [Test]
        [TestCase("TemporaryVariable")]
        [TestCase("ValidateCall")]
        [TestCase("NonRecordVariable")]
        [TestCase("TableFieldOnValidateSameField")]
        [TestCase("TableExtensionFieldOnBeforeValidateSameField")]
        [TestCase("TableExtensionFieldOnAfterValidateSameField")]
        [TestCase("PageControlOnValidateSameField")]
        [TestCase("PageExtensionControlOnBeforeValidateSameField")]
        [TestCase("PageExtensionControlOnAfterValidateSameField")]
        [TestCase("OnValidateSameFieldThisReference")]
        [TestCase("PageControlOnValidateSameFieldBareReference")]
        [TestCase("CRMTableType")]
        [TestCase("CDSTableType")]
        [TestCase("TableFieldOnValidateSameFieldBareReference")]
        [TestCase("TableFieldOnValidateSameFieldCompoundAssignment")]
        [TestCase("TableFieldOnValidateSameFieldTextIndex")]
        [TestCase("TableExtensionFieldOnBeforeValidateSameFieldBareReference")]
        [TestCase("TableExtensionFieldOnAfterValidateSameFieldBareReference")]
        [TestCase("TableExtensionFieldOnAfterValidateSameFieldThisReference")]
        [TestCase("PageControlOnValidateSameFieldThisRec")]
        [TestCase("PageBareControlOnValidateSameField")]
        [TestCase("PageExtensionControlOnAfterValidateSameFieldBareReference")]
        [TestCase("RequestPageControlOnValidateSameField")]
        [TestCase("CRMTableTypeRecSelf")]
        [TestCase("TemporaryArrayElement")]
        [TestCase("TemporaryPageRec")]
        [TestCase("TemporaryReportDataItem")]
        [TestCase("TemporaryXmlPortElement")]
        [TestCase("NonFieldVariableInTable")]
        [TestCase("ValidateCallBareSelf")]
        [TestCase("ForLoopVariable")]
        [TestCase("ForeachLoopVariable")]
        [TestCase("VarArgumentWrite")]
        [TestCase("FieldAssignmentBareSelf")]
        [TestCase("FieldAssignmentBareSelfInTableExtension")]
        [TestCase("CompoundAssignmentBareSelf")]
        [TestCase("OnValidateDifferentFieldBareSelf")]
        [TestCase("OnAfterValidateDifferentFieldBareSelfInTableExtension")]
        [TestCase("OnValidateAddedFieldDifferentFieldBareSelfInTableExtension")]
        [TestCase("InherentlyTemporaryTableBareSelf")]
        [TestCase("ObsoleteActionTrigger")]
        [TestCase("ObsoleteModifiedActionTrigger")]
        [TestCase("ObsoleteModifiedControlTrigger")]
        [TestCase("ObsoleteModifiedFieldTrigger")]
        [TestCase("ObsoleteFieldTrigger")]
        [TestCase("ObsoletePageControlTrigger")]
        [TestCase("PageExtensionAddedControlOnValidateSameField")]
        [TestCase("PageThisRecControlOnValidateSameField")]
        [TestCase("TextIndexAssignmentBareSelf")]
        [TestCase("OnValidateDifferentFieldTextIndexBareSelf")]
        [TestCase("TextIndexAssignmentBareSelfInTableExtension")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "TableExtensionFieldOnBeforeValidateSameField",
                    "TableExtensionFieldOnAfterValidateSameField",
                    "PageExtensionControlOnBeforeValidateSameField",
                    "PageExtensionControlOnAfterValidateSameField",
                    "TableExtensionFieldOnBeforeValidateSameFieldBareReference",
                    "TableExtensionFieldOnAfterValidateSameFieldBareReference",
                    "TableExtensionFieldOnAfterValidateSameFieldThisReference",
                    "PageExtensionControlOnAfterValidateSameFieldBareReference",
                    "FieldAssignmentBareSelfInTableExtension",
                    "OnAfterValidateDifferentFieldBareSelfInTableExtension",
                    "OnValidateAddedFieldDifferentFieldBareSelfInTableExtension",
                    "ObsoleteModifiedActionTrigger",
                    "ObsoleteModifiedControlTrigger",
                    "ObsoleteModifiedFieldTrigger",
                    "PageExtensionAddedControlOnValidateSameField",
                    "TextIndexAssignmentBareSelfInTableExtension",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "OnValidateSameFieldThisReference",
                    "TableExtensionFieldOnAfterValidateSameFieldThisReference",
                    "PageControlOnValidateSameFieldThisRec",
                    "PageThisRecControlOnValidateSameField",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseValidateForFieldAssignment);
        }

        [Test]
        [TestCase("SimpleAssignment")]
        [TestCase("IfElseNoSemicolon")]
        [TestCase("NestedIfElseInRepeatUntil")]
        [TestCase("RecSelf")]
        [TestCase("ThisSelf")]
        [TestCase("RecSelfInTableExtension")]
        [TestCase("ThisSelfInTableExtension")]
        [TestCase("OnRunRec")]
        [TestCase("OnRunBareSelf")]
        [TestCase("PageRec")]
        [TestCase("PageBareSelf")]
        [TestCase("PageThisRec")]
        [TestCase("PageExtensionBareSelf")]
        [TestCase("RequestPageBareSelf")]
        [TestCase("ReportDataItemNamed")]
        [TestCase("ReportDataItemBareSelf")]
        [TestCase("XmlPortElementNamed")]
        [TestCase("NamespacedNamedVariable")]
        [TestCase("ArrayElement")]
        [TestCase("WithStatement")]
        [TestCase("BareSelfWithoutSemicolon")]
        [TestCase("WithoutSemicolonTrailingComment")]
        [TestCase("SurroundingComments")]
        [TestCase("InnerComments")]
        [TestCase("AssignmentTokenOnNextLine")]
        [TestCase("CommentOnOwnLine")]
        [TestCase("CommentOnOwnLineAtLineStart")]
        [TestCase("NestedWithStatement")]
        [TestCase("WithoutSpaces")]
        [TestCase("InnerLineComment")]
        [TestCase("ValueOnNextLine")]
        [TestCase("BareSelfInActiveIfDirective")]
        [TestCase("BareSelfInPragmaDirective")]
        [TestCase("BareSelfInRegionDirective")]
        [TestCase("BareSelfAfterInactiveIfDirective")]
        [TestCase("RecSelfInActiveIfDirective")]
        [TestCase("RecSelfInPragmaDirective")]
        [TestCase("RecSelfInRegionDirective")]
        [TestCase("RecSelfAfterInactiveIfDirective")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "RecSelfInTableExtension",
                    "ThisSelfInTableExtension",
                    "PageExtensionBareSelf",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                [
                    "ThisSelf",
                    "ThisSelfInTableExtension",
                    "PageThisRec",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            // TestCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the assignment.
            _fixture.HasDiagnosticAtAllMarkers(currentCode, DiagnosticIds.UseValidateForFieldAssignment);

            var fixture = RoslynFixtureFactory.Create<UseValidateForFieldAssignmentCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.UseValidateForFieldAssignment);
        }

        [Test]
        [TestCase("CompoundAssignmentNamedVariable")]
        [TestCase("CompoundAssignmentPageBareSelf")]
        [TestCase("ForeignWithStatement")]
        [TestCase("ForeignNestedWithStatement")]
        [TestCase("LocalVariableNamedValidate")]
        [TestCase("ParameterNamedValidate")]
        [TestCase("GlobalVariableNamedValidate")]
        [TestCase("PageProcedureNamedValidate")]
        [TestCase("TableProcedureNamedValidateBareSelf")]
        [TestCase("TableProcedureNamedValidateRec")]
        [TestCase("TableProcedureNamedValidateNamedVariable")]
        [TestCase("TableExtensionProcedureNamedValidate")]
        [TestCase("DirectiveInsideAssignment")]
        [TestCase("TextIndexAssignmentNamedVariable")]
        [TestCase("TextIndexAssignmentPageBareSelf")]
        public async Task NoFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "TableExtensionProcedureNamedValidate",
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            // NoCodeFix creates the diagnostic at the marker itself, so check first that the rule reports the assignment.
            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseValidateForFieldAssignment);

            var fixture = RoslynFixtureFactory.Create<UseValidateForFieldAssignmentCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.UseValidateForFieldAssignment);
        }

        [Test]
        [TestCase("ReceiverForms")]
        [TestCase("IdenticalStatements")]
        [TestCase("DeclinedAssignmentsUnchanged")]
        public async Task HasFixAll(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ReceiverForms",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<UseValidateForFieldAssignmentCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseValidateForFieldAssignment,
                equivalenceKey: nameof(UseValidateForFieldAssignmentCodeFixProvider),
                scope: FixAllScope.Document);
        }

        [Test]
        [TestCase("ReceiverFormsInTwoDocuments")]
        public async Task HasFixAllInProject(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "ReceiverFormsInTwoDocuments",
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFixAll), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<UseValidateForFieldAssignmentCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestFixAll(
                currentCode,
                expectedCode,
                DiagnosticIds.UseValidateForFieldAssignment,
                equivalenceKey: nameof(UseValidateForFieldAssignmentCodeFixProvider),
                scope: FixAllScope.Project);
        }

        [Test]
        public async Task HasDiagnosticOnReferencedPage(
            [Values("ReferencedPageControlNamedVariable")] string testCase, [Values] bool packaged) =>
            await AssertOnReferencedPage(nameof(HasDiagnostic), testCase, packaged, expected: true).ConfigureAwait(false);

        [Test]
        public async Task NoDiagnosticOnReferencedPage(
            [Values("ReferencedPageControlRecSelf", "ReferencedPageControlBareSelf", "ReferencedPageControlThisRecSelf")] string testCase,
            [Values] bool packaged) =>
            await AssertOnReferencedPage(nameof(NoDiagnostic), testCase, packaged, expected: false).ConfigureAwait(false);

        // The base page lives in another app: a workspace project (syntax of another compilation) or a package (no syntax).
        private async Task AssertOnReferencedPage(string folder, string testCase, bool packaged, bool expected)
        {
            SkipTestIfVersionIsTooLow(
                ["ReferencedPageControlThisRecSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, folder, $"{testCase}.al"))
                .ConfigureAwait(false);

            if (packaged)
            {
                var markup = new CodeMarkup(code);
                var diagnostics = await PackagedDependency.AnalyzeAsync(_analyzer, dependencyCode, markup.Code).ConfigureAwait(false);

                Assert.That(
                    diagnostics.Select(d => (d.Id, d.Location.SourceSpan)),
                    Is.EquivalentTo(expected
                        ? markup.AllLocators.Select(l => (DiagnosticIds.UseValidateForFieldAssignment, l.GetSpan()))
                        : []));
                return;
            }

            var fixture = RoslynFixtureFactory.Create<Analyzers.UseValidateForFieldAssignment>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoException(new CodeMarkup(code).Code);
            if (expected)
                fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.UseValidateForFieldAssignment);
            else
                fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.UseValidateForFieldAssignment);
        }

        [Test]
        [TestCase("ReferencedTableProcedureNamedValidate")]
        [TestCase("ReferencedTableExtensionNamedValidate")]
        public async Task NoFixWithDependencyProject(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["ReferencedTableExtensionNamedValidate"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);
            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoFix), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<UseValidateForFieldAssignmentCodeFixProvider>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer],
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });

            fixture.NoCodeFix(code, DiagnosticDescriptors.UseValidateForFieldAssignment);
        }
    }
}
