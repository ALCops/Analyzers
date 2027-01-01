pageextension 50101 MyPageExt extends MyPage
{
    [TryFunction]
    procedure TryWork()
    begin
        [|Rec.Insert()|];
        [|Rec.Modify|];
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
