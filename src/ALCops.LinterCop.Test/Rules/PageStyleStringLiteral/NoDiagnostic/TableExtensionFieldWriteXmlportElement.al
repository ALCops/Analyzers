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
                    MyElement.MyExtField := [|'Standard'|];
                end;
            }
        }
    }
}

tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
