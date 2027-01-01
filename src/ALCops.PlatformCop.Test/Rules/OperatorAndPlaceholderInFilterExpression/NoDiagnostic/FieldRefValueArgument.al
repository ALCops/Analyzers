codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyValue: Text)
    var
        MyRecordRef: RecordRef;
        MyFieldRef: FieldRef;
    begin
        MyFieldRef := MyRecordRef.Field(1);
        MyFieldRef.SetFilter('%1', [|'*%1*'|]);
        MyFieldRef.SetFilter('%1|%2', [|'*%1*'|], MyValue);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Text[50]) { }
    }
}