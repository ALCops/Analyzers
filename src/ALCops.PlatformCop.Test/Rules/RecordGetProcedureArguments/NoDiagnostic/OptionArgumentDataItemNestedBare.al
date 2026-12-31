report 50100 MyReport
{
    dataset
    {
        dataitem(Outer; OuterTable)
        {
            dataitem(MyTable; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|Get("Object Type"::Report, "Object ID")|];
                end;
            }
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

table 50101 OuterTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }

    keys
    {
        key(PK; "Entry No.") { }
    }
}
