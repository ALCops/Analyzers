table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyField; Integer) { }
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyField; Boolean) { }
    }

    procedure MyProcedure()
    var
        FromRec: Record MyTableA;
        ToRec: Record MyTableC;
    begin
        [|ToRec.TransferFields(FromRec)|];
    end;
}

table 50102 MyTableC
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyField; Integer) { }
    }
}
