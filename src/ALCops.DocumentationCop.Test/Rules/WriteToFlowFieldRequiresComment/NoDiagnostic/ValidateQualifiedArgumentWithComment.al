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

    procedure MyProcedure()
    begin
        // Comment
        Rec.Validate([|Rec.MyFlowField|], false);

        Rec.Validate([|Rec.MyFlowField|], false); // Comment
    end;
}
