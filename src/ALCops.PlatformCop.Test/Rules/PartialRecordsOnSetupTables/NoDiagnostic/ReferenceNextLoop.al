codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        if MyReference.FindSet() then
            repeat
                Message(MyReference.Description);
            until MyReference.Next() = 0;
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