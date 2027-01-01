codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.FindFirst();
        Message(MyReference.Description);
        else
            Message(GetText(MyReference));
    end;

    local procedure GetText(MyReference: Record MyReference): Text
    begin
        exit(MyReference.Description);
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