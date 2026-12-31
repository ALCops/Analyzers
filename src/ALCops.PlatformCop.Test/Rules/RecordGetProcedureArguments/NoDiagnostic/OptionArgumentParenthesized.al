codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.Get((MyTable."Object Type"::Report), 1)|];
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
