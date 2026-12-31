table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }
}

page 50100 MyPage
{
    PageType = Card;
    SourceTable = MyTable;

    local procedure MyPageProcedure(MyTableParam: Record MyTable)
    begin
    end;

    trigger OnOpenPage()
    begin
        this.MyPageProcedure([|this.Rec|]);
    end;
}
