report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            UseTemporary = true;

            trigger OnPreDataItem()
            begin
                if [|MyDataItem.Count() = 0|] then;
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
