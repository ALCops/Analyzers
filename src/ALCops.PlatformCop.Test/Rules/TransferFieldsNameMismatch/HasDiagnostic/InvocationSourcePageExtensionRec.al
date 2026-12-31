page 50100 MyPage
{
    SourceTable = MyTableB;
}

pageextension 50100 MyPageExtension extends MyPage
{
    procedure MyProcedure()
    var
        ToRec: Record MyTableA;
    begin
        [|ToRec.TransferFields(Rec)|];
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
