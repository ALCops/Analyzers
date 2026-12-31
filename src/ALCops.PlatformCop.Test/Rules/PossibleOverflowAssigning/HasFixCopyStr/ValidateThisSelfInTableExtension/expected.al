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
        this.Validate(MyField, Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(this.MyField)));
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
