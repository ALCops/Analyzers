pageextension 50100 MyPageExt extends MyPage
{
    trigger OnOpenPage()
    begin
        if [|Rec.FindSet()|] then
            repeat
                Message(Rec.MyField);
            until Rec.Next() = 0;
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
        field(1; "Entry No."; Integer) { }
        field(2; MyField; Text[100]) { }
    }

    keys
    {
        key(PK; "Entry No.") { }
    }
}
