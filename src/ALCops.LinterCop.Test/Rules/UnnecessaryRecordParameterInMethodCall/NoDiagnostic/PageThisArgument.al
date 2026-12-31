page 50100 MyPage
{
    PageType = Card;

    trigger OnOpenPage()
    begin
        MyPageProcedure([|this|]);
        this.MyPageProcedure([|this|]);
    end;

    local procedure MyPageProcedure(MyParam: Variant)
    begin
    end;
}
