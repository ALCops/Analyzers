reportextension 50101 MyReportExtension extends MyReport
{
    dataset
    {
        modify(MyDataItem)
        {
            trigger OnAfterAfterGetRecord()
            begin
                MyDataItem.[|"My Filter"|] := '1';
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
        field(2; "My Filter"; Code[10])
        {
            FieldClass = FlowFilter;
        }
    }
}
