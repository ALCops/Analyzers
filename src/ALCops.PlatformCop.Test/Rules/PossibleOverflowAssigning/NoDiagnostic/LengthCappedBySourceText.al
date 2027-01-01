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
        MyTable.Get([|CopyStr(MyText5, 1, StrLen(MyLongText))|]);
        MyTable.Get([|CopyStr(MyText5, 1, MyLength)|]);
        MyTable.Get([|CopyStr(MyText5, 1, 20)|]);
        MyTable.Get([|CopyStr(MyText5, 1, MaxStrLen(MyText50))|]);
        MyTable.Get([|CopyStr((MyText5), 1, MyLength)|]);
        MyTable.Get([|MyText5.Substring(1, MyLength)|]);
        MyTable.Validate(MyField, [|CopyStr(MyText5, 1, MyLength)|]);

        // A longer source text leaves the length argument in charge
        MyTable.Get([|CopyStr(MyText50, 1, 10)|]);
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