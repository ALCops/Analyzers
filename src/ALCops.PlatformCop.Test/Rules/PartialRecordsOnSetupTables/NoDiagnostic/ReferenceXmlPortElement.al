xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyReference)
            {
                trigger OnPreXmlItem()
                begin
                    [|MyElement.SetLoadFields(Description)|];
                    MyElement.Get('A');
                    Message(MyElement.Description);
                end;
            }
        }
    }
}

table 50100 MyReference
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }
}