report 50100 MyReport
{
    dataset
    {
        dataitem(MyTable; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                [|MyTable.Get(MyTable."Object Type"::Report, MyTable."Object ID")|];
            end;
        }
    }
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
