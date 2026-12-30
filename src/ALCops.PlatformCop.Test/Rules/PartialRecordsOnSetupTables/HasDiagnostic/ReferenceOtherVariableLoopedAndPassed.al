codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
        Other: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.Get('A');
        if Other.FindSet() then
            repeat
                Show(Other);
            until Other.Next() = 0;
        Message(MyReference.Description);
    end;

    local procedure Show(MyReference: Record MyReference)
    begin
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