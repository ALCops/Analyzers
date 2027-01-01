codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text; MyLength: Integer)
    var
        MyTable: Record MyTable;
        MyText5: Text[5];
        MyText10: Text[10];
        MyText11: Text[11];
        MyText50: Text[50];
    begin
        MyTable.Get([|MyLongText + CopyStr(MyLongText, 1, StrLen(MyText5)) + MyLongText|]);
        MyTable.Get([|MyLongText + MyText5 + MyLongText|]);
        MyTable.Get([|MyLongText + MyLongText|]);
        MyTable.Validate(MyField, [|MyLongText + MyText5 + MyLongText|]);
        MyTable.SetFilter(MyField, '%1', [|MyLongText + MyText5 + MyLongText|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
    }
}