table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|MyUserProcedure|];
        if [|MyUserProcedure|] then
            exit;
    end;

    procedure MyUserProcedure(): Boolean
    begin
    end;
}
