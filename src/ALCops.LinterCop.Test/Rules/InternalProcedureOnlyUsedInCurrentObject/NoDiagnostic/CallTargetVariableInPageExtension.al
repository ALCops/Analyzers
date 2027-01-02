pageextension 50100 MyPageExtension extends MyPage
{
    procedure Caller()
    var
        MyPage: Page MyPage;
    begin
        MyPage.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}

page 50100 MyPage
{
}
