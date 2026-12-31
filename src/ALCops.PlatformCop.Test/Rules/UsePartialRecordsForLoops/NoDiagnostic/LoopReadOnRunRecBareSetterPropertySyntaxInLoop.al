codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    begin
        [|FindSet()|];
        repeat
            MySetter := MyField;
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

    procedure MyTableProcedure()
    begin
    end;

    procedure MySetter(NewValue: Text)
    begin
    end;
}
