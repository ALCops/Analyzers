table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }
}

page 50100 "Sales Line Card"
{
    PageType = Card;
    SourceTable = "Sales Line";

    actions
    {
        area(Processing)
        {
            action(SetPrice)
            {
                ObsoleteState = Pending;
                ObsoleteReason = 'Replaced';
            }
        }
    }
}

pageextension 50101 "Sales Line Card Ext" extends "Sales Line Card"
{
    actions
    {
        modify(SetPrice)
        {
            trigger OnAfterAction()
            begin
                Rec.[|"Unit Price"|] := 100;
            end;
        }
    }
}
