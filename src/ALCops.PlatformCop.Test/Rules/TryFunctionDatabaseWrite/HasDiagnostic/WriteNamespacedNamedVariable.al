namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        [|MyRecord.Insert()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
