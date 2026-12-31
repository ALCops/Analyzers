codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.MyUserProcedure|];
        if [|MyTable.MyUserProcedure|] then
            exit;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyUserProcedure(): Boolean
    begin
    end;
}
