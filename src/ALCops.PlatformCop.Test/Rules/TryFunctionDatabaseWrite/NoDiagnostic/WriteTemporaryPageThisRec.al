page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;

    [TryFunction]
    procedure TryWork()
    begin
        [|this.Rec.Insert()|];
        [|this.Rec.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
