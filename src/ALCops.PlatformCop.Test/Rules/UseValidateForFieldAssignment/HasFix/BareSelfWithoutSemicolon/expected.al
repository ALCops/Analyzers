codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
        if Quantity > 0 then
            Validate("Unit Price", Quantity)
        else
            exit;
    end;
}

table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
        field(3; Quantity; Decimal) { }
    }
}
