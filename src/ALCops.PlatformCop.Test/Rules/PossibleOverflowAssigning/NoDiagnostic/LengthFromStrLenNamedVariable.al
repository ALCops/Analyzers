codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text; MyParameter: Text[10]) MyReturnValue: Code[10]
    var
        MyTable: Record MyTable;
        MyText5: Text[5];
        MyText10: Text[10];
        MyText50: Text[50];
    begin
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyText10))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, (StrLen(MyText10)))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen((MyText10)))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyParameter))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyReturnValue))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(GetBoundedText()))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, StrLen(MyTable.MyField))|]);
        MyTable.Get([|PadStr(MyLongText, StrLen(MyText10))|]);
        MyTable.Get([|PadStr(MyLongText, (StrLen(MyText10)))|]);
        MyTable.Get([|MyLongText.Substring(1, StrLen(MyText10))|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, StrLen(MyText10))|]);
        MyTable.SetFilter(MyField, '%1', [|CopyStr(MyLongText, 1, StrLen(MyText10))|]);

        // The result is never longer than the source text
        MyTable.Get([|CopyStr(MyText5, 1, StrLen(MyText50))|]);
        MyTable.Get([|MyText5.Substring(1, StrLen(MyText50))|]);
    end;

    local procedure GetBoundedText(): Text[10]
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