xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|MyElement.SetLoadFields(MyElement.Description)|];
                    MyElement.FindFirst();
                    MyElement.Delete();
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
