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
        Rec.Get([|CopyStr(MyLongText, 1, StrLen(Rec.MyLongField))|]);
        Rec.Get([|PadStr(MyLongText, StrLen(Rec.MyLongField))|]);
        Rec.Validate(MyField, [|CopyStr(MyLongText, 1, StrLen(Rec.MyLongField))|]);
    end;
}