table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    var
        SalesLine: Record "Sales Line";
    begin
        Rec.Validate("Unit Price", 100);
        Validate("Unit Price", 100);
        this.Validate("Unit Price", 100);
        SalesLine.Validate("Unit Price", 100);
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
        Rec.Validate("Unit Price", 100);
        Validate("Unit Price", 100);
        Rec.Validate("Unit Price", 100);
        Rec.Validate("Unit Price", 100);
    end;
}