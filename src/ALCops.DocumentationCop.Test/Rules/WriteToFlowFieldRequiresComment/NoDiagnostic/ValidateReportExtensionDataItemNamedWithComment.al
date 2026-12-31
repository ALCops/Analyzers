reportextension 50101 MyReportExtension extends MyReport
{
    dataset
    {
        add(MyDataItem)
        {
            column(MyField; MyField) { }
        }
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                // Comment
                MyDataItem.Validate([|MyFlowField|], false);

                MyDataItem.Validate([|MyFlowField|], false); // Comment
            end;
        }
    }
}

report 50100 MyReport
{
    dataset
    {
        dataitem(MyDataItem; MyTable) { }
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
