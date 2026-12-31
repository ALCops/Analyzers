codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLabelLbl: Label 'My Label';
    begin
        with MyTable do begin
            Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
            Validate(MyField, [|MyLongField|]);
            SetFilter(MyField, '<>%1', [|MyLongField|]);
            MyField := [|MyLabelLbl|];
        end;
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
