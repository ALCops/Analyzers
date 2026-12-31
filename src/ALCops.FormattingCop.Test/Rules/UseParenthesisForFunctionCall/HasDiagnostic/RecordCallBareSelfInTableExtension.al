tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|FindFirst|];
        if [|IsEmpty|] then
            exit;
        [|Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
