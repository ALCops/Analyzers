page 50100 MyPage
{
    trigger OnOpenPage()
    begin
        this.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
