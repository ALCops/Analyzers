report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable) { }
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        addlast(MyDataItem)
        {
            dataitem(MyAddedDataItem; MyTable)
            {
                UseTemporary = true;

                trigger OnAfterGetRecord()
                begin
                    [|MyAddedDataItem.Validate(MyField, 1)|];
                    [|MyAddedDataItem.Insert(true)|];
                end;
            }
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
