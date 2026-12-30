codeunit 50100 MyCodeunit
{
    var
        MySetup: Record MySetup;

    procedure MyProcedure()
    begin
        [|MySetup.SetLoadFields(Description)|];
    end;

    procedure MyOtherProcedure()
    begin
        MySetup.Get();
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