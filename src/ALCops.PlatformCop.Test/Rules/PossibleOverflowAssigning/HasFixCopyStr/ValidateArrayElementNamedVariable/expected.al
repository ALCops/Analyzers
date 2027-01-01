codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTables: array[2] of Record MyTable;
        MyLabelLbl: Label 'My Label';
    begin
        MyTables[1].Validate(MyField, Text.CopyStr(MyLabelLbl, 1, Text.MaxStrLen(MyTables[1].MyField)));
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
