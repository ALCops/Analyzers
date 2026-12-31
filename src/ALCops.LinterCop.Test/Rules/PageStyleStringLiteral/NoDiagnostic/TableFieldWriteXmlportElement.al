xmlport 50100 MyXmlport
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
                    MyElement.MyField := [|'Standard'|];
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
