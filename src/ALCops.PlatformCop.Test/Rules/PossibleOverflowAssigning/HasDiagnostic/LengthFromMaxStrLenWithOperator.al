codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text; MySuffix: Text[3])
    var
        MyTable: Record MyTable;
        MyCode5: Code[5];
        MyText10: Text[10];
        MyText12: Text[12];
        MyText50: Text[50];
    begin
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyTable.MyField) - 2) + '...'|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyText50) - 3)|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyLongText) - 3)|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyTable.MyField) + 3)|]);

        // The suffix length is known at runtime only
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyTable.MyField) - StrLen(MySuffix)) + MySuffix|]);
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