xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
        }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            [|Rec.SetRange(MyField, '<>%1', 'test')|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
