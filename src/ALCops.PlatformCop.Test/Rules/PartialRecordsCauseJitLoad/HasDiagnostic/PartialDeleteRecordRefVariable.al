codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
    begin
        [|MyRecordRef.SetLoadFields(2)|];
        MyRecordRef.FindFirst();
        MyRecordRef.Delete();
    end;
}
