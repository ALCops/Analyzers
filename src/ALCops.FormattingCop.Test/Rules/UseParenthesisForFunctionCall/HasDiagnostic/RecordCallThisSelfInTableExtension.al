tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|this.FindFirst|];
        if [|this.IsEmpty|] then
            exit;
        [|this.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
