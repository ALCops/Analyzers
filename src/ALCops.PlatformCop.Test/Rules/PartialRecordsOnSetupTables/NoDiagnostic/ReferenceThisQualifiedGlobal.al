codeunit 50100 MyCodeunit
{
    var
        MyReference: Record MyReference;

    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|this.MyReference.SetLoadFields(Description)|];
        this.MyReference.Get('A');
        MyReference.Get('B');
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