xmlport 50100 MyXmlPort
{
    requestpage
    {
        SourceTable = MyTable;
        SourceTableTemporary = true;

        trigger OnOpenPage()
        begin
            [|Rec.Validate(MyField, 1)|];
            [|Rec.Insert(true)|];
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
