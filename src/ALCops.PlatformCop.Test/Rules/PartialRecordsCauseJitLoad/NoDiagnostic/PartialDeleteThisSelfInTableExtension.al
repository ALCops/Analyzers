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

tableextension 50101 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|this.SetLoadFields(Description)|];
        this.FindFirst();
        this.Delete();
    end;
}
