codeunit 50100 MyCodeunit
{
    procedure AssignmentSource()
    var
        LoopRecord: Record MyTable;
        OtherRecord: Record MyTable;
    begin
        if [|LoopRecord.FindSet()|] then
            repeat
                OtherRecord := (LoopRecord);
            until LoopRecord.Next() = 0;
    end;

    procedure Returned(): Record MyTable
    var
        LoopRecord: Record MyTable;
    begin
        if [|LoopRecord.FindSet()|] then
            repeat
                exit((LoopRecord));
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
