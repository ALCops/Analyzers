xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Rec.SetAutoCalcFields(MyFlowField, [|MyField|]);
            Rec.SetAutoCalcFields([|Rec.MyField|]);
        end;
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
