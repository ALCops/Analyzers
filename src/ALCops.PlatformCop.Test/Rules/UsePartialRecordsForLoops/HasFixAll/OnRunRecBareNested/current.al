codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    var
        MyOther: Record MyTable;
    begin
        if [|FindSet()|] then
            repeat
                if GuiAllowed() then
                    if [|MyOther.FindSet()|] then
                        repeat
                            Message(MyOther.MyField);
                        until MyOther.Next() = 0;
            until Next() = 0;
        [|Rec.FindSet()|];
        repeat
            Message(MyField);
        until Rec.Next() = 0;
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
