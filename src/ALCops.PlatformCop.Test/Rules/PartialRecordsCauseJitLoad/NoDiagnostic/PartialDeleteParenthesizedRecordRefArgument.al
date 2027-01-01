codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
    begin
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
        Reload((MyRecordRef));
        MyRecordRef.Delete();
    end;

    local procedure Reload(MyRecordRef: RecordRef)
    begin
        MyRecordRef.SetLoadFields();
        MyRecordRef.FindFirst();
    end;
}
