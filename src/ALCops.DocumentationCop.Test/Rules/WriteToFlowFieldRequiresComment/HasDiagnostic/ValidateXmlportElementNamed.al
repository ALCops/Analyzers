xmlport 50100 MyXmlport
{
    schema
    {
        tableelement(MyElement; MyTable)
        {
            trigger OnAfterGetRecord()
            begin
                MyElement.Validate([|MyFlowField|], false);
            end;
        }
    }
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
