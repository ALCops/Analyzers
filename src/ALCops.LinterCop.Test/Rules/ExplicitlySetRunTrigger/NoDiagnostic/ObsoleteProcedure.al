codeunit 50100 MyCodeunit
{
    [Obsolete('Use another procedure.', '1.0')]
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.[|Modify|]();
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
