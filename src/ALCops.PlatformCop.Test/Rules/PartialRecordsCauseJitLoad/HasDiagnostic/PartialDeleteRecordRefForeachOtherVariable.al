codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyRecordRefs: List of [RecordRef])
    var
        MyRecordRef: RecordRef;
        OtherRecordRef: RecordRef;
        MyCount: Integer;
    begin
        MyRecordRef.Open(Database::MyTable);
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
        foreach OtherRecordRef in MyRecordRefs do
            MyCount += 1;
        MyRecordRef.Delete();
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
