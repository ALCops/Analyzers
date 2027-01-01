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
            field(UnitPrice; OtherSalesLine."Unit Price")
            {
                trigger OnValidate()
                begin
                    Rec.[|"Unit Price"|] := 100;
                end;
            }
        }
    }

    var
        OtherSalesLine: Record "Sales Line";
}
