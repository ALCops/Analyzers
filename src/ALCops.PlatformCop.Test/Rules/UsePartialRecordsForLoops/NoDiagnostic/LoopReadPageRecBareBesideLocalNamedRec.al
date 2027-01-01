page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    var
        Rec: Record MyTable;
    begin
        if [|FindSet()|] then
            repeat
                Message(MyField);
            until Next() = 0;
    end;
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
