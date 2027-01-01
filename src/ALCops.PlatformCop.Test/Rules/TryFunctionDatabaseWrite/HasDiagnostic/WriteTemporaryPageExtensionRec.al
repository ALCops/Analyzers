pageextension 50101 MyPageExt extends MyPage
{
    [TryFunction]
    procedure TryWork()
    begin
        [|Rec.Insert()|];
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
    SourceTableTemporary = true;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
