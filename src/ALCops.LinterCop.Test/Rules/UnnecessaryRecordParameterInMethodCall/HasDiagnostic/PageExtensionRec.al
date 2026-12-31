table 50100 MyTable
{
    fields
    {
        field(1; Name; Text[100]) { }
    }

    procedure MyProcedure(MyTableParam: Record MyTable)
    begin
    end;
}

page 50100 MyPage
{
    PageType = Card;
    SourceTable = MyTable;
}

pageextension 50101 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        Rec.MyProcedure([|Rec|]);
    end;
}
