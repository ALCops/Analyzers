codeunit 50100 MyCodeunit
{
    [TryFunction]
    procedure TryWork()
    begin
        [|GetRecord().Insert()|];
    end;

    local procedure GetRecord() MyRecord: Record MyTable
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
