codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        SalesLine: array[2] of Record "Sales Line";
    begin
        SalesLine[1].Validate("Unit Price", 100);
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
