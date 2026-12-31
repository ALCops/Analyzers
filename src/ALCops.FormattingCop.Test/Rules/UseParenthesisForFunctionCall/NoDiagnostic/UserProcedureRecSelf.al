table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.MyUserProcedure|];
        if [|Rec.MyUserProcedure|] then
            exit;
    end;

    procedure MyUserProcedure(): Boolean
    begin
    end;
}
