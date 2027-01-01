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
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, MaxStrLen(MyTable.MyField) - 3) + '...'|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, (MaxStrLen(MyTable.MyField) - (3))) + '...'|]);
        MyTable.Validate(MyField, [|MyLongText.Substring(1, MaxStrLen(MyTable.MyField) - 3) + '...'|]);
        MyTable.Validate(MyField, [|PadStr(MyLongText, MaxStrLen(MyTable.MyField) - 3) + '...'|]);
        MyTable.SetFilter(MyField, '%1', [|CopyStr(MyLongText, 1, MaxStrLen(MyTable.MyField) - 1) + '*'|]);
        MyTable.Get([|CopyStr(MyLongText, 1, MaxStrLen(MyTable."No.") - 3) + '...'|]);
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