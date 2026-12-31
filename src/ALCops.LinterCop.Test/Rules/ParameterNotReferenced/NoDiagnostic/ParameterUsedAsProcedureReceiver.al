table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }

    procedure DoWork()
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure MyProcedure(var [|MyRec: Record MyTable|])
    begin
        MyRec.DoWork();
    end;
}
