codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
#if CLEAN25
        MyRecord.SetRange(MyField);
#endif
        MyRecord.SetFilter(MyField, StrSubstNo('*%1*', MyValue));
#if CLEAN25
        MyRecord.SetRange(MyField);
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