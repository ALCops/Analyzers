table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|Rec.FindFirst|];
        if [|Rec.IsEmpty|] then
            exit;
        [|Rec.Modify|];
    end;
}
