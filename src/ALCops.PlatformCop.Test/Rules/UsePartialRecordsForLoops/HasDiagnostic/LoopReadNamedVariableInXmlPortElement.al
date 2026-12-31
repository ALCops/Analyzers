xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnPreXmlItem()
                var
                    LoopRecord: Record MyTable;
                begin
                    if [|LoopRecord.FindSet()|] then
                        repeat
                            Message(LoopRecord.MyField);
                        until LoopRecord.Next() = 0;
                end;
            }
        }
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
