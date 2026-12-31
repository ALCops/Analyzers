codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyRecordRef: RecordRef;
        MyFieldRef: FieldRef;
        MyFilter: Code[10];
        MyLongCode: Code[20];
    begin
        MyRecordRef.Open(Database::MyTable);
        MyFieldRef := MyRecordRef.Field(2);
        MyFieldRef.SetFilter(MyFilter, '%1', [|MyLongCode|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyLongField; Code[20]) { }
    }
}
