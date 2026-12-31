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
                    MyElement.SetRange(MyField, [|'Standard'|]);
                    MyElement.SetStyle([|'Standard'|]);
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

    procedure SetStyle(NewStyle: Text)
    begin
    end;
}
