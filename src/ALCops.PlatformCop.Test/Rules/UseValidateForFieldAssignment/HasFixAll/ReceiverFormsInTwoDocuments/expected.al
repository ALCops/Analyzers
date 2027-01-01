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

    procedure MyProcedure()
    var
        SalesLine: Record "Sales Line";
    begin
        Rec.Validate("Unit Price", 1);
        Validate("Unit Price", 2);
        this.Rec.Validate("Unit Price", 3);
        SalesLine.Validate("Unit Price", 4);
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
        Rec.Validate("Unit Price", 1);
        Validate("Unit Price", 2);
        Rec.Validate("Unit Price", 3);
        Rec.Validate("Unit Price", 4);
    end;
}