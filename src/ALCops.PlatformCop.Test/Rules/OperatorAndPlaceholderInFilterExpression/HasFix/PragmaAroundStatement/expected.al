codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
#pragma warning disable AL0432
        MyRecord.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
#pragma warning restore AL0432
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}