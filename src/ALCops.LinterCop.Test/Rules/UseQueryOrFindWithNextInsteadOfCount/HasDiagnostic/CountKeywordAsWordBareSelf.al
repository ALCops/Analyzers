table 50100 "Change Log"
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Count() = 1|] then;
    end;
}
