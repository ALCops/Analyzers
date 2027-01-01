page 50100 MyPage
{
    SourceTable = MyTable;

    local procedure MyProcedure()
    var
        Rec: Record MyTable;
    begin
        [|Rec.SetLoadFields(Rec.Description)|];
        Rec.FindFirst();
        Delete();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
