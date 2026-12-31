tableextension 50100 MyTableExt extends MyTable
{
    procedure MyProcedure()
    begin
        this.[|Get|]();
        this.[|FindFirst|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
