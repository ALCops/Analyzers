table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
        Rec.Validate("Unit Price", 0);
        Rec.Validate("Unit Price", 0);
        Rec.Validate("Unit Price", 0);
    end;
}
