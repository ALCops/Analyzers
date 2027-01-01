table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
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
        Rec.[|"Unit Price"|] := 100;
        Rec.[|"My Price"|] := 100;
    end;
}
