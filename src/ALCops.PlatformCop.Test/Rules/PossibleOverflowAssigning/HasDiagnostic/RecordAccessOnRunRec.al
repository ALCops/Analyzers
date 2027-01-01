codeunit 50100 MyCodeunit
{
    TableNo = MyTable;

    trigger OnRun()
    var
        MyLabelLbl: Label 'My Label';
    begin
        Rec.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
        Rec.Validate(MyField, [|Rec.MyLongField|]);
        Rec.SetFilter(MyField, '<>%1', [|Rec.MyLongField|]);
        Rec.MyField := [|MyLabelLbl|];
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
