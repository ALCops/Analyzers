codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLongText: Text;
        MyLongCode: Code[20];
    begin
        MyTable.Get([|CopyStr(MyLongText, 1, (10))|]);
        MyTable.Get([|CopyStr(MyLongText, 1, (MaxStrLen(MyTable.MyField)))|]);
        MyTable.Get([|PadStr(MyLongText, ((10)))|]);
        MyTable.Validate(MyField, [|CopyStr(MyLongText, 1, (MaxStrLen(MyTable.MyField)))|]);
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
