reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|Modify|]();
                    MyAddedDataItem.[|Modify|]();
                    MyDataItem.[|Modify|]();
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
        field(1; MyField; Integer) { }
    }
}
