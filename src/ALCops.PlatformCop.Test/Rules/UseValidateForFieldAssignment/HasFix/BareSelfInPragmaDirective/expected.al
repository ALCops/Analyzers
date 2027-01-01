codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
#pragma warning disable AL0432
        Validate("Unit Price", 100);
#pragma warning restore AL0432
    end;
}

table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}
