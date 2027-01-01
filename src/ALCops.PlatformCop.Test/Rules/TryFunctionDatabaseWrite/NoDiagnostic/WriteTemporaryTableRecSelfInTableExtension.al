tableextension 50101 MyTableExt extends MyTable
{
    [TryFunction]
    procedure TryWork()
    begin
        [|Rec.Insert()|];
        [|Rec.Modify|];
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
