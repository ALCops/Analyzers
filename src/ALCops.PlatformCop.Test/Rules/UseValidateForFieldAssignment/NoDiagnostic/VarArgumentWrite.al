table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
        Evaluate([|"Unit Price"|], '100');
        Evaluate(Rec.[|"Unit Price"|], '100');
    end;
}
