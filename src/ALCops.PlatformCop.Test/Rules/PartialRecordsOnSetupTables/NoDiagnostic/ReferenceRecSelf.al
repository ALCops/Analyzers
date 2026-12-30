table 50100 MyReference
{
    fields
    {
        field(1; "Code"; Code[10]) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; "Code") { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetLoadFields(Description)|];
        Rec.Get('A');
        Message(Description);
    end;
}