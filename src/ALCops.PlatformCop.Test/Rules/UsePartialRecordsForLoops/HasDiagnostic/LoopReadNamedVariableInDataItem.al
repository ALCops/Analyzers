report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnPreDataItem()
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
