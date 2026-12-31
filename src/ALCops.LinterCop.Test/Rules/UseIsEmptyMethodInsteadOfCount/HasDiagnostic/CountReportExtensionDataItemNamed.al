reportextension 50100 MyReportExt extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnBeforePreDataItem()
            begin
                if [|MyDataItem.Count() = 0|] then;
            end;
        }
    }
}

report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
