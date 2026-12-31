tableextension 50001 MyTableExtension extends MyTable
{
    procedure DoSomething()
    begin
        [|Modify();|]
    end;
}

table 50000 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
