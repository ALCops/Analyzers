table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
#region Setters
        [|Rec.SetValue := 5;|]
#endregion
        exit;
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
