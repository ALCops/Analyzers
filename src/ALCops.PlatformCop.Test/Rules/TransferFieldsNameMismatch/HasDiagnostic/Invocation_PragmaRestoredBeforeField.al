codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        FromRec: Record MyTableA;
        ToRec: Record MyTableB;
    begin
        [|ToRec.TransferFields(FromRec)|];
    end;
}

table 50100 MyTableA
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        #pragma warning disable PC0021
        field(2; MyFieldA; Integer) { }
        #pragma warning restore PC0021
        [|field(3; OtherFieldA; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyFieldB; Integer) { }
        [|field(3; OtherFieldB; Integer) { }|]
    }
}
