table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyShortField; Code[5]) { }
    }

    procedure MyProcedure()
    var
        MyLabelLbl: Label 'My Label', MaxLength = 10;
    begin
        Rec.Get([|'ABCDEFGHIJ'|]);
        Rec.Validate(MyField, [|Rec.MyShortField|]);
        Rec.SetFilter(MyField, '<>%1', [|Rec.MyShortField|]);
        Rec.MyField := [|MyLabelLbl|];
    end;
}
