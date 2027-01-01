table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

report 50100 "Sales Line Report"
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(SalesLine; "Sales Line") { }
    }
}

reportextension 50101 "Sales Line Report Ext" extends "Sales Line Report"
{
    dataset
    {
        modify(SalesLine)
        {
            trigger OnAfterAfterGetRecord()
            begin
                SalesLine.[|"Unit Price"|] := 100;
            end;
        }
    }
}
