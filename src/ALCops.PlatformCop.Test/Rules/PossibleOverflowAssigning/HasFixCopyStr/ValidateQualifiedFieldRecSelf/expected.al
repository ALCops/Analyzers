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
        Rec.Validate(Rec.MyField, Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(Rec.MyField)));
    end;
}
