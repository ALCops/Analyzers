table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|this.MyUserProcedure|];
        if [|this.MyUserProcedure|] then
            exit;
    end;

    procedure MyUserProcedure(): Boolean
    begin
    end;
}
