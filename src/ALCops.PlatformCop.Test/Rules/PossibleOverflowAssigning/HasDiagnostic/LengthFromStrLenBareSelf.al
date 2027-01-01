table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyShortField; Code[5]) { }
        field(4; MyLongField; Text[50]) { }
    }

    procedure MyProcedure(MyLongText: Text)
    begin
        Get([|CopyStr(MyLongText, 1, StrLen(MyLongField))|]);
        Get([|PadStr(MyLongText, StrLen(MyLongField))|]);
        Validate(MyField, [|CopyStr(MyLongText, 1, StrLen(MyLongField))|]);
    end;
}