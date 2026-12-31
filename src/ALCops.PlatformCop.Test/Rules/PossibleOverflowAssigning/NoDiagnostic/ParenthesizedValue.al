codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyCode: Code[10];
        MyShortCode: Code[5];
    begin
        MyTable.Get([|(MyCode)|]);
        MyTable.Get([|('ABC' + MyShortCode)|]);
        MyTable.Validate(MyField, [|(MyCode)|]);
        MyTable.SetFilter(MyField, '<>%1', [|(MyCode)|]);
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
