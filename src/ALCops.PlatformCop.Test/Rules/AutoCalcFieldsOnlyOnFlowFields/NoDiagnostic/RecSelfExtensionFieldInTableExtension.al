tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Integer) { }
        field(50101; MyExtFlowField; Integer)
        {
            FieldClass = FlowField;
        }
        field(50102; MyExtBlobField; Blob) { }
    }

    procedure MyProcedure()
    begin
        Rec.SetAutoCalcFields([|MyExtFlowField|], [|MyExtBlobField|]);
        Rec.SetAutoCalcFields([|Rec.MyExtFlowField|], [|Rec.MyExtBlobField|]);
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
