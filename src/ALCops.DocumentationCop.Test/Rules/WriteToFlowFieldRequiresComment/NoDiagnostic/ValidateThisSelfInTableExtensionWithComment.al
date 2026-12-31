tableextension 50101 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        // Comment
        this.Validate([|MyFlowField|], false);

        this.Validate([|MyFlowField|], false); // Comment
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
