xmlport 50100 MyXmlPort
{
    requestpage
    {
        SourceTable = MyTableA;

        trigger OnOpenPage()
        var
            FromRec: Record MyTableB;
        begin
            [|Rec.TransferFields(FromRec)|];
        end;
    }
}

table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyField; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyField; Boolean) { }|]
    }
}
