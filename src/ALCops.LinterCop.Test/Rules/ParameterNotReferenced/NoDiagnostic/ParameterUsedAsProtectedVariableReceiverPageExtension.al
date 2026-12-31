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
    protected var
        MyGlobal: Text;
}

pageextension 50100 MyPageExt extends MyPage
{
    procedure MyProcedure(var [|Other: Page MyPage|]): Text
    begin
        exit(Other.MyGlobal);
    end;
}
