table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }
}

page 50100 MyPage
{
    SourceTable = MyTable;
}

pageextension 50100 MyPageExt extends MyPage
{
    procedure MyProcedure([|Name: Text|])
    begin
        Rec.SetRange(Name, 'x');
    end;
}
