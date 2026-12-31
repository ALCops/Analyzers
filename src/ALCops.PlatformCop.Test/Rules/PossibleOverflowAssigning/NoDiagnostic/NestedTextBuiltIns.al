codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyCode10: Code[10];
        MyCode20: Code[20];
        MyLongText: Text;
    begin
        MyTable.Validate(MyField, [|UpperCase(DelChr(MyCode10, '<>'))|]);
        MyTable.Validate(MyField, [|UpperCase((DelChr(MyCode10, '<>')))|]);
        MyTable.Validate(MyField, [|LowerCase(CopyStr(MyLongText, 1, 10))|]);
        MyTable.Validate(MyField, [|IncStr(UpperCase(DelChr(MyCode10, '<>')))|]);
        MyTable.Get([|UpperCase(DelChr(MyCode10, '<>'))|]);
        MyTable.SetFilter(MyField, '%1', [|UpperCase(DelChr(MyCode10, '<>'))|]);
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
