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
        dataitem(SalesLine; "Sales Line")
        {
            UseTemporary = true;

            trigger OnAfterGetRecord()
            begin
                SalesLine.[|"Unit Price"|] := 100;
                [|"Unit Price"|] := 100;
            end;
        }
    }
}
