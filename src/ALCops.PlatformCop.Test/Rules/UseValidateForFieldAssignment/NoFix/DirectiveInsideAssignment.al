table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
        [|"Unit Price"|] :=
#if CLEAN25
            0;
#else
            100;
#endif
    end;
}
