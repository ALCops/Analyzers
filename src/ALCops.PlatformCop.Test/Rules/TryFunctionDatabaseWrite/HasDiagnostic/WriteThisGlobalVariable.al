codeunit 50100 MyCodeunit
{
    var
        MyRecord: Record MyTable;

    [TryFunction]
    procedure TryWork()
    begin
        [|this.MyRecord.Insert()|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
