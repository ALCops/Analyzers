table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if MyField = 0 then
            [|Rec.SetValue := 5|]
        else
            exit;
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
