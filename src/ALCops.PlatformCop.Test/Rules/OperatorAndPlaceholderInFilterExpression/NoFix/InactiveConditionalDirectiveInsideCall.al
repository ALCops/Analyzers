codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(MyField, [|'*%1*'|],
#if CLEAN25
            MyRecord.MyField
#else
            MyValue
#endif
        );
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}