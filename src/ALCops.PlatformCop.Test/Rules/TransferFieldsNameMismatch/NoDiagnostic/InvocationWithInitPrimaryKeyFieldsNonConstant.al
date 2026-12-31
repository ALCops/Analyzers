codeunit 50100 MyCodeunit
{
    procedure MyProcedure(InitPK: Boolean)
    var
        FromRec: Record MyTableA;
        ToRec: Record MyTableB;
    begin
        [|ToRec.TransferFields(FromRec, InitPK)|];
    end;
}

table 50100 MyTableA
{
    fields
    {
        [|field(1; "Primary Key"; Code[20]) { }|]
        field(2; MyFieldA; Integer) { }
    }
}

table 50101 MyTableB
{
    fields
    {
        [|field(1; "Other Key"; Code[20]) { }|]
        field(2; MyFieldA; Integer) { }
    }
}
