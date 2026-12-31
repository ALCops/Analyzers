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

    procedure MyProcedure()
    begin
        if [|Rec.FindSet()|] then
            repeat
                Message(Rec.MyField);
            until Rec.Next() = 0;
    end;
}
