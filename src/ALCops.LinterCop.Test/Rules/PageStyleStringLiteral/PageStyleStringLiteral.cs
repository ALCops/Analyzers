using RoslynTestKit;

namespace ALCops.LinterCop.Test
{
    public class PageStyleStringLiteral : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.PageStyleStringLiteral>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(PageStyleStringLiteral));
        }

        [Test]
        [TestCase("ArrayElementAssignment")]
        [TestCase("CaseLineStatement")]
        [TestCase("CompoundAssignmentToVariable")]
        [TestCase("ExitStatement")]
        [TestCase("GlobalVariableWriteThisSelf")]
        [TestCase("Label")]
        [TestCase("Page")]
        [TestCase("ReportLabelLocked")]
        [TestCase("SetterCallPropertySyntaxBareSelf")]
        [TestCase("SetterCallPropertySyntaxNamedVariable")]
        [TestCase("SetterCallPropertySyntaxThisSelf")]
        [TestCase("TernaryAssignment")]
        [TestCase("TernaryConditionComparison")]
        public async Task HasDiagnostic(string testCase)
        {
            RequireMinimumVersion("14.0", "No support for PageStyle datatype in versions below 14.0.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.PageStyleStringLiteral);
        }

        [Test]
        [TestCase("AssignToStyleExpr")]
        [TestCase("AssignToTableField")]
        [TestCase("AssignToTableFieldLocal")]
        [TestCase("AssignToTableFieldRec")]
        [TestCase("AttributeArgument")]
        [TestCase("CaseLabel")]
        [TestCase("ComparisonNestedTernary")]
        [TestCase("ComparisonOperators")]
        [TestCase("ComparisonTernaryOperand")]
        [TestCase("Enum")]
        [TestCase("IfStatement")]
        [TestCase("Label")]
        [TestCase("LockedLabelComment")]
        [TestCase("LockedLabelLowercase")]
        [TestCase("LockedLabelUppercase")]
        [TestCase("MethodArgument")]
        [TestCase("MethodArgumentBareSelf")]
        [TestCase("MethodArgumentInTableExtension")]
        [TestCase("MethodArgumentNamespaced")]
        [TestCase("MethodArgumentOnRunBareSelf")]
        [TestCase("MethodArgumentOnRunRec")]
        [TestCase("MethodArgumentPageBareSelf")]
        [TestCase("MethodArgumentPageExtensionRec")]
        [TestCase("MethodArgumentPageRec")]
        [TestCase("MethodArgumentPageThisRec")]
        [TestCase("MethodArgumentRecSelf")]
        [TestCase("MethodArgumentReportDataItem")]
        [TestCase("MethodArgumentRequestPageRec")]
        [TestCase("MethodArgumentThisSelf")]
        [TestCase("MethodArgumentXmlportElement")]
        [TestCase("MethodArgumentXmlportRequestPageRec")]
        [TestCase("Page")]
        [TestCase("PropertyValue")]
        [TestCase("RecordMethodInvocation")]
        [TestCase("ReportLabelMultilanguage")]
        [TestCase("ReportLabelUnlocked")]
        [TestCase("SetRangeArgumentBareSelf")]
        [TestCase("SetRangeArgumentThisSelf")]
        [TestCase("TableExtensionFieldWriteBareSelf")]
        [TestCase("TableExtensionFieldWriteNamedVariable")]
        [TestCase("TableExtensionFieldWriteOnRunRec")]
        [TestCase("TableExtensionFieldWritePageRec")]
        [TestCase("TableExtensionFieldWriteRecSelf")]
        [TestCase("TableExtensionFieldWriteReportDataItem")]
        [TestCase("TableExtensionFieldWriteXmlportElement")]
        [TestCase("TableFieldCaptions")]
        [TestCase("TableFieldCompoundAssignmentBareSelf")]
        [TestCase("TableFieldCompoundAssignmentInTableExtension")]
        [TestCase("TableFieldCompoundAssignmentNamedVariable")]
        [TestCase("TableFieldCompoundAssignmentNamespaced")]
        [TestCase("TableFieldCompoundAssignmentOnRun")]
        [TestCase("TableFieldCompoundAssignmentPage")]
        [TestCase("TableFieldCompoundAssignmentPageExtension")]
        [TestCase("TableFieldCompoundAssignmentRecSelf")]
        [TestCase("TableFieldCompoundAssignmentReportDataItem")]
        [TestCase("TableFieldCompoundAssignmentThisSelf")]
        [TestCase("TableFieldWriteBareSelf")]
        [TestCase("TableFieldWriteBareSelfInTableExtension")]
        [TestCase("TableFieldWriteNamespaced")]
        [TestCase("TableFieldWriteOnRunBareSelf")]
        [TestCase("TableFieldWriteOnRunRec")]
        [TestCase("TableFieldWritePageBareSelf")]
        [TestCase("TableFieldWritePageExtensionRec")]
        [TestCase("TableFieldWritePageThisRec")]
        [TestCase("TableFieldWriteRecSelf")]
        [TestCase("TableFieldWriteRecSelfInTableExtension")]
        [TestCase("TableFieldWriteReportDataItem")]
        [TestCase("TableFieldWriteReportExtension")]
        [TestCase("TableFieldWriteRequestPageRec")]
        [TestCase("TableFieldWriteThisSelf")]
        [TestCase("TableFieldWriteThisSelfInTableExtension")]
        [TestCase("TableFieldWriteXmlportElement")]
        [TestCase("TableFieldWriteXmlportRequestPageRec")]
        [TestCase("TextConst")]
        public async Task NoDiagnostic(string testCase)
        {
            RequireMinimumVersion("14.0", "No support for PageStyle datatype in versions below 14.0.");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.PageStyleStringLiteral);
        }
    }
}