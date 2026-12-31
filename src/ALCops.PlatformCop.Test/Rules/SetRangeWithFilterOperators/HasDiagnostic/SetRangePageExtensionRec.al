pageextension 50100 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        [|Rec.SetRange(MyField, '<>%1', 'test')|];
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
