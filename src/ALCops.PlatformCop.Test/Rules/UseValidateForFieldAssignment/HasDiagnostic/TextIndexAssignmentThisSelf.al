table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    procedure MyProcedure()
    begin
        this.[|Description|][1] := 'A';
    end;
}
