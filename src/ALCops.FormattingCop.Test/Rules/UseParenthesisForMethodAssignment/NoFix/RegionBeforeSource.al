table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.SetValue :=
#region Setters
            5
#endregion
            ;|]
    end;

    procedure SetValue(NewValue: Integer)
    begin
    end;
}
