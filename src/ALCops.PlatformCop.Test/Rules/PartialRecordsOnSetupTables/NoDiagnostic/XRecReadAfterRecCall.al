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

    procedure MyProcedure()
    begin
        [|Rec.SetLoadFields(Description)|];
        xRec.Get();
        Message(xRec.Description);
    end;
}