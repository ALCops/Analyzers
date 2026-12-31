table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if MyField = 0 then
            #region Check
            [|Rec.Delete|]
        #endregion
        else
            exit;
    end;
}
