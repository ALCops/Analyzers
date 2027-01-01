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

    layout
    {
        area(Content)
        {
            field(DocumentNo; Rec."Document No.") { }
        }
    }
}

pageextension 50101 "Sales Line Card Ext" extends "Sales Line Card"
{
    layout
    {
        addlast(Content)
        {
            field(UnitPrice; Rec."Unit Price")
            {
                trigger OnValidate()
                begin
                    Rec.[|"Unit Price"|] := 100;
                    [|"Unit Price"|] := 100;
                end;
            }
        }
    }
}
