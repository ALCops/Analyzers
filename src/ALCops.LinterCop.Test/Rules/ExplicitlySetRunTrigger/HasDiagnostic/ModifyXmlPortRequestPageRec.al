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
            Rec.[|Modify|]();
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
