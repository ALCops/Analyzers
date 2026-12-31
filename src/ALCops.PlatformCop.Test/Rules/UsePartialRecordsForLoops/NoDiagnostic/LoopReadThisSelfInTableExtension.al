tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        if [|this.FindSet()|] then
            repeat
                Message(this.MyField);
            until this.Next() = 0;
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
