report 50100 MyObject
{
    requestpage
    {
        SourceTable = MyTable;

        local procedure MyProcedure()
        begin
            [|this.Rec.SetLoadFields(Description)|];
            this.Rec.FindFirst();
            this.Rec.Delete();
        end;
    }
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
