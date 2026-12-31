table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    begin
        if this.[|Get|]() then;
        if this.[|FindFirst|] then;
    end;
}
