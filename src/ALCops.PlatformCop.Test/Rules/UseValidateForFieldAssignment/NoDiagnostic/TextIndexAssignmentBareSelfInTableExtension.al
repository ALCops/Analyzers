table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }
}

tableextension 50101 "Sales Line Ext" extends "Sales Line"
{
    fields
    {
        field(50100; "My Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
        [|Description|][1] := 'A';
    end;
}
