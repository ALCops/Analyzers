table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    var
        SalesLine: Record "Sales Line";
    begin
        Rec.[|"Unit Price"|] := 1;
        [|"Unit Price"|] := 2;
        this.[|"Unit Price"|] := 3;
        SalesLine.[|"Unit Price"|] := 4;
    end;
}
