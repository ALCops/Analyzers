report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            dataitem(MyNestedDataItem; MyNestedTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|Modify|]();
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

table 50101 MyNestedTable
{
    fields
    {
        field(1; MyNestedField; Integer) { }
    }
}
