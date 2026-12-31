codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|FindSet()|];
        repeat
            MyProcedure(Rec);
        until Next() = 0;
    end;

    local procedure MyProcedure(MyTable: Record MyTable)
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
