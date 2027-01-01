codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetups: array[2] of Record MySetup;
    begin
        [|MySetups[1].SetLoadFields(Description)|];
        MySetups[1].Get();
        Message(MySetups[1].Description);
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