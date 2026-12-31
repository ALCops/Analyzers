reportextension 50101 MyReportExt extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnPreDataItem()
                begin
                    if [|MyAddedDataItem.FindSet()|] then
                        repeat
                            Message(MyAddedDataItem.MyField);
                        until MyAddedDataItem.Next() = 0;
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
