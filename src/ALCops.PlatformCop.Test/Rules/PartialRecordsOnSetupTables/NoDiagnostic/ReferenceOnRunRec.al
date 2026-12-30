codeunit 50100 MyCodeunit
{
    TableNo = MyReference;

    trigger OnRun()
    begin
        [|Rec.SetLoadFields(Description)|];
        Rec.Find();
        Message(Rec.Description);
    end;
}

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
}