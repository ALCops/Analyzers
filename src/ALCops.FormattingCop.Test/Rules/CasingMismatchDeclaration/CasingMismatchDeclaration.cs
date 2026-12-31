using System.Text;
using ALCops.FormattingCop.CodeFixes;
using Microsoft.Dynamics.Nav.CodeAnalysis;
using RoslynTestKit;

namespace ALCops.FormattingCop.Test
{
    public class CasingMismatchDeclaration : NavCodeAnalysisBase
    {
        private AnalyzerTestFixture _fixture;
        private static readonly Analyzers.CasingMismatchIdentifier _analyzer = new();
        private string _testCasePath;

        [SetUp]
        public void Setup()
        {
            _fixture = RoslynFixtureFactory.Create<Analyzers.CasingMismatchIdentifier>();

            _testCasePath = Path.Combine(
                Directory.GetParent(
                    Environment.CurrentDirectory)!.Parent!.Parent!.FullName,
                    "Rules", nameof(CasingMismatchDeclaration));
        }

        [Test]
        [TestCase("CodeunitNamedAfterEnum")]
        [TestCase("ControlAddIn")]
        [TestCase("ControlAddInDataType")]
        [TestCase("ControlAddInEventNamedAfterEnum")]
        [TestCase("DataType")]
        [TestCase("EnumDataType")]
        [TestCase("FieldGroup")]
        [TestCase("LabelDataType")]
        [TestCase("LabelProperties")]
        [TestCase("LengthDataType")]
        [TestCase("MemberAccessField")]
        [TestCase("OptionDataType")]
        [TestCase("PageCustomization")]
        [TestCase("Property")]
        [TestCase("TextConstDataType")]
        [TestCase("TestType")]
        [TestCase("TriggerDeclaration")]
        [TestCase("ObjectTypeOptionAccess")]
        [TestCase("CrossScopeIdentifierGrouping")]
        [TestCase("GlobalVarAndParam")]
        [TestCase("GlobalVarAndParamThisPrefix")]
        [TestCase("GlobalVarAndReturnValue")]
        [TestCase("GlobalVarAndLocalVar")]
        [TestCase("UserControlNamedAfterEnum")]
        [TestCase("XmlPortDataType")]
        [TestCase("XmlPortObjectAccess")]
        [TestCase("GenericDataType")]
        [TestCase("SubtypedObjectReference")]
        [TestCase("NamespacedObjectReference")]
        [TestCase("NamespacedEnumDataType")]
        [TestCase("NamespacedEnumDataTypeMultiPart")]
        [TestCase("NamespacedImplements")]
        [TestCase("NamespacedUserControl")]
        [TestCase("NamespacedPropertyObjectReference")]
        [TestCase("NamespacedTableRelationField")]
        [TestCase("NamespacedCalcFormulaReference")]
        [TestCase("RepeatedQualifiedName")]
        [TestCase("QualifiedNameRoleCollision")]
        [TestCase("QualifiedNameAfterNamespacedEnumReference")]
        [TestCase("QualifiedNameToTableExtensionField")]
        [TestCase("SetterCallPropertySyntax")]
        [TestCase("SetterCallPropertySyntaxNamedReceiver")]
        [TestCase("SetterCallPropertySyntaxThis")]
        [TestCase("VariableNamedContinueReference")]
        [TestCase("VariableNamedContinueDeclaredLowercase")]
        [TestCase("ContinueStatement")]
        [TestCase("ContinueVariableAndStatementInDifferentScopes")]
        [TestCase("KeywordNamedMembers")]
        [TestCase("BuiltInClassReceiver")]
        [TestCase("RecOnPage")]
        [TestCase("RecInTableTrigger")]
        [TestCase("RecInTableNoCodeunit")]
        [TestCase("RecParameter")]
        [TestCase("GlobalVariableNamedAfterEnum")]
        [TestCase("LocalVariableNamedAfterEnum")]
        [TestCase("ParameterNamedAfterEnum")]
        [TestCase("UsedLocalVariableNamedAfterEnum")]
        [TestCase("UsedParameterNamedAfterEnum")]
        [TestCase("PageFieldNamedAfterEnum")]
        [TestCase("ImplementsNamedAfterInterface")]
        [TestCase("EventSubscriberSameEventNameDifferentCasing")]
        [TestCase("ExtendsNamedAfterTable")]
        [TestCase("IncludedPermissionSets")]
        [TestCase("EnumExtensionTarget")]
        [TestCase("PropertyValueNamedAfterOtherObjectKind")]
        [TestCase("RunObjectNamedAfterOtherObjectKind")]
        [TestCase("TableNoNamedAfterVariable")]
        [TestCase("TableRelationNamedAfterVariable")]
        [TestCase("PagePartNamedAfterTarget")]
        [TestCase("XmlPortTableElementNamedAfterTable")]
        [TestCase("EventSubscriberElementNamedAfterVariable")]
        [TestCase("PermissionNamedAfterOtherObjectKind")]
        [TestCase("TableRelationFilterFieldNamedAfterTable")]
        [TestCase("TableRelationFilterFieldNamedAfterLinkedField")]
        [TestCase("SubPageLinkFieldsOfDifferentTables")]
        [TestCase("QueryLinkFieldsOfDifferentTables")]
        [TestCase("OptionAccessObjectName")]
        [TestCase("OptionAccessFilterObjectNamedAfterTable")]
        [TestCase("OptionAccessKeywordNamedAfterTable")]
        [TestCase("OptionAccessLeftSideOfDifferentTables")]
        [TestCase("OptionAccessNamespacedObjectName")]
        [TestCase("OptionAccessEnumValue")]
        [TestCase("OptionAccessFieldValue")]
        [TestCase("OptionAccessAttributeArgument")]
        [TestCase("OptionAccessProperty")]
        [TestCase("OptionAccessSystemOption")]
        [TestCase("OptionAccessSameTextDifferentMeaning")]
        [TestCase("OptionAccessVariableAttribute")]
        [TestCase("OptionAccessVariableNamedAfterKeyword")]
        [TestCase("OptionAccessEnumMethodWithoutParentheses")]
        [TestCase("OptionAccessEnumExtensionValue")]
        [TestCase("OptionAccessValueMethodWithoutParentheses")]
        [TestCase("OptionAccessValueMethodName")]
        [TestCase("OptionAccessFieldValueOnRunRec")]
        [TestCase("OptionAccessFieldValueThisSelf")]
        [TestCase("OptionAccessFieldValueInTableExtension")]
        [TestCase("ExtendsInterface")]
        [TestCase("NamespacedExtendsInterface")]
        [TestCase("NamespacedExtendsInterfaceAcrossLines")]
        [TestCase("NamespacedExtendsInterfaceQuotedPart")]
        [TestCase("ExtendsQuotedInterface")]
        [TestCase("ExtendsMultipleInterfaces")]
        [TestCase("NamespacedExtendsTableExtension")]
        [TestCase("NamespacedExtendsPageExtension")]
        [TestCase("NamespacedExtendsReportExtension")]
        [TestCase("NamespacedExtendsEnumExtension")]
        [TestCase("NamespacedExtendsPermissionSetExtension")]
        [TestCase("NamespacedTableData")]
        [TestCase("NamespacedIncludedPermissionSets")]
        [TestCase("NamespacedRunObject")]
        [TestCase("NamespacedXmlPortTableElement")]
        [TestCase("NamespacedQueryDataItem")]
        [TestCase("NamespacedCalcFormulaCount")]
        [TestCase("MemberAccessFieldsOfDifferentTables")]
        [TestCase("MemberAccessFieldsOfDifferentTablesOnPage")]
        [TestCase("MemberAccessFieldsOfDifferentTablesThisSelf")]
        [TestCase("MemberAccessFieldsOfDifferentTablesOnRunRec")]
        [TestCase("MemberAccessFieldsOfDifferentTablesInTableExtension")]
        [TestCase("NamespacedMemberAccessFieldsOfDifferentTables")]
        [TestCase("PageFieldNamedAfterExpression")]
        [TestCase("ReportDataItemsFieldListsOfDifferentTables")]
        [TestCase("XmlPortTableElementsFieldListsOfDifferentTables")]
        [TestCase("ReportColumnExpressionsOfDifferentTables")]
        [TestCase("ReportColumnExpressionsInNestedDataItems")]
        [TestCase("PageActionNamedAfterFieldExpression")]
        [TestCase("ActionRefTarget")]
        [TestCase("PageExtensionAnchors")]
        [TestCase("ReportExtensionBlocksOfDifferentTables")]
        [TestCase("PageViewNamedAfterFieldExpression")]
        [TestCase("XmlPortElementNamedAfterRequestPageExpression")]
        [TestCase("UserProcedureNamedVariable")]
        [TestCase("UserProcedureNamespaced")]
        [TestCase("UserProcedureRecSelf")]
        [TestCase("UserProcedureBareSelf")]
        [TestCase("UserProcedureThisSelf")]
        [TestCase("UserProcedureRecSelfInTableExtension")]
        [TestCase("UserProcedureBareSelfInTableExtension")]
        [TestCase("UserProcedureThisSelfInTableExtension")]
        [TestCase("UserProcedureOnRunRec")]
        [TestCase("UserProcedureOnRunBare")]
        [TestCase("UserProcedurePageRec")]
        [TestCase("UserProcedurePageBare")]
        [TestCase("UserProcedurePageThisRec")]
        [TestCase("UserProcedurePageExtensionRec")]
        [TestCase("UserProcedurePageExtensionBare")]
        [TestCase("UserProcedureRequestPageRec")]
        [TestCase("UserProcedureRequestPageBare")]
        [TestCase("UserProcedureRequestPageThisRec")]
        [TestCase("UserProcedureDataItemNamed")]
        [TestCase("UserProcedureDataItemBare")]
        [TestCase("UserProcedureXmlPortElement")]
        [TestCase("FieldAccessBareSelf")]
        [TestCase("FieldAccessBareSelfInTableExtension")]
        [TestCase("FieldAccessThisSelfInTableExtension")]
        [TestCase("FieldAccessOnRunBare")]
        [TestCase("FieldAccessPageRec")]
        [TestCase("FieldAccessPageBare")]
        [TestCase("FieldAccessPageThisRec")]
        [TestCase("FieldAccessPageExtensionRec")]
        [TestCase("FieldAccessPageExtensionBare")]
        [TestCase("FieldAccessRequestPageRec")]
        [TestCase("FieldAccessRequestPageBare")]
        [TestCase("FieldAccessRequestPageThisRec")]
        [TestCase("FieldAccessDataItemNamed")]
        [TestCase("FieldAccessDataItemBare")]
        [TestCase("FieldAccessXmlPortElement")]
        [TestCase("UserProcedurePropertySyntaxRecSelf")]
        [TestCase("IdentifierAfterNot")]
        [TestCase("PagePropertyAfterNot")]
        public async Task HasDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "UserProcedureThisSelf",
                    "UserProcedureThisSelfInTableExtension",
                    "UserProcedurePageThisRec",
                    "UserProcedureRequestPageThisRec",
                    "FieldAccessThisSelfInTableExtension",
                    "FieldAccessPageThisRec",
                    "FieldAccessRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "UserProcedureRecSelfInTableExtension",
                    "UserProcedureBareSelfInTableExtension",
                    "UserProcedureThisSelfInTableExtension",
                    "UserProcedurePageExtensionRec",
                    "UserProcedurePageExtensionBare",
                    "FieldAccessBareSelfInTableExtension",
                    "FieldAccessThisSelfInTableExtension",
                    "FieldAccessPageExtensionRec",
                    "FieldAccessPageExtensionBare"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["ExtendsInterface", "NamespacedExtendsInterface", "NamespacedExtendsInterfaceAcrossLines", "NamespacedExtendsInterfaceQuotedPart", "ExtendsQuotedInterface", "ExtendsMultipleInterfaces"],
                testCase,
                "14.0",
                "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["MemberAccessFieldsOfDifferentTablesThisSelf", "OptionAccessFieldValueThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["OptionAccessFilterObjectNamedAfterTable"],
                testCase,
                "15.0",
                "On versions 13.0 to 14.x, GetSymbolInfo resolves a qualified name in a CalcFormula to a table of that name");

            SkipTestIfVersionIsTooLow(
                ["OptionAccessValueMethodName"],
                testCase,
                "16.0",
                "The binder ignores a method without parentheses after an enum value before version 16.0");

            SkipTestIfVersionIsTooLow(
                ["TableRelationFilterFieldNamedAfterTable"],
                testCase,
                "14.0",
                "On version 13.x, GetSymbolInfo resolves a TableRelation filter field to a table of the same name");

            SkipTestIfVersionIsTooLow(
                ["Property", "DataType", "TriggerDeclaration"],
                testCase,
                "14.0"
            );

            SkipTestIfVersionIsTooLow(
                ["TestType"],
                testCase,
                "16.0"
            );

            SkipTestIfVersionIsTooLow(
                ["GlobalVarAndParamThisPrefix"],
                testCase,
                "14.0"
            );

            SkipTestIfVersionIsTooLow(
                ["SetterCallPropertySyntaxThis"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["GenericDataType", "SubtypedObjectReference"],
                testCase,
                "14.0",
                "No support for Interface as a generic type argument before version 14.0");

            SkipTestIfVersionIsTooLow(
                ["PageCustomization"],
                testCase,
                "13.0",
                "No support for pagecustomizations when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["EnumExtensionTarget", "ExtendsNamedAfterTable", "NamespacedExtendsTableExtension", "NamespacedExtendsPageExtension", "NamespacedExtendsReportExtension", "NamespacedExtendsEnumExtension", "NamespacedExtendsPermissionSetExtension", "MemberAccessFieldsOfDifferentTablesInTableExtension", "OptionAccessEnumExtensionValue", "OptionAccessFieldValueInTableExtension", "PageExtensionAnchors", "QualifiedNameToTableExtensionField", "ReportExtensionBlocksOfDifferentTables"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["ContinueStatement", "ContinueVariableAndStatementInDifferentScopes"],
                testCase,
                "15.0",
                "The continue statement requires runtime version 15.0 (BC 2025 wave 1).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("AccessByPermission")]
        [TestCase("CodeunitNamedAfterTableNo")]
        [TestCase("ControlAddIn")]
        [TestCase("ControlAddInEventNamedAfterEnum")]
        [TestCase("ControlAddInNamedAfterEnum")]
        [TestCase("DataType")]
        [TestCase("EnumDataType")]
        [TestCase("EnumReferenceNamedAfterControlAddIn")]
        [TestCase("FieldGroup")]
        [TestCase("IdentifierNameSyntaxGrouping")]
        [TestCase("ImplementedInterfaceNamedAfterControlAddIn")]
        [TestCase("ImplementationNamedAfterInterface")]
        [TestCase("LabelDataType")]
        [TestCase("LabelProperties")]
        [TestCase("LengthDataType")]
        [TestCase("MemberAccessField")]
        [TestCase("OptionDataType")]
        [TestCase("PageCustomization")]
        [TestCase("Property")]
        [TestCase("QualifiedNameToTableExtensionField")]
        [TestCase("QualifiedEnumReferenceNamedAfterControlAddIn")]
        [TestCase("TextConstDataType")]
        [TestCase("TestType")]
        [TestCase("TriggerDeclaration")]
        [TestCase("UserControlNamedAfterEnum")]
        [TestCase("VariableNamedAfterKeyword")]
        [TestCase("ObjectTypeOptionAccess")]
        [TestCase("DeeplyNestedExpression")]
        [TestCase("CrossScopeIdentifierGrouping")]
        [TestCase("CrossScopeQualifiedNameGrouping")]
        [TestCase("GlobalVarAndParam")]
        [TestCase("GlobalVarAndParamThisPrefix")]
        [TestCase("GlobalVarAndReturnValue")]
        [TestCase("GlobalVarAndLocalVar")]
        [TestCase("XmlPortDataType")]
        [TestCase("XmlPortObjectAccess")]
        [TestCase("GenericDataType")]
        [TestCase("SubtypedObjectReference")]
        [TestCase("NamespacedObjectReference")]
        [TestCase("NamespacedQualifiedReferences")]
        [TestCase("NamespacedEnumDataTypeMultiPart")]
        [TestCase("QualifiedNameRoleCollision")]
        [TestCase("QualifiedNameRoleCollisionCalcFormula")]
        [TestCase("SetterCallPropertySyntax")]
        [TestCase("VariableNamedContinueDeclaredLowercase")]
        [TestCase("ContinueStatement")]
        [TestCase("ContinueVariableAndStatementInDifferentScopes")]
        [TestCase("KeywordNamedMembers")]
        [TestCase("BuiltInClassReceiver")]
        [TestCase("RecOnPage")]
        [TestCase("RecInTableTrigger")]
        [TestCase("RecInTableNoCodeunit")]
        [TestCase("RecParameter")]
        [TestCase("GlobalVariableNamedAfterEnum")]
        [TestCase("LocalVariableNamedAfterEnum")]
        [TestCase("ParameterNamedAfterEnum")]
        [TestCase("UsedLocalVariableNamedAfterEnum")]
        [TestCase("UsedParameterNamedAfterEnum")]
        [TestCase("PageFieldNamedAfterEnum")]
        [TestCase("ImplementsNamedAfterInterface")]
        [TestCase("ExtendsNamedAfterTable")]
        [TestCase("EventSubscriberSameEventNameDifferentCasing")]
        [TestCase("PropertyValueNamedAfterOtherObjectKind")]
        [TestCase("RunObjectNamedAfterOtherObjectKind")]
        [TestCase("TableNoNamedAfterVariable")]
        [TestCase("TableRelationNamedAfterVariable")]
        [TestCase("PagePartNamedAfterTarget")]
        [TestCase("XmlPortTableElementNamedAfterTable")]
        [TestCase("EventSubscriberElementNamedAfterVariable")]
        [TestCase("PermissionNamedAfterOtherObjectKind")]
        [TestCase("PageNamedAfterFieldExpression")]
        [TestCase("TableRelationFilterFieldNamedAfterTable")]
        [TestCase("CalcFormulaFilterNamedAfterTable")]
        [TestCase("TableRelationFilterFieldsOfDifferentTables")]
        [TestCase("TableRelationFilterFieldNamedAfterLinkedField")]
        [TestCase("SubPageLinkFieldsOfDifferentTables")]
        [TestCase("QueryLinkFieldsOfDifferentTables")]
        [TestCase("OptionAccessObjectName")]
        [TestCase("OptionAccessLeftSideNamedAfterField")]
        [TestCase("OptionAccessFilterObjectNamedAfterTable")]
        [TestCase("OptionAccessKeywordNamedAfterTable")]
        [TestCase("OptionAccessLeftSideOfDifferentTables")]
        [TestCase("OptionAccessNamespacedObjectName")]
        [TestCase("OptionAccessEnumValue")]
        [TestCase("OptionAccessFieldValue")]
        [TestCase("OptionAccessAttributeArgument")]
        [TestCase("OptionAccessProperty")]
        [TestCase("OptionAccessSystemOption")]
        [TestCase("OptionAccessSameTextDifferentMeaning")]
        [TestCase("OptionAccessVariableAttribute")]
        [TestCase("OptionAccessVariableNamedAfterKeyword")]
        [TestCase("OptionAccessEnumMethodWithoutParentheses")]
        [TestCase("OptionAccessEnumExtensionValue")]
        [TestCase("OptionAccessValueMethodWithoutParentheses")]
        [TestCase("OptionAccessValueMethodName")]
        [TestCase("OptionAccessFieldValueOnRunRec")]
        [TestCase("OptionAccessFieldValueThisSelf")]
        [TestCase("OptionAccessFieldValueInTableExtension")]
        [TestCase("OptionAccessAttributeNamedAfterParameter")]
        [TestCase("ExtendsInterface")]
        [TestCase("MemberAccessFieldsOfDifferentTables")]
        [TestCase("MemberAccessFieldsOfDifferentTablesOnPage")]
        [TestCase("MemberAccessFieldsOfDifferentTablesThisSelf")]
        [TestCase("MemberAccessFieldsOfDifferentTablesOnRunRec")]
        [TestCase("MemberAccessFieldsOfDifferentTablesInTableExtension")]
        [TestCase("NamespacedMemberAccessFieldsOfDifferentTables")]
        [TestCase("PageFieldNamedAfterExpression")]
        [TestCase("ReportDataItemsFieldListsOfDifferentTables")]
        [TestCase("XmlPortTableElementsFieldListsOfDifferentTables")]
        [TestCase("ReportColumnExpressionsOfDifferentTables")]
        [TestCase("ReportColumnExpressionsInNestedDataItems")]
        [TestCase("XmlPortElementNamedAfterFieldExpression")]
        [TestCase("ReportExtensionBlocksOfDifferentTables")]
        [TestCase("XmlPortElementNamedAfterRequestPageExpression")]
        [TestCase("UserProcedureNamedVariable")]
        [TestCase("UserProcedureNamespaced")]
        [TestCase("UserProcedureRecSelf")]
        [TestCase("UserProcedureBareSelf")]
        [TestCase("UserProcedureThisSelf")]
        [TestCase("UserProcedureRecSelfInTableExtension")]
        [TestCase("UserProcedureBareSelfInTableExtension")]
        [TestCase("UserProcedureThisSelfInTableExtension")]
        [TestCase("UserProcedureOnRunRec")]
        [TestCase("UserProcedureOnRunBare")]
        [TestCase("UserProcedurePageRec")]
        [TestCase("UserProcedurePageBare")]
        [TestCase("UserProcedurePageThisRec")]
        [TestCase("UserProcedurePageExtensionRec")]
        [TestCase("UserProcedurePageExtensionBare")]
        [TestCase("UserProcedureRequestPageRec")]
        [TestCase("UserProcedureRequestPageBare")]
        [TestCase("UserProcedureRequestPageThisRec")]
        [TestCase("UserProcedureDataItemNamed")]
        [TestCase("UserProcedureDataItemBare")]
        [TestCase("UserProcedureXmlPortElement")]
        [TestCase("FieldAccessBareSelf")]
        [TestCase("FieldAccessBareSelfInTableExtension")]
        [TestCase("FieldAccessThisSelfInTableExtension")]
        [TestCase("FieldAccessOnRunBare")]
        [TestCase("FieldAccessPageRec")]
        [TestCase("FieldAccessPageBare")]
        [TestCase("FieldAccessPageThisRec")]
        [TestCase("FieldAccessPageExtensionRec")]
        [TestCase("FieldAccessPageExtensionBare")]
        [TestCase("FieldAccessRequestPageRec")]
        [TestCase("FieldAccessRequestPageBare")]
        [TestCase("FieldAccessRequestPageThisRec")]
        [TestCase("FieldAccessDataItemNamed")]
        [TestCase("FieldAccessDataItemBare")]
        [TestCase("FieldAccessXmlPortElement")]
        [TestCase("UserProcedurePropertySyntaxRecSelf")]
        [TestCase("IdentifierAfterNot")]
        [TestCase("PagePropertyAfterNot")]
        public async Task NoDiagnostic(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                [
                    "UserProcedureThisSelf",
                    "UserProcedureThisSelfInTableExtension",
                    "UserProcedurePageThisRec",
                    "UserProcedureRequestPageThisRec",
                    "FieldAccessThisSelfInTableExtension",
                    "FieldAccessPageThisRec",
                    "FieldAccessRequestPageThisRec"
                ],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                [
                    "UserProcedureRecSelfInTableExtension",
                    "UserProcedureBareSelfInTableExtension",
                    "UserProcedureThisSelfInTableExtension",
                    "UserProcedurePageExtensionRec",
                    "UserProcedurePageExtensionBare",
                    "FieldAccessBareSelfInTableExtension",
                    "FieldAccessThisSelfInTableExtension",
                    "FieldAccessPageExtensionRec",
                    "FieldAccessPageExtensionBare"
                ],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["ExtendsInterface"],
                testCase,
                "14.0",
                "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["MemberAccessFieldsOfDifferentTablesThisSelf", "OptionAccessFieldValueThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["Property", "DataType", "TriggerDeclaration", "TestType"],
                testCase,
                "14.0"
            );

            SkipTestIfVersionIsTooLow(
                ["TestType"],
                testCase,
                "16.0"
            );

            SkipTestIfVersionIsTooLow(
                ["GlobalVarAndParamThisPrefix"],
                testCase,
                "14.0"
            );

            SkipTestIfVersionIsTooLow(
                ["GenericDataType", "SubtypedObjectReference"],
                testCase,
                "14.0",
                "No support for Interface as a generic type argument before version 14.0");

            SkipTestIfVersionIsTooLow(
                ["PageCustomization"],
                testCase,
                "13.0",
                "No support for pagecustomizations when target itself is already declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["ExtendsNamedAfterTable", "MemberAccessFieldsOfDifferentTablesInTableExtension", "OptionAccessEnumExtensionValue", "OptionAccessFieldValueInTableExtension", "QualifiedNameToTableExtensionField", "ReportExtensionBlocksOfDifferentTables"],
                testCase,
                "13.0",
                "No support for extensions when the target itself is declared in the same module");

            SkipTestIfVersionIsTooLow(
                ["QualifiedNameRoleCollisionCalcFormula"],
                testCase,
                "15.0",
                "On versions 13.0 to 14.x, GetSymbolInfo resolves a CalcFormula field reference to a table of the same qualified name");

            SkipTestIfVersionIsTooLow(
                ["ContinueStatement", "ContinueVariableAndStatementInDifferentScopes"],
                testCase,
                "15.0",
                "The continue statement requires runtime version 15.0 (BC 2025 wave 1).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            _fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("ExtendsSameNamedInterfaces")]
        [TestCase("ExtendsQualifiedNextToAmbiguousName")]
        public async Task HasDiagnosticWithDependencyProject(string testCase)
        {
            RequireMinimumVersion("14.0", "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = await CreateFixtureWithDependencyProject(testCase).ConfigureAwait(false);

            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("PageAnalysisViewNamedAfterFieldExpression")]
        public async Task HasDiagnosticWithAnalysisViewDefinition(string testCase)
        {
            RequireMinimumVersion("17.10",
                "Analysis views require runtime version 17.0 (BC 2026 wave 1), and the 17.0.x SDK builds fail with AL0999 when they read the definition file on the test host (System.Text.Json 10.0.0.0 cannot be loaded).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            // The compiler reads the definition file of an analysis view.
            var definition = """{"Name":"MyView","TargetObjectId":50100,"TargetObjectType":"Page"}""";
            var fixture = RoslynFixtureFactory.Create<Analyzers.CasingMismatchIdentifier>(
                new AnalyzerTestFixtureConfig
                {
                    FileSystem = new MemoryFileSystem(new Dictionary<string, byte[]>
                    {
                        { "MyView.analysis.json", Encoding.UTF8.GetBytes(definition) }
                    })
                });

            fixture.HasDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("ExtendsDifferentlySpelledInterfaces")]
        public async Task NoDiagnosticWithDependencyProject(string testCase)
        {
            RequireMinimumVersion("14.0", "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = await CreateFixtureWithDependencyProject(testCase).ConfigureAwait(false);

            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("ExtendsUnresolvedNamespace")]
        public async Task NoDiagnosticInDocumentWithErrors(string testCase)
        {
            RequireMinimumVersion("14.0", "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            var code = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(NoDiagnostic), $"{testCase}.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<Analyzers.CasingMismatchIdentifier>(
                new AnalyzerTestFixtureConfig
                {
                    ThrowsWhenInputDocumentContainsError = false
                });

            fixture.NoDiagnosticAtAllMarkers(code, DiagnosticIds.CasingMismatch);
        }

        [Test]
        [TestCase("GenericTypeArgument")]
        [TestCase("QuotedObjectReference")]
        [TestCase("QualifiedObjectReference")]
        [TestCase("NamespacedEnumDataType")]
        [TestCase("SetterCallPropertySyntax")]
        [TestCase("VariableNamedContinueReference")]
        [TestCase("RecOnPage")]
        [TestCase("ContinueStatement")]
        [TestCase("BuiltInClassReceiver")]
        [TestCase("UsedLocalVariableNamedAfterEnum")]
        [TestCase("PagePartNamedAfterTarget")]
        [TestCase("OptionAccessObjectName")]
        [TestCase("OptionAccessNamespacedObjectName")]
        [TestCase("OptionAccessEnumValue")]
        [TestCase("ExtendsInterface")]
        [TestCase("PageFieldNamedAfterExpression")]
        [TestCase("FieldAccessBareSelf")]
        [TestCase("FieldAccessThisSelf")]
        [TestCase("UserProcedureThisSelf")]
        public async Task HasFix(string testCase)
        {
            SkipTestIfVersionIsTooLow(
                ["FieldAccessThisSelf", "UserProcedureThisSelf"],
                testCase,
                "14.0",
                "The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["ExtendsInterface"],
                testCase,
                "14.0",
                "Interface extends requires runtime version 14.0 (BC 2024 wave 2).");

            SkipTestIfVersionIsTooLow(
                ["ContinueStatement"],
                testCase,
                "15.0",
                "The continue statement requires runtime version 15.0 (BC 2025 wave 1).");

            var currentCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "current.al"))
                .ConfigureAwait(false);

            var expectedCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, nameof(HasFix), testCase, "expected.al"))
                .ConfigureAwait(false);

            var fixture = RoslynFixtureFactory.Create<CasingMismatchCodeFix>(
                new CodeFixTestFixtureConfig
                {
                    AdditionalAnalyzers = [_analyzer]
                });

            fixture.TestCodeFix(currentCode, expectedCode, DiagnosticDescriptors.CasingMismatch);
        }

        private async Task<AnalyzerTestFixture> CreateFixtureWithDependencyProject(string testCase)
        {
            var dependencyCode = await File.ReadAllTextAsync(Path.Combine(_testCasePath, "DependencyProject", $"{testCase}.al"))
                .ConfigureAwait(false);

            return RoslynFixtureFactory.Create<Analyzers.CasingMismatchIdentifier>(
                new AnalyzerTestFixtureConfig
                {
                    DependencyProjects = [new DependencyProject("DependencyApp", dependencyCode)]
                });
        }
    }
}