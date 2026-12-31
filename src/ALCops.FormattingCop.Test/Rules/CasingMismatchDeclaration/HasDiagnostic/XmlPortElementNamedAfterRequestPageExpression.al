table 50100 MyTable
{
    fields
    {
        field(1; Amount; Decimal) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(amount) { }
    }

    requestpage
    {
        SourceTable = MyTable;

        layout
        {
            area(Content)
            {
                field(MyControl; [|amount|]) { }
            }
        }
    }
}
