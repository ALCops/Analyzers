report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnPreDataItem()
            begin
                if [|MyDataItem.FindSet()|] then
                    repeat
                        Message(MyDataItem.MyField);
                    until MyDataItem.Next() = 0;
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
