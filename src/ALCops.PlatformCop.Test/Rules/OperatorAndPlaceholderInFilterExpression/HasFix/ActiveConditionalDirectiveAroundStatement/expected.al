codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
#if not CLEAN25
        MyRecord.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
#endif
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}