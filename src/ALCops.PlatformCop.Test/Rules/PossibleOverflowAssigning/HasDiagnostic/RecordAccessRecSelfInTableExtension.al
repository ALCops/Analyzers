tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Code[10]) { }
        field(50101; MyExtLongField; Code[20]) { }
    }

    procedure MyProcedure()
    var
        MyLabelLbl: Label 'My Label';
    begin
        Rec.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
        Rec.Validate(MyField, [|Rec.MyLongField|]);
        Rec.SetFilter(MyField, '<>%1', [|Rec.MyLongField|]);
        Rec.MyField := [|MyLabelLbl|];
        Rec.Validate(MyExtField, [|Rec.MyExtLongField|]);
        Rec.SetFilter(MyExtField, '<>%1', [|Rec.MyExtLongField|]);
        Rec.MyExtField := [|MyLabelLbl|];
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
