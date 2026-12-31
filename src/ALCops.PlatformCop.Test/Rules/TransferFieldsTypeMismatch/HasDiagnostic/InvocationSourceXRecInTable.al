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

    trigger OnModify()
    var
        ToRec: Record MyTableA;
    begin
        [|ToRec.TransferFields(xRec)|];
    end;
}
