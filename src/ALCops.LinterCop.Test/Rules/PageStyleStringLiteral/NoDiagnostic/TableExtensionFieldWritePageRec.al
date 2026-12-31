page 50100 MyPage
{
    SourceTable = MyTable;

    procedure MyProcedure()
    begin
        Rec.MyExtField := [|'Standard'|];
    end;
}

tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
