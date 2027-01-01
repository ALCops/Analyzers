table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Quantity; Integer) { }
    }

    procedure MyProcedure()
    begin
        for [|Quantity|] := 1 to 10 do;
        for Rec.[|Quantity|] := 1 to 10 do;
    end;
}
