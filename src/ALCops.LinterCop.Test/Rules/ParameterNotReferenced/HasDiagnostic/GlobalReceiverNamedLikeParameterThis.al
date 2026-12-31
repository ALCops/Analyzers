page 50100 MyPage
{
    protected var
        MyGlobal: Text;
        Helper: Page MyPage;

    procedure MyProcedure([|Helper: Text|]): Text
    begin
        exit(this.Helper.MyGlobal);
    end;
}
