page 50100 MyPage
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
