pageextension 50100 MyPageExt extends MyPage
{
    procedure MyProcedure()
    begin
        Rec.MyField += [|'Standard'|];
        MyField += [|'Standard'|];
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
        field(1; MyField; Text[50]) { }
    }
}
