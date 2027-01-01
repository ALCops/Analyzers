table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    var
        MyDecimal: Decimal;

    procedure MyProcedure(MyParameter: Decimal)
    var
        MyText: Text;
    begin
        [|MyDecimal|] := 1;
        [|MyParameter|] := 2;
        [|MyText|][1] := 'A';
    end;
}
