table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if
        #region Check
            [|Rec.IsEmpty|]
        #endregion
        then
            exit;
    end;
}
