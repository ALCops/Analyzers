codeunit 50100 MyCodeunit
{
    var
        MyReference: Record MyReference;

    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.Get('A');
        if this.MyReference.FindSet() then
            repeat
                Message(this.MyReference.Description);
            until this.MyReference.Next() = 0;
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