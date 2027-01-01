codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLongText: Text;
        MyLongCode: Code[20];
        MyVariant: Variant;
        MyCodes: array[2] of Code[10];
    begin
        MyTable.SetFilter(MyField, '%1|%2', MyVariant, [|MyLongText|]);
        MyTable.SetFilter(MyField, '%1|%2', MyCodes[1], [|MyLongText|]);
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
