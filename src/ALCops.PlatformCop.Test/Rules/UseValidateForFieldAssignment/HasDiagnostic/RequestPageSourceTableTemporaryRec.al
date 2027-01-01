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

    requestpage
    {
        SourceTable = "Sales Line";
        SourceTableTemporary = true;

        trigger OnOpenPage()
        begin
            Rec.[|"Unit Price"|] := 100;
        end;
    }
}
