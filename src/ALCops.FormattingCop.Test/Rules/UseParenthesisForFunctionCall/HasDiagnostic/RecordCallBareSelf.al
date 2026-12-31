table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|FindFirst|];
        if [|IsEmpty|] then
            exit;
        [|Modify|];
    end;
}
