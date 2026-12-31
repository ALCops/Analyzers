report 50100 MyReport
{
    ProcessingOnly = true;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            trigger OnPreDataItem()
            begin
                MyDataItem.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
                MyDataItem.SetAutoCalcFields([|MyDataItem.MyFlowField|], [|MyDataItem.MyBlobField|]);
            end;
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; MyFlowField; Integer)
        {
            FieldClass = FlowField;
        }
        field(3; MyBlobField; Blob) { }
    }
}
