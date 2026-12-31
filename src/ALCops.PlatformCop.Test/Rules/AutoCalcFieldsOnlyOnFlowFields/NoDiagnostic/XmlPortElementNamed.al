xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnPreXmlItem()
                begin
                    MyElement.SetAutoCalcFields([|MyFlowField|], [|MyBlobField|]);
                    MyElement.SetAutoCalcFields([|MyElement.MyFlowField|], [|MyElement.MyBlobField|]);
                end;
            }
        }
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
