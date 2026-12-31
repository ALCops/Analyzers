report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            UseTemporary = true;
        }
    }
}

reportextension 50100 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                [|MyDataItem.Validate(MyField, 1)|];
                [|MyDataItem.Insert(true)|];
            end;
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
