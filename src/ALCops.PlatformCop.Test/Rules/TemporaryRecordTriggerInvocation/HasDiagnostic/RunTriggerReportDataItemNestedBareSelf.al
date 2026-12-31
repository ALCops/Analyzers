report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            dataitem(MyNestedDataItem; MyTable)
            {
                UseTemporary = true;

                trigger OnAfterGetRecord()
                begin
                    [|Validate(MyField, 1)|];
                    [|Insert(true)|];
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
