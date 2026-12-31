codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLongCodeA: Code[20];
        MyLongCodeB: Code[30];
        MyLabelLbl: Label 'My Label';
    begin
        MyTable.SetFilter(MyField, '%1|%2', [|MyLongCodeA|], [|MyLongCodeB|]);
        MyTable.Validate(MyField, [|MyLongCodeA|]);
        MyTable.MyField := [|MyLabelLbl|];
    end;
}
/*EOD*/
table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyLongField; Code[20]) { }
    }

    procedure MyProcedure()
    var
        MyLabelLbl: Label 'My Label';
    begin
        SetFilter(MyField, '%1|%2', [|MyLongField|], [|MyLabelLbl|]);
        Rec.Validate(Rec.MyField, [|MyLongField|]);
    end;
}