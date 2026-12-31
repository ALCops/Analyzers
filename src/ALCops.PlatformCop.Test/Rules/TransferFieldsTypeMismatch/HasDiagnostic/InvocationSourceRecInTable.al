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

    procedure MyProcedure()
    var
        ToRec: Record MyTableA;
    begin
        [|ToRec.TransferFields(Rec)|];
    end;
}
