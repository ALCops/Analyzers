codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyCode20: Code[20];
        MyCodes: array[2] of Code[20];
        MyLongText: Text;
    begin
        MyTable.Validate(MyField, [|UpperCase(DelChr(MyCode20))|]);
        MyTable.Validate(MyField, [|UpperCase(MyLongText)|]);
        MyTable.Validate(MyField, [|UpperCase(DelChr(MyLongText))|]);
        MyTable.Validate(MyField, [|UpperCase(MyCodes[1])|]);
        MyTable.Validate(MyField, [|UpperCase('X' + MyLongText)|]);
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
