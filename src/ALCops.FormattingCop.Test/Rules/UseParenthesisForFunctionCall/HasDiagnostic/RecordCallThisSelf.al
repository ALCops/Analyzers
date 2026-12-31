table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    procedure MyProcedure()
    begin
        [|this.FindFirst|];
        if [|this.IsEmpty|] then
            exit;
        [|this.Modify|];
    end;
}
