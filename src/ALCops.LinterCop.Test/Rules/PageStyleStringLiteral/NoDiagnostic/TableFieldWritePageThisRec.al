page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        this.Rec.MyField := [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
