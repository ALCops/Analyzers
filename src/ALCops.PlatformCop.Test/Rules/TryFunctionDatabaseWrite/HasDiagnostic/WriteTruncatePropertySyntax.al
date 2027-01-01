codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyRecord: Record MyTable;
    begin
        [|MyRecord.Truncate := true|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
