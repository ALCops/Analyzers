codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
        MyVariant: Variant;
    begin
        MyRecordRef.Open(Database::MyTable);
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
        MyVariant := MyRecordRef;
        Reload(MyVariant);
        MyRecordRef.Delete();
    end;

    local procedure Reload(MyVariant: Variant)
    var
        MyRecordRef: RecordRef;
    begin
        MyRecordRef := MyVariant;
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
