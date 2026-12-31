pageextension 50100 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        Rec.[|Get|]();
        Rec.[|FindFirst|];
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
