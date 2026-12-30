tableextension 50101 MySetupExt extends MySetup
{
    fields
    {
        field(50100; MyExtField; Text[50]) { }
    }

    procedure MyExtProcedure()
    begin
        [|this.SetLoadFields(Description)|];
        this.Get();
        Message(this.Description);
    end;
}

table 50100 MySetup
{
    fields
    {
        field(1; "Primary Key"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Primary Key") { }
    }
}