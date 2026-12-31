codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FromRec: array[2] of Record MyTableB;
        ToRec: array[2] of Record MyTableA;
    begin
        [|ToRec[1].TransferFields(FromRec[1])|];
    end;
}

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
}
