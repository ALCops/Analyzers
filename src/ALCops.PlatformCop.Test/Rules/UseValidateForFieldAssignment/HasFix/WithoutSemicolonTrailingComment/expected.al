table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure(NewPrice: Decimal)
    begin
        if NewPrice > 0 then
            Rec.Validate("Unit Price", NewPrice) // agreed price
        else
            exit;
    end;
}
