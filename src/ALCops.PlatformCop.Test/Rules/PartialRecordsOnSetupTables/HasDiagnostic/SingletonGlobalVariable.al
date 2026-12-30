codeunit 50100 MyCodeunit
{
    var
        MySetup: Record MySetup;

    procedure MyProcedure()
    begin
        [|MySetup.SetLoadFields(Description)|];
        MySetup.GetRecordOnce();
        Message(MySetup.Description);
    end;
}

table 50100 MySetup
{
    fields
    {
        field(1; ID; Integer) { }
        field(2; Description; Text[100]) { }
        field(3; Amount; Decimal) { }
    }

    keys
    {
        key(PK; ID) { }
    }

    var
        RecordHasBeenRead: Boolean;

    procedure GetRecordOnce()
    begin
        if RecordHasBeenRead then
            exit;
        Get();
        RecordHasBeenRead := true;
    end;
}