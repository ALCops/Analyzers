codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        LoopRecord: array[2] of Record MyTable;
    begin
        if [|LoopRecord[1].FindSet()|] then
            repeat
                Message(LoopRecord[1].MyField);
            until LoopRecord[1].Next() = 0;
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
