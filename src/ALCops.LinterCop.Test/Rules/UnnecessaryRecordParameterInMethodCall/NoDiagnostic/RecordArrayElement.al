table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

codeunit 50100 MyCodeunit
{
    procedure CallMyProcedure()
    var
        MyTables: array[2] of Record MyTable;
    begin
        MyTables[1].MyProcedure([|MyTables[1]|]);
    end;
}
