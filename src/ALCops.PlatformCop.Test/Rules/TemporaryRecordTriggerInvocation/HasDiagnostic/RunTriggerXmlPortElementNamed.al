xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                UseTemporary = true;

                trigger OnAfterInitRecord()
                begin
                    [|MyElement.Validate(MyField, 1)|];
                    [|MyElement.Insert(true)|];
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
    }
}
