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
                    Message('Start');
                    [|MyElement|].FieldError(MyElement."No.");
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
    }
}
