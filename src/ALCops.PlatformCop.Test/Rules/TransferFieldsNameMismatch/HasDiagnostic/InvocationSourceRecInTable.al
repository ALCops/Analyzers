table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldA; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        [|field(2; MyFieldB; Integer) { }|]
    }

    procedure MyProcedure()
    var
        ToRec: Record MyTableA;
    begin
        [|ToRec.TransferFields(Rec)|];
    end;
}
