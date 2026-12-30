codeunit 50100 MyCodeunit
{
    var
        MyReference: Record MyReference;

    procedure MyProcedure()
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.Get('A');
        Message(MyReference.Description);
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