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
        #pragma warning disable PC0020
        field(2; MyField; Integer) { }
        #pragma warning restore PC0020
        [|field(3; OtherField; Integer) { }|]
    }
}

table 50101 MyTableB
{
    fields
    {
        field(1; "Primary Key"; Code[20]) { }
        field(2; MyField; Boolean) { }
        [|field(3; OtherField; Boolean) { }|]
    }
}
