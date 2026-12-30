codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        if MyReference.FindSet() then
            repeat
                Message(MyReference.Description);
            until MyReference.Next() = 0;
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