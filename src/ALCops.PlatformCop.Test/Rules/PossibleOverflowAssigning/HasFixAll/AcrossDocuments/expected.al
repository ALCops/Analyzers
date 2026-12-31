codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyLongCodeA: Code[20];
        MyLongCodeB: Code[30];
        MyLabelLbl: Label 'My Label';
    begin
        MyTable.SetFilter(MyField, '%1|%2', Text.CopyStr(MyLongCodeA, 1, Text.MaxStrLen(MyTable.MyField)), Text.CopyStr(MyLongCodeB, 1, Text.MaxStrLen(MyTable.MyField)));
        MyTable.Validate(MyField, Text.CopyStr(MyLongCodeA, 1, Text.MaxStrLen(MyTable.MyField)));
        MyTable.MyField := Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(MyTable.MyField));
    end;
}
/*EOD*/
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
        SetFilter(MyField, '%1|%2', Text.CopyStr(MyLongField, 1, Text.MaxStrLen(MyField)), Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(MyField)));
        Rec.Validate(Rec.MyField, Text.CopyStr(MyLongField, 1, Text.MaxStrLen(Rec.MyField)));
    end;
}