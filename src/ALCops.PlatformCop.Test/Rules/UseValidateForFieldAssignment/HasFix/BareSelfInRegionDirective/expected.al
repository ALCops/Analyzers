codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
#region Prices
        Validate("Unit Price", 100);
#endregion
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
