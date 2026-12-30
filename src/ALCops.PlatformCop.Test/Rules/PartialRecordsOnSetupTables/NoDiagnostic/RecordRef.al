codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
    begin
        MyRecordRef.Open(Database::MySetup);
        [|MyRecordRef.SetLoadFields(2)|];
        if MyRecordRef.FindFirst() then
            Message(Format(MyRecordRef.RecordId()));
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