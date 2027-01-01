xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MySetup)
            {
                UseTemporary = true;

                trigger OnPreXmlItem()
                begin
                    [|MyElement.SetLoadFields(Description)|];
                    MyElement.Get();
                    Message(MyElement.Description);
                end;
            }
        }
    }
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}