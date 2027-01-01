pageextension 50100 MyPageExt extends MyPage
{
    procedure MyProcedure()
    var
        MyLabelLbl: Label 'My Label';
    begin
        Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
        Validate(MyField, [|MyLongField|]);
        SetFilter(MyField, '<>%1', [|MyLongField|]);
        MyField := [|MyLabelLbl|];
    end;
}

page 50100 MyPage
{
    SourceTable = MyTable;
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
