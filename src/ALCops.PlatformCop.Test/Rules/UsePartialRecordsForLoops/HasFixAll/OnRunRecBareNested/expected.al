codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    var
        MyOther: Record MyTable;
    begin
        SetLoadFields(MyField);
        if FindSet() then
            repeat
                if GuiAllowed() then begin
                    MyOther.SetLoadFields(MyField);
                    if MyOther.FindSet() then
                        repeat
                            Message(MyOther.MyField);
                        until MyOther.Next() = 0;
                end;
            until Next() = 0;
        Rec.SetLoadFields(MyField);
        Rec.FindSet();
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
