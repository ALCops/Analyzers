codeunit 50100 MyCodeunit
{
    procedure PassedAsArgument()
    var
        LoopRecord: Record MyTable;
        MyLine: Record MyLine;
        MyText: Text;
    begin
        if not [|LoopRecord.FindSet()|] then
            exit;
        repeat
            with MyLine do
                Message(LoopRecord);
        until LoopRecord.Next() = 0;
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

table 50101 MyLine
{
    fields
    {
        field(1; "Line No."; Integer) { }
        field(2; LoopRecord; Text[100]) { }
    }

    keys
    {
        key(PK; "Line No.") { }
    }
}
