pageextension 50101 "Sales Line Card Ext" extends "Sales Line Card"
{
    layout
    {
        modify(UnitPrice)
        {
            trigger OnAfterValidate()
            begin
                Rec.[|"Unit Price"|] := 100;
                [|"Unit Price"|] := 100;
            end;
        }
    }
}
