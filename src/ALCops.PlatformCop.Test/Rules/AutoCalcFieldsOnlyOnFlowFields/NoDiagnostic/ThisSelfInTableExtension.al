tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Integer) { }
        field(50101; MyExtFlowField; Integer)
        {
            FieldClass = FlowField;
        }
    }

    procedure MyProcedure()
    begin
        this.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
        this.SetAutoCalcFields([|this.MyFlowField|], [|this.MyBlobField|]);
    end;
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
