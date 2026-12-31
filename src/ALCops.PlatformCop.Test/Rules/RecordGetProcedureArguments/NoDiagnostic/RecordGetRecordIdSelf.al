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

    procedure MyProcedure()
    var
        MyTable: Record MyTable;
    begin
        [|MyTable.Get(Rec.RecordId())|];
        [|MyTable.Get(RecordId())|];
        [|Rec.Get(MyTable.RecordId())|];
        [|Get(MyTable.RecordId())|];
    end;
}
