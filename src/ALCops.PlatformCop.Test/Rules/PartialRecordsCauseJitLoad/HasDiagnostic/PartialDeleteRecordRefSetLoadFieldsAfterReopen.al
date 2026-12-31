codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
    begin
        MyRecordRef.Open(Database::MyTable);
        MyRecordRef.SetLoadFields(1);
        MyRecordRef.FindFirst();
        MyRecordRef.Close();
        MyRecordRef.Open(Database::MyTable);
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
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
