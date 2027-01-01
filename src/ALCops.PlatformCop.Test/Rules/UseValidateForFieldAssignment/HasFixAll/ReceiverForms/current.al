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
        Rec.[|"Unit Price"|] := 100;
        [|"Unit Price"|] := 100;
        this.[|"Unit Price"|] := 100;
        SalesLine.[|"Unit Price"|] := 100;
    end;
}
