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
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) - 1)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText11) - 1)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, (StrLen(MyText10) - (1)))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) - 0)|]);
        MyTable.Get([|PadStr(MyLongText, StrLen(MyText10) - 1)|]);
        MyTable.Get([|MyLongText.Substring(1, StrLen(MyText10) - 1)|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, StrLen(MyText10) - 1)|]);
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