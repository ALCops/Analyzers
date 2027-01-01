page 50100 MyPage
{
    SourceTable = MyTable;

    [TryFunction]
    procedure TryWork()
    begin
        [|Rec.MyProcedure()|];
        [|MyProcedure()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
    end;
}
