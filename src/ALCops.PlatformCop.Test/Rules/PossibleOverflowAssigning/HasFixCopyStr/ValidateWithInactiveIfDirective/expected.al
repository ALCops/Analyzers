codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLabelLbl: Label 'My Label';
    begin
#if CLEAN25
            // Disabled
#endif
        MyTable.Validate(
            MyField,
#if CLEAN25
            // Disabled
#endif
            Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(MyTable.MyField))
#if CLEAN25
            // Disabled
#endif
            );
#if CLEAN25
            // Disabled
#endif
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
