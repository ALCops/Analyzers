xmlport 50000 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                UseTemporary = true;

                fieldelement(MyField; MyElement.MyField) { }

                trigger OnBeforeInsertRecord()
                begin
                    [|MyElement.FindFirst();|]
                    [|MyElement.Insert();|]
                    [|MyElement.Modify();|]
                    [|MyElement.Delete();|]
                end;
            }
        }
    }
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
