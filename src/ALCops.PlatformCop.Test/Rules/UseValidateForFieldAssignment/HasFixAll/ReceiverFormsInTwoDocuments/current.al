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
        Rec.[|"Unit Price"|] := 1;
        [|"Unit Price"|] := 2;
        this.Rec.[|"Unit Price"|] := 3;
        SalesLine.[|"Unit Price"|] := 4;
    end;
}
/*EOD*/
codeunit 50100 MyCodeunit
{
    TableNo = "Sales Line";

    trigger OnRun()
    begin
        Rec.[|"Unit Price"|] := 1;
        [|"Unit Price"|] := 2;
        Rec.[|"Unit Price"|] := 3;
        Rec.[|"Unit Price"|] := 4;
    end;
}