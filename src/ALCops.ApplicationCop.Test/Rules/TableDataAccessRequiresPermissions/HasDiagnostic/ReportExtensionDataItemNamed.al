reportextension 50001 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                [|MyDataItem.FindFirst();|]
                [|MyDataItem.Insert();|]
                [|MyDataItem.Modify();|]
                [|MyDataItem.Delete();|]
            end;
        }
    }
}

report 50000 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
