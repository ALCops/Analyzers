codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyRecordRef: RecordRef;
    begin
        [|MyRecordRef.Insert()|];
        [|MyRecordRef.DeleteAll()|];
    end;
}
