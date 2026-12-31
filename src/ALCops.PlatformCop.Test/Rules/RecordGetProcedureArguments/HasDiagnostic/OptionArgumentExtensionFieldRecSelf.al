tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; "Extension Type"; Option) { OptionMembers = Table,Report; }
    }

    procedure MyProcedure()
    begin
        [|Rec.Get(Rec."Extension Type"::Report, Rec."Object ID")|];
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
