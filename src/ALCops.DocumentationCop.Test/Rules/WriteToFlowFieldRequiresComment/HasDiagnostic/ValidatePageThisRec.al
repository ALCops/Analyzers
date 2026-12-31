page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnOpenPage()
    begin
        this.Rec.Validate([|MyFlowField|], false);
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
