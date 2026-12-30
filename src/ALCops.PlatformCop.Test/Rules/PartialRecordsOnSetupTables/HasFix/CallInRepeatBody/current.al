codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MySetup: Record MySetup;
        Counter: Integer;
    begin
        repeat
            [|MySetup.SetLoadFields(Description)|];
            MySetup.Get();
            Message(MySetup.Description);
            Counter += 1;
        until Counter = 3;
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