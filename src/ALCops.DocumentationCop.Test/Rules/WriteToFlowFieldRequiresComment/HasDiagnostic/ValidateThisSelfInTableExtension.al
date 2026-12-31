tableextension 50101 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        this.Validate([|MyFlowField|], false);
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
