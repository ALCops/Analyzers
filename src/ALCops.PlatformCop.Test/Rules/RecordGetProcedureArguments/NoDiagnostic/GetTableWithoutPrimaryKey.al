codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.Get(1)|];
    end;
}

table 50100 MyTable
{
    fields
    {
    }
}
