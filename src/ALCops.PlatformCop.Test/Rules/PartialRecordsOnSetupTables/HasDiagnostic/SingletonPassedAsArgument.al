codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetup: Record MySetup;
    begin
        [|MySetup.SetLoadFields(Description)|];
        MySetup.Get();
        Show(MySetup);
    end;

    local procedure Show(var MySetup: Record MySetup)
    begin
        Message(MySetup.Description);
    end;
}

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
}