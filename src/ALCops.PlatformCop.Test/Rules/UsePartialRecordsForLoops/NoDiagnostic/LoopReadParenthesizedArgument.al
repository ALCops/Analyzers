codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        LoopRecord: Record MyTable;
    begin
        if [|LoopRecord.FindSet()|] then
            repeat
                MyCallee((LoopRecord));
            until LoopRecord.Next() = 0;
    end;

    local procedure MyCallee(MyTable: Record MyTable)
    begin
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
