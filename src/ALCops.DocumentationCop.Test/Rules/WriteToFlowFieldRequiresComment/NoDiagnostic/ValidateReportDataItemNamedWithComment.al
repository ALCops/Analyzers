report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                // Comment
                MyDataItem.Validate([|MyFlowField|], false);

                MyDataItem.Validate([|MyFlowField|], false); // Comment
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Boolean)
        {
            FieldClass = FlowField;
        }
    }
}
