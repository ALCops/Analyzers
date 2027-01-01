codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    var
        MyRecord: Record MyTable;
    begin
        [|MyRecord.Modify := true|];
        [|MyRecord.Delete := true|];
        [|MyRecord.DeleteAll := true|];
        [|MyRecord.DeleteLink := 1|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
