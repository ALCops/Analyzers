page 50100 MyPage
{
    SourceTable = MyTable;

    trigger OnAfterGetRecord()
    var
        MyLabelLbl: Label 'My Label';
    begin
        this.Rec.Validate(MyField, [|MyLabelLbl|]);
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
