tableextension 50100 MyTableExt extends MyTable
{
    fields
    {
        field(50100; MyExtField; Code[10]) { }
    }

    procedure MyProcedure()
    var
        MyLabelLbl: Label 'My Label';
    begin
        Rec.Validate(MyExtField, Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(Rec.MyExtField)));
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
