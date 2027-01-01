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
        MyTable.Get([|CopyStr(MyText50, 1, MyLength)|]);
        MyTable.Get([|CopyStr(MyText50, 1, 20)|]);
        MyTable.Get([|MyText50.Substring(1, MyLength)|]);

        // PadStr fills up to the length, so a short source text does not limit the result
        MyTable.Get([|PadStr(MyText5, MyLength)|]);
        MyTable.Get([|PadStr(MyText5, 20)|]);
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