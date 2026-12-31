xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                fieldelement(MyField; MyElement.MyField) { }

                trigger OnBeforeInsertRecord()
                begin
                    MyElement.[|Modify|]();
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
