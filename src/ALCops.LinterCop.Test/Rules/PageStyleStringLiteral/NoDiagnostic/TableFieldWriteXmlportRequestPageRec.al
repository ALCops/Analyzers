xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root) { }
    }

    requestpage
    {
        SourceTable = MyTable;

        trigger OnOpenPage()
        begin
            Rec.MyField := [|'Standard'|];
            MyField := [|'Standard'|];
            this.Rec.MyField := [|'Standard'|];
        end;
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}
