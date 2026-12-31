reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        modify(TargetItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                [|TargetItem.Get(TargetItem."Object Type"::Report)|];
                [|Get("Object Type"::Report)|];
            end;
        }
        addlast(TargetItem)
        {
            dataitem(AddedItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|AddedItem.Get(AddedItem."Object Type"::Report)|];
                    [|Get("Object Type"::Report)|];
                end;
            }
        }
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(TargetItem; MyTable) { }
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
