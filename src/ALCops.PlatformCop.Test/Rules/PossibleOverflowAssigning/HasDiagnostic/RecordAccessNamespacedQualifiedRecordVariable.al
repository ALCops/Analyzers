namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
        MyLabelLbl: Label 'My Label';
    begin
        MyTable.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
        MyTable.Validate(MyField, [|MyTable.MyLongField|]);
        MyTable.SetFilter(MyField, '<>%1', [|MyTable.MyLongField|]);
        MyTable.MyField := [|MyLabelLbl|];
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
