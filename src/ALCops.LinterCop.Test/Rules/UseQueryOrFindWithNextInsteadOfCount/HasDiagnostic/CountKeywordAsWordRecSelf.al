table 50100 "Change Log"
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        if [|Rec.Count() = 1|] then;
    end;
}
