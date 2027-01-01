table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
#if CLEAN25
        exit;
#endif
        Rec.Validate("Unit Price", 100);
    end;
}
