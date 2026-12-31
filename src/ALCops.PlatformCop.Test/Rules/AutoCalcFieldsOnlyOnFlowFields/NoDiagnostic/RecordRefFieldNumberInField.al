codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyFieldSetup: Record MyFieldSetup; MyRecordRef: RecordRef)
    begin
        MyRecordRef.SetAutoCalcFields([|MyFieldSetup."Field No."|]);
    end;
}

table 50100 MyFieldSetup
{
    fields
    {
        field(1; "Field No."; Integer) { }
    }
}
