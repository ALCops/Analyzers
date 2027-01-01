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
    fields
    {
        field(1; MyField; Integer) { }
    }
}
