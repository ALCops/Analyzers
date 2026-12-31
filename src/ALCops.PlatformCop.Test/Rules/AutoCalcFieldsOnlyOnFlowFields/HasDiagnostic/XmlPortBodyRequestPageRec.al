xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; OtherTable)
            {
                trigger OnPreXmlItem()
                begin
                    Rec.SetAutoCalcFields(MyFlowField, [|MyField|]);
                    Rec.SetAutoCalcFields([|Rec.MyField|]);
                end;
            }
        }
    }

    requestpage
    {
        SourceTable = MyTable;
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

table 50101 OtherTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
