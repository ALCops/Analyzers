pageextension 50101 MyPageExtension extends MyPage
{
    trigger OnOpenPage()
    begin
        // Comment
        Rec.Validate([|MyFlowField|], false);

        Rec.Validate([|MyFlowField|], false); // Comment
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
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
