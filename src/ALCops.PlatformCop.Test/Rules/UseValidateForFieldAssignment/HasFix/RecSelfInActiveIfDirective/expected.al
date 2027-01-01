table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
#if not CLEAN25
        Rec.Validate("Unit Price", 100);
#endif
    end;
}
