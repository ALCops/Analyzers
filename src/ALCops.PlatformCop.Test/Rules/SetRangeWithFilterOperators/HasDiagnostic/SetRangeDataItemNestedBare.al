report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            dataitem(MyNestedDataItem; MyNestedTable)
            {
                trigger OnPreDataItem()
                begin
                    [|SetRange(MyNestedField, '<>%1', 'test')|];
                end;
            }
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

table 50101 MyNestedTable
{
    fields
    {
        field(1; MyNestedField; Code[20]) { }
    }
}
