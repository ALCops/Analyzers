codeunit 50100 MyCodeunit
{
    procedure AssignmentSource()
    var
        LoopRecord: Record MyTable;
        MyLine: Record MyLine;
        MyText: Text;
    begin
        if not [|LoopRecord.FindSet()|] then
            exit;
        repeat
            with MyLine do
                MyText := LoopRecord;
        until LoopRecord.Next() = 0;
    end;

    procedure AssignmentTarget()
    var
        LoopRecord: Record MyTable;
        MyLine: Record MyLine;
        MyText: Text;
    begin
        if not [|LoopRecord.FindSet()|] then
            exit;
        with MyLine do
            LoopRecord := '';
        repeat
            MyText += LoopRecord.MyField;
        until LoopRecord.Next() = 0;
    end;

    procedure Cleared()
    var
        LoopRecord: Record MyTable;
        MyLine: Record MyLine;
        MyText: Text;
    begin
        if not [|LoopRecord.FindSet()|] then
            exit;
        with MyLine do
            Clear(LoopRecord);
        repeat
            MyText += LoopRecord.MyField;
        until LoopRecord.Next() = 0;
    end;

    procedure Returned(): Text
    var
        LoopRecord: Record MyTable;
        MyLine: Record MyLine;
        MyText: Text;
    begin
        if not [|LoopRecord.FindSet()|] then
            exit;
        repeat
            with MyLine do
                exit(LoopRecord);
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
