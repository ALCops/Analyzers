reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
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
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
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
