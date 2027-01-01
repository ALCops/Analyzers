codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        SalesLine: Record "Sales Line";
    begin
        SalesLine.[|Description|][1] := 'A';
    end;
}

table 50100 "Sales Line"
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }
}
