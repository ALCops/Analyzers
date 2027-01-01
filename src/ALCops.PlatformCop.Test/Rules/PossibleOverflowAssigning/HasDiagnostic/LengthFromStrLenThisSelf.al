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
        this.Get([|CopyStr(MyLongText, 1, StrLen(this.MyLongField))|]);
        this.Get([|PadStr(MyLongText, StrLen(this.MyLongField))|]);
        this.Validate(MyField, [|CopyStr(MyLongText, 1, StrLen(this.MyLongField))|]);
    end;
}