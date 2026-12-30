codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetup: Record MySetup;
    begin
        [|MySetup.SetLoadFields(Description)|];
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
/*EOD*/
codeunit 50101 MyOtherCodeunit
{
    procedure MyProcedure()
    var
        MyReference: Record MyReference;
    begin
        [|MyReference.SetLoadFields(Description)|];
        MyReference.Get('A');
        Message(MyReference.Description);
    end;
}

table 50101 MyReference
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