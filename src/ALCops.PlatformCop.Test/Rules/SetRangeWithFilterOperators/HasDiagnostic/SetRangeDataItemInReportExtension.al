reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnPreDataItem()
                begin
                    [|SetRange(MyField, '<>%1', 'test')|];
                    [|MyAddedDataItem.SetRange(MyField, '<>%1', 'test')|];
                    [|MyDataItem.SetRange(MyField, '<>%1', 'test')|];
                end;
            }
        }
    }
}

report 50100 MyReport
{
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
        field(1; MyField; Code[20]) { }
    }
}
