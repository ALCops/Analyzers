using Microsoft.Dynamics.Nav.CodeAnalysis;
using Microsoft.Dynamics.Nav.CodeAnalysis.Diagnostics;
using Microsoft.Dynamics.Nav.CodeAnalysis.Syntax;

namespace ALCops.Common.Test;

/// <summary>
/// Pins the classification of FieldError for every receiver form. The rules that share the
/// classifier (statement spacing, complexity, return paths, partial records) rely on these cases.
/// </summary>
public class FlowTerminatingBuiltInsTests
{
    private const string Table =
        """
        table 50100 MyTable
        {
            fields
            {
                field(1; "No."; Code[20]) { }
            }
        }
        """;

    private const string TableWithBody =
        """
        table 50100 MyTable
        {
            fields
            {
                field(1; "No."; Code[20]) { }
            }

            procedure MyProcedure()
            begin
                $CALL$;
            end;
        }
        """;

    private const string TableExtension = Table +
        """

        tableextension 50101 MyTableExtension extends MyTable
        {
            procedure MyProcedure()
            begin
                $CALL$;
            end;
        }
        """;

    private const string CodeunitWithTableNo = Table +
        """

        codeunit 50100 MyCodeunit
        {
            TableNo = MyTable;

            trigger OnRun()
            begin
                $CALL$;
            end;
        }
        """;

    private const string CodeunitWithVariables = Table +
        """

        codeunit 50100 MyCodeunit
        {
            procedure MyProcedure(MyTable: Record MyTable; MyFieldRef: FieldRef; MyErrorInfo: ErrorInfo)
            begin
                $CALL$;
            end;
        }
        """;

    private const string Page = Table +
        """

        page 50100 MyPage
        {
            SourceTable = MyTable;

            procedure MyProcedure()
            begin
                $CALL$;
            end;
        }
        """;

    private const string DataItem = Table +
        """

        report 50100 MyReport
        {
            dataset
            {
                dataitem(MyDataItem; MyTable)
                {
                    trigger OnAfterGetRecord()
                    begin
                        $CALL$;
                    end;
                }
            }
        }
        """;

    private const string XmlPortElement = Table +
        """

        xmlport 50100 MyXmlPort
        {
            schema
            {
                textelement(Root)
                {
                    tableelement(MyElement; MyTable)
                    {
                        trigger OnAfterGetRecord()
                        begin
                            $CALL$;
                        end;
                    }
                }
            }
        }
        """;

    private const string PageExtension = Table +
        """

        page 50100 MyPage
        {
            SourceTable = MyTable;
        }

        pageextension 50101 MyPageExtension extends MyPage
        {
            procedure MyProcedure()
            begin
                $CALL$;
            end;
        }
        """;

    private const string RequestPage = Table +
        """

        report 50100 MyReport
        {
            ProcessingOnly = true;

            requestpage
            {
                SourceTable = MyTable;

                trigger OnOpenPage()
                begin
                    $CALL$;
                end;
            }
        }
        """;

    private const string ReportExtension = Table +
        """

        report 50100 MyReport
        {
            ProcessingOnly = true;

            dataset
            {
                dataitem(MyDataItem; MyTable) { }
            }
        }

        reportextension 50101 MyReportExtension extends MyReport
        {
            dataset
            {
                modify(MyDataItem)
                {
                    trigger OnAfterAfterGetRecord()
                    begin
                        $CALL$;
                    end;
                }
            }
        }
        """;

    private const string Namespaced =
        """
        namespace MyPublisher.MyExtension.MyAppDomain;

        """ + Table +
        """

        codeunit 50100 MyCodeunit
        {
            procedure MyProcedure(MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable)
            begin
                $CALL$;
            end;
        }
        """;

    private const string CodeunitWithUserProcedure =
        """
        codeunit 50100 MyCodeunit
        {
            procedure MyProcedure()
            begin
                $CALL$;
            end;

            procedure FieldError()
            begin
            end;
        }
        """;

    private const string TableWithUserProcedure =
        """
        table 50100 MyTable
        {
            fields
            {
                field(1; "No."; Code[20]) { }
            }

            procedure MyProcedure()
            begin
                $CALL$;
            end;

            procedure FieldError(Value: Code[20])
            begin
            end;
        }
        """;

    private const string CodeunitWithOverloadingTable =
        """
        table 50100 MyTable
        {
            fields
            {
                field(1; "No."; Code[20]) { }
            }

            procedure FieldError(Value: Code[20])
            begin
            end;
        }

        codeunit 50100 MyCodeunit
        {
            procedure MyProcedure(MyTable: Record MyTable)
            begin
                $CALL$;
            end;
        }
        """;

    private const string TableExtensionOfOverloadingTable =
        """
        table 50100 MyTable
        {
            fields
            {
                field(1; "No."; Code[20]) { }
            }

            procedure FieldError(Value: Code[20])
            begin
            end;
        }

        tableextension 50101 MyTableExtension extends MyTable
        {
            procedure MyProcedure()
            begin
                $CALL$;
            end;
        }
        """;

    private const string OverloadingTableExtension = Table +
        """

        tableextension 50101 MyTableExtension extends MyTable
        {
            procedure MyProcedure()
            begin
                $CALL$;
            end;

            procedure FieldError(Value: Code[20])
            begin
            end;
        }
        """;

    // Keyed by name so the test case names stay readable.
    private static readonly Dictionary<string, string> Sources = new()
    {
        [nameof(TableWithBody)] = TableWithBody,
        [nameof(TableExtension)] = TableExtension,
        [nameof(CodeunitWithTableNo)] = CodeunitWithTableNo,
        [nameof(CodeunitWithVariables)] = CodeunitWithVariables,
        [nameof(Page)] = Page,
        [nameof(DataItem)] = DataItem,
        [nameof(XmlPortElement)] = XmlPortElement,
        [nameof(PageExtension)] = PageExtension,
        [nameof(RequestPage)] = RequestPage,
        [nameof(ReportExtension)] = ReportExtension,
        [nameof(Namespaced)] = Namespaced,
        [nameof(CodeunitWithUserProcedure)] = CodeunitWithUserProcedure,
        [nameof(TableWithUserProcedure)] = TableWithUserProcedure,
        [nameof(CodeunitWithOverloadingTable)] = CodeunitWithOverloadingTable,
        [nameof(TableExtensionOfOverloadingTable)] = TableExtensionOfOverloadingTable,
        [nameof(OverloadingTableExtension)] = OverloadingTableExtension,
    };

    [TestCase(nameof(CodeunitWithVariables), "MyTable.FieldError(MyTable.\"No.\")")]
    [TestCase(nameof(CodeunitWithVariables), "MyTable.FieldError(MyTable.\"No.\", 'Invalid value.')")]
    [TestCase(nameof(CodeunitWithVariables), "MyTable.FieldError(MyTable.\"No.\", MyErrorInfo)")]
    [TestCase(nameof(CodeunitWithVariables), "MyFieldRef.FieldError('Invalid value.')")]
    [TestCase(nameof(TableWithBody), "Rec.FieldError(\"No.\")")]
    [TestCase(nameof(TableWithBody), "FieldError(\"No.\")")]
    [TestCase(nameof(TableWithBody), "FieldError(\"No.\", 'Invalid value.')")]
    [TestCase(nameof(TableWithBody), "this.FieldError(\"No.\")")]
    [TestCase(nameof(TableExtension), "Rec.FieldError(\"No.\")")]
    [TestCase(nameof(TableExtension), "FieldError(\"No.\")")]
    [TestCase(nameof(TableExtension), "this.FieldError(\"No.\")")]
    [TestCase(nameof(CodeunitWithTableNo), "Rec.FieldError(Rec.\"No.\")")]
    [TestCase(nameof(CodeunitWithTableNo), "FieldError(\"No.\")")]
    [TestCase(nameof(Page), "Rec.FieldError(Rec.\"No.\")")]
    [TestCase(nameof(Page), "FieldError(\"No.\")")]
    [TestCase(nameof(Page), "this.Rec.FieldError(\"No.\")")]
    [TestCase(nameof(DataItem), "MyDataItem.FieldError(\"No.\")")]
    [TestCase(nameof(DataItem), "FieldError(\"No.\")")]
    [TestCase(nameof(XmlPortElement), "MyElement.FieldError(\"No.\")")]
    [TestCase(nameof(PageExtension), "Rec.FieldError(\"No.\")")]
    [TestCase(nameof(PageExtension), "FieldError(\"No.\")")]
    [TestCase(nameof(RequestPage), "Rec.FieldError(\"No.\")")]
    [TestCase(nameof(RequestPage), "FieldError(\"No.\")")]
    [TestCase(nameof(RequestPage), "this.Rec.FieldError(\"No.\")")]
    [TestCase(nameof(ReportExtension), "MyDataItem.FieldError(\"No.\")")]
    [TestCase(nameof(ReportExtension), "FieldError(\"No.\")")]
    [TestCase(nameof(Namespaced), "MyTable.FieldError(\"No.\")")]
    public void BuiltInFieldError_IsTerminating(string sourceName, string call) =>
        Assert.That(Classify(sourceName, call, expectErrors: false), Is.EqualTo("FieldError"));

    [TestCase(nameof(CodeunitWithVariables), "MyTable.FieldError(Undefined)")]
    [TestCase(nameof(CodeunitWithVariables), "MyFieldRef.FieldError(Undefined)")]
    [TestCase(nameof(TableWithBody), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(TableWithBody), "FieldError(Undefined)")]
    [TestCase(nameof(TableWithBody), "this.FieldError(Undefined)")]
    [TestCase(nameof(TableExtension), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(TableExtension), "FieldError(Undefined)")]
    [TestCase(nameof(TableExtension), "this.FieldError(Undefined)")]
    [TestCase(nameof(CodeunitWithTableNo), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(CodeunitWithTableNo), "FieldError(Undefined)")]
    [TestCase(nameof(Page), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(Page), "FieldError(Undefined)")]
    [TestCase(nameof(Page), "this.Rec.FieldError(Undefined)")]
    [TestCase(nameof(DataItem), "MyDataItem.FieldError(Undefined)")]
    [TestCase(nameof(DataItem), "FieldError(Undefined)")]
    [TestCase(nameof(XmlPortElement), "MyElement.FieldError(Undefined)")]
    [TestCase(nameof(PageExtension), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(PageExtension), "FieldError(Undefined)")]
    [TestCase(nameof(RequestPage), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(RequestPage), "FieldError(Undefined)")]
    [TestCase(nameof(RequestPage), "this.Rec.FieldError(Undefined)")]
    [TestCase(nameof(ReportExtension), "MyDataItem.FieldError(Undefined)")]
    [TestCase(nameof(ReportExtension), "FieldError(Undefined)")]
    [TestCase(nameof(Namespaced), "MyTable.FieldError(Undefined)")]
    public void IncompleteBuiltInFieldError_IsTerminating(string sourceName, string call) =>
        Assert.That(Classify(sourceName, call, expectErrors: true), Is.EqualTo("FieldError"));

    [TestCase(nameof(CodeunitWithUserProcedure), "FieldError()", false)]
    [TestCase(nameof(CodeunitWithUserProcedure), "this.FieldError()", false)]
    [TestCase(nameof(CodeunitWithUserProcedure), "FieldError(Undefined)", true)]
    [TestCase(nameof(CodeunitWithUserProcedure), "this.FieldError(Undefined)", true)]
    [TestCase(nameof(TableWithUserProcedure), "FieldError(\"No.\")", false)]
    [TestCase(nameof(TableWithUserProcedure), "Rec.FieldError(\"No.\")", false)]
    [TestCase(nameof(TableWithUserProcedure), "this.FieldError(\"No.\")", false)]
    [TestCase(nameof(CodeunitWithOverloadingTable), "MyTable.FieldError(MyTable.\"No.\")", false)]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "FieldError(\"No.\")", false)]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "Rec.FieldError(\"No.\")", false)]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "this.FieldError(\"No.\")", false)]
    [TestCase(nameof(OverloadingTableExtension), "FieldError(\"No.\")", false)]
    [TestCase(nameof(OverloadingTableExtension), "Rec.FieldError(\"No.\")", false)]
    [TestCase(nameof(OverloadingTableExtension), "this.FieldError(\"No.\")", false)]
    // Without a receiver the error method takes the type of the first candidate, here the extension.
    [TestCase(nameof(OverloadingTableExtension), "FieldError(Undefined)", true)]
    public void UserDefinedFieldError_IsNotTerminating(string sourceName, string call, bool expectErrors) =>
        Assert.That(Classify(sourceName, call, expectErrors), Is.Null);

    // The binder merges the table's overload and the built-in into one error method while the call
    // is incomplete, so the two cannot be told apart until it compiles.
    [TestCase(nameof(CodeunitWithOverloadingTable), "MyTable.FieldError(Undefined)")]
    [TestCase(nameof(TableWithUserProcedure), "FieldError(Undefined)")]
    [TestCase(nameof(TableWithUserProcedure), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(TableWithUserProcedure), "this.FieldError(Undefined)")]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "FieldError(Undefined)")]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(TableExtensionOfOverloadingTable), "this.FieldError(Undefined)")]
    [TestCase(nameof(OverloadingTableExtension), "Rec.FieldError(Undefined)")]
    [TestCase(nameof(OverloadingTableExtension), "this.FieldError(Undefined)")]
    public void IncompleteOverloadedFieldError_IsTerminating(string sourceName, string call) =>
        Assert.That(Classify(sourceName, call, expectErrors: true), Is.EqualTo("FieldError"));

    private static string? Classify(string sourceName, string call, bool expectErrors)
    {
        if (call.StartsWith("this.", StringComparison.Ordinal) &&
            typeof(Compilation).Assembly.GetName().Version < new Version(14, 0))
        {
            Assert.Ignore("The 'this' self-reference keyword requires runtime version 14.0 (BC 2024 wave 2).");
        }

        if (sourceName is nameof(TableExtension) or nameof(PageExtension) or nameof(ReportExtension)
                or nameof(TableExtensionOfOverloadingTable) or nameof(OverloadingTableExtension) &&
            typeof(Compilation).Assembly.GetName().Version < new Version(13, 0))
        {
            Assert.Ignore("No support for extensions when the target itself is declared in the same module");
        }

        var tree = SyntaxTree.ParseObjectText(Sources[sourceName].Replace("$CALL$", call, StringComparison.Ordinal));
        var compilation = Compilation.Create("Test", syntaxTrees: new[] { tree });

        Assert.That(
            compilation.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error),
            expectErrors ? Is.Not.Empty : Is.Empty);

        var invocation = tree.GetRoot()
            .DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Single();
        var operation = compilation.GetSemanticModel(tree).GetOperation(invocation);

        Assert.That(operation, Is.InstanceOf<IInvocationExpression>());

        return FlowTerminatingBuiltIns.GetFlowTerminatingBuiltInName(operation);
    }
}
