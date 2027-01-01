codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
        OtherRecordRef: RecordRef;
    begin
        MyRecordRef.Open(Database::MyTable);
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
        OtherRecordRef := MyRecordRef;
        Reload(OtherRecordRef);
        MyRecordRef.Delete();
    end;

    local procedure Reload(MyRecordRef: RecordRef)
    begin
        MyRecordRef.SetLoadFields();
        MyRecordRef.FindFirst();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[20]) { }
        field(2; Description; Text[100]) { }
    }

    keys
    {
        key(PK; "No.") { Clustered = true; }
    }
}
