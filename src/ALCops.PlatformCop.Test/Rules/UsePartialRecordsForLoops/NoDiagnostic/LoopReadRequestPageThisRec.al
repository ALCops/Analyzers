report 50100 MyObject
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            if [|this.Rec.FindSet()|] then
                repeat
                    Message(this.Rec.MyField);
                until this.Rec.Next() = 0;
        end;
    }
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
