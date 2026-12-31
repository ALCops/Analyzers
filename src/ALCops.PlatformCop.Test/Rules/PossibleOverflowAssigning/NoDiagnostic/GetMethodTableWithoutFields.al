codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        MyTable.Get([|'ABCDEFGHIJK'|]);
    end;
}

table 50100 MyTable
{
    fields { }
}
