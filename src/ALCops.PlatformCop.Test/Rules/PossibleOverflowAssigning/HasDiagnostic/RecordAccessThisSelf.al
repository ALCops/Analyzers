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
        this.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
        this.Validate(MyField, [|this.MyLongField|]);
        this.SetFilter(MyField, '<>%1', [|this.MyLongField|]);
        this.MyField := [|MyLabelLbl|];
    end;
}
