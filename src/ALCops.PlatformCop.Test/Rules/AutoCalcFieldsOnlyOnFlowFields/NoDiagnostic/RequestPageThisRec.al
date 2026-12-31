report 50100 MyReport
{
    ProcessingOnly = true;

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            this.Rec.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
            this.Rec.SetAutoCalcFields([|this.Rec.MyFlowField|], [|this.Rec.MyBlobField|]);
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
