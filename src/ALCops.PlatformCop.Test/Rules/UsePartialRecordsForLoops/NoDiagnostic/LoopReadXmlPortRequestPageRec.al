xmlport 50100 MyObject
{
    schema
    {
        textelement(Root)
        {
        }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            if [|Rec.FindSet()|] then
                repeat
                    Message(Rec.MyField);
                until Rec.Next() = 0;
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
