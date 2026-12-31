codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.Modify(1);
        MyRecord.Delete(true, true);
        MyRecord.ModifyAll(MyField, 42, 1);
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
