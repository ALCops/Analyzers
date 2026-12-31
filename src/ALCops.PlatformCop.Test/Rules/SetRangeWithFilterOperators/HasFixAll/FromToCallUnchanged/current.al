codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        [|MyRecord.SetRange(MyField, '<>%1', 'test')|];
        [|MyRecord.SetRange(MyField, 'A*', 'B*')|];
        [|MyRecord.SetRange(MyField, 'A..B')|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
