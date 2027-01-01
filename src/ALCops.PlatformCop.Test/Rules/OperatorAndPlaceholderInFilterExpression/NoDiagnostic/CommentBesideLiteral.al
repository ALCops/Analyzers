codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(MyField, [|'%1'|] /* exact match? */, MyValue);
        MyRecord.SetFilter(MyField, [|'A*'|] /* not %1 */, MyValue);
        MyRecord.SetFilter(MyField,
            // not '*%1*' or '@%1'
            [|'%1'|], MyValue);
        MyRecord.SetFilter(MyField,
            // not %1
            [|'A*'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}