codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
    begin
        if [|MyRecordRef.Count() = 0|] then;
    end;
}
