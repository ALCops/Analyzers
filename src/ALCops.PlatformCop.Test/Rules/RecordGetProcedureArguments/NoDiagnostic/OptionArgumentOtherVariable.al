codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        TempMyTable: Record MyTable temporary;
        MyTables: array[2] of Record MyTable;
    begin
        [|MyTable.Get(TempMyTable."Object Type"::Report, 1)|];
        [|TempMyTable.Get(MyTable."Object Type"::Report, 1)|];
        [|MyTables[1].Get(MyTables[2]."Object Type"::Report, 1)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
        field(2; "Object ID"; Integer) { }
        field(3; "Other Type"; Option) { OptionMembers = Table,Report; }
    }

    keys
    {
        key(PK; "Object Type", "Object ID") { }
    }
}
