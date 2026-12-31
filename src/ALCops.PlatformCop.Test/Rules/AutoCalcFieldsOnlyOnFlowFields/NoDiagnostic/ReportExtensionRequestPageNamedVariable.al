report 50100 MyReport
{
    ProcessingOnly = true;
}

reportextension 50100 MyReportExt extends MyReport
{
    requestpage
    {
        trigger OnOpenPage()
        var
            MyTable: Record MyTable;
        begin
            MyTable.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
            MyTable.SetAutoCalcFields([|MyTable.MyFlowField|], [|MyTable.MyBlobField|]);
        end;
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
