codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyLongText: Text)
    var
        MyTable: Record MyTable;
        MyText50: Text[50];
    begin
        MyTable.Get([|'A' + CopyStr(MyLongText, 1, StrLen(MyText50))|]);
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