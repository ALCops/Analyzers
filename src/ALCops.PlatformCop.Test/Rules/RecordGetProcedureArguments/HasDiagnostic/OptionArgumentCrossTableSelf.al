table 50101 MyOtherTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
    }

    keys
    {
        key(PK; "Object Type") { }
    }

    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.Get(Rec."Object Type"::Report, 1)|];
        [|MyTable.Get("Object Type"::Report, 1)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Object Type"; Option) { OptionMembers = Table,Report; }
        field(2; "Object ID"; Integer) { }
    }

    keys
    {
        key(PK; "Object Type", "Object ID") { }
    }
}
