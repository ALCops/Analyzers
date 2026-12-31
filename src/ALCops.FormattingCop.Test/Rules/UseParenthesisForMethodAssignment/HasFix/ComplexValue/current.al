table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue := (MyField + 1) * StrLen(CopyStr('abc', 1, 2)) - -MyField;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
