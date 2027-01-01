table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

table 50101 Customer
{
    fields
    {
        field(1; "No."; Code[20]) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        Customer: Record Customer;
        SalesLine: Record "Sales Line";
    begin
        with Customer do
            with SalesLine do
                Validate("Unit Price", 100);
    end;
}
