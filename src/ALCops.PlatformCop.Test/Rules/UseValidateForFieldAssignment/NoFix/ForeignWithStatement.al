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

page 50100 "Sales Line Card"
{
    PageType = Card;
    SourceTable = "Sales Line";

    procedure MyProcedure()
    var
        Customer: Record Customer;
    begin
        with Customer do
            [|"Unit Price"|] := 100;
    end;
}
