table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    trigger OnModify()
    begin
        [|Insert|];
    end;
}
