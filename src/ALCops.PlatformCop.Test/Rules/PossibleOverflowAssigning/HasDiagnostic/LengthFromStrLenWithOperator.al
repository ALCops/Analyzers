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
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText50) - 1)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyLongText) - 1)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) + 1)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) * 2)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) - MyLength)|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10) - (-5))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, MyLength - 1)|]);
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