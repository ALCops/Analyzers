codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text; MyOtherText: Text)
    var
        MyTable: Record MyTable;
    begin
        MyTable.Get([|CopyStr(MyLongText, 1, (StrLen(MyOtherText)))|]);
        MyTable.Get([|PadStr(MyLongText, (StrLen(MyOtherText)))|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
    }
}
