table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }
}

report 50100 "Sales Line Report"
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(SalesLine; "Sales Line")
        {
            trigger OnAfterGetRecord()
            begin
                SalesLine.[|Description|][1] := 'A';
            end;
        }
    }
}
