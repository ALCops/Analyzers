page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        Rec.SetFilter(MyField, '<>%1', 'test');
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
