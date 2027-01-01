codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
    begin
        MyRecord.SetFilter(MyField, [|'*%1*'|],
#pragma warning disable AL0432
            MyValue
#pragma warning restore AL0432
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