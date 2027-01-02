tableextension 50100 MyTableExt extends Catalog
{
    procedure MyProcedure()
    begin
        if [|Count() = 1|] then;
    end;
}

table 50100 Catalog
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
