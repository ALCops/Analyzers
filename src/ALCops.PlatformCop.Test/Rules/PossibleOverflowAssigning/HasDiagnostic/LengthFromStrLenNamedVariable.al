codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text; MyOtherText: Text; MyParameter: Text[50]) MyReturnValue: Text[50]
    var
        MyTable: Record MyTable;
        MyHelper: Codeunit MyHelper;
        MyText5: Text[5];
        MyText10: Text[10];
        MyText50: Text[50];
    begin
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText50))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, (StrLen(MyText50)))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyTable.MyLongField))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyParameter))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyReturnValue))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(GetBoundedText()))|]);
        MyTable.Get([|PadStr(MyLongText, StrLen(MyText50))|]);
        MyTable.Get([|MyLongText.Substring(1, StrLen(MyText50))|]);
        MyTable.Validate(MyShortField, [|CopyStr(MyLongText, 1, StrLen(MyText10))|]);

        // PadStr fills up to the length, so a short source text does not limit the result
        MyTable.Get([|PadStr(MyText5, StrLen(MyText50))|]);

        // No declared length to read
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyOtherText))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyOtherText + MyText10))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, GetLength(MyText10))|]);
        MyTable.Get([|PadStr(MyLongText, GetLength(MyText10))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, MyHelper.StrLen(MyText10))|]);
    end;

    local procedure GetBoundedText(): Text[50]
    begin
    end;

    local procedure GetLength(MyText: Text): Integer
    begin
    end;
}

codeunit 50101 MyHelper
{
    procedure StrLen(MyText: Text[10]): Integer
    begin
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyShortField; Code[5]) { }
        field(4; MyLongField; Text[50]) { }
    }
}