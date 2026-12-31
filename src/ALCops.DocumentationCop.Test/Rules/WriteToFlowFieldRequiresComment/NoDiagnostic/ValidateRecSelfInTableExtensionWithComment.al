tableextension 50101 MyTableExtension extends MyTable
{
    fields
    {
        field(50100; MyExtensionFlowField; Boolean)
        {
            FieldClass = FlowField;
        }
    }

    procedure MyProcedure()
    begin
        // Comment
        Rec.Validate([|MyFlowField|], false);

        Rec.Validate([|MyExtensionFlowField|], false); // Comment
    end;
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
