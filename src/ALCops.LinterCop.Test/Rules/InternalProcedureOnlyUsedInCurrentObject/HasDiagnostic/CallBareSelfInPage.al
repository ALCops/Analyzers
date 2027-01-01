page 50100 MyPage
{
    trigger OnOpenPage()
    begin
        MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
