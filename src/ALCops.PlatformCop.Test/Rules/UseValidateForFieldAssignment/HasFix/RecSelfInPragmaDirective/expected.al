table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
#pragma warning disable AL0432
        Rec.Validate("Unit Price", 100);
#pragma warning restore AL0432
    end;
}
