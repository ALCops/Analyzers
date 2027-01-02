tableextension 50100 MyTableExt extends "Change Log"
{
    procedure MyProcedure()
    begin
        if [|Count() = 1|] then;
    end;
}

table 50100 "Change Log"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
