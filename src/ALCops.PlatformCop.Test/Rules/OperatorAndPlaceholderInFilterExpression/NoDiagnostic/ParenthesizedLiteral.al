codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecord: Record MyTable;
        MyRecordRef: RecordRef;
        MyFieldRef: FieldRef;
    begin
        MyRecord.SetFilter(MyField, ([|'%1'|]), MyValue);
        MyRecord.SetFilter(MyField, ([|'%1'|] /* exact match? */), MyValue);
        MyRecord.SetFilter(MyField, '%1', ([|'*%1*'|]));
        MyFieldRef := MyRecordRef.Field(1);
        MyFieldRef.SetFilter('%1', ([|'*%1*'|]));
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}