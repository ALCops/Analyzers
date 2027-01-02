pageextension 50100 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        if [|Rec.Count() = 0|] then;
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
}

table 50100 MyTable
{
    TableType = Temporary;

    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
