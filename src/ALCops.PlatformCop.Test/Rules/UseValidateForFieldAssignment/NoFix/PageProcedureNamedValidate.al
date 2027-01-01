table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

page 50100 "Sales Line Card"
{
    PageType = Card;
    SourceTable = "Sales Line";

    procedure MyProcedure()
    begin
        [|"Unit Price"|] := 100;
    end;

    local procedure Validate(Price: Decimal; NewPrice: Decimal)
    begin
    end;
}
