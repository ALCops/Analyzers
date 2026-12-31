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
        this.Get([|'ABCDEFGHIJ'|]);
        this.Validate(MyField, [|this.MyShortField|]);
        this.SetFilter(MyField, '<>%1', [|this.MyShortField|]);
        this.MyField := [|MyLabelLbl|];
    end;
}
