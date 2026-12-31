page 50100 MyPage
{
    SourceTable = MyTable;
}

pageextension 50100 MyPageExt extends MyPage
{
    procedure MyProcedure()
    begin
        Rec.MyField := [|'Standard'|];
        MyField := [|'Standard'|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
