table 50100 "Sales Line"
{
    TableType = CRM;

    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "Unit Price"; Decimal) { }
    }

    procedure MyProcedure()
    begin
        Rec.[|"Unit Price"|] := 100;
    end;
}
