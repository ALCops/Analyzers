tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        [|this.Get(this."Object Type"::Report, this."Object ID")|];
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
