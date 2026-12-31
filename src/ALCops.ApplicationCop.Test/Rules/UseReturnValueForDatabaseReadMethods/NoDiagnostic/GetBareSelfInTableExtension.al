tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        if [|Get|]() then;
        if [|FindFirst|] then;
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
