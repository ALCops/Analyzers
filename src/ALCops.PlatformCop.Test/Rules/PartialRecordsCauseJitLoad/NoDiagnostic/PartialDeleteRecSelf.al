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

    procedure MyProcedure()
    begin
        [|Rec.SetLoadFields(Rec.Description)|];
        Rec.FindFirst();
        Rec.Delete();
    end;
}
