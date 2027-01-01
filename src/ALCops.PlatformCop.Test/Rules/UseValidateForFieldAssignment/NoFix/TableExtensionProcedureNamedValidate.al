codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
        Rec.[|"Unit Price"|] := 100;
    end;
}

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
    procedure Validate(Price: Decimal; Quantity: Decimal)
    begin
    end;
}
