report 50100 MyReport
{
    requestpage
    {
        SourceTable = MySetup;

        trigger OnOpenPage()
        begin
            [|this.Rec.SetLoadFields(Description)|];
            this.Rec.Get();
            Message(this.Rec.Description);
        end;
    }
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