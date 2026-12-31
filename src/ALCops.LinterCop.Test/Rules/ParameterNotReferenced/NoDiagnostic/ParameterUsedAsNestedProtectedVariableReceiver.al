page 50100 MyPage
{
    protected var
        MyGlobal: Text;
        Helper: Page MyPage;

    procedure MyProcedure(var [|Other: Page MyPage|]): Text
    begin
        exit(Other.Helper.MyGlobal);
    end;
}
