xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = MyTable;
        SourceTableTemporary = true;

        [TryFunction]
        procedure TryWork()
        begin
            [|Rec.Insert()|];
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
