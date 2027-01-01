tableextension 50101 MyTableExt extends MyTable
{
    [TryFunction]
    procedure TryWork()
    begin
        [|Insert()|];
        [|Modify|];
    end;
}

table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; MyField; Integer) { }
    }
}
