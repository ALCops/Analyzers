table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure Validate(Price: Decimal; Quantity: Decimal)
    begin
    end;
}
