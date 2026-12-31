tableextension 50100 MyTableExtension extends MyTable
{
    procedure MyProcedure()
    begin
        [|Rec.FindFirst|];
        if [|Rec.IsEmpty|] then
            exit;
        [|Rec.Modify|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
