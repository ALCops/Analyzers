codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork(Flag: Boolean)
    var
        MyRecord: Record MyTable;
        Done: Boolean;
    begin
        Done := Flag ? [|MyRecord.Insert()|] : false;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
